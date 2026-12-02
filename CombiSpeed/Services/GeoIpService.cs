using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text.Json;
using CombiSpeed.Models;

namespace CombiSpeed.Services;

public static class GeoIpService
{
    private static readonly HttpClient _httpClient = new() { Timeout = TimeSpan.FromSeconds(4) };
    private static IpGeoLocationModel _cachedLocation = new();
    private static DateTime _cacheExpiry = DateTime.MinValue;
    private static readonly SemaphoreSlim _resolveLock = new(1, 1);

    // Settlement state: holds identity once internet is detected post-rotation/connection
    private static string? _settledTargetKey = null;
    private static bool _isSettled = false;

    /// <summary>
    /// Explicitly invalidates the settled identity when a triggering event occurs
    /// (proxy rotates, reconnects, drops/fails, disconnects, or manual refresh).
    /// </summary>
    public static void InvalidateSettlement()
    {
        _isSettled = false;
        _settledTargetKey = null;
        _cacheExpiry = DateTime.MinValue;
    }

    /// <summary>
    /// Checks whether Network Identity has already detected internet and settled on the active proxy/connection target.
    /// </summary>
    public static bool IsSettledOn(HarvestedProxyModel? proxy)
    {
        string targetKey = proxy != null ? proxy.Endpoint : "DIRECT_MULTI_WAN";
        return _isSettled && string.Equals(_settledTargetKey, targetKey, StringComparison.OrdinalIgnoreCase);
    }

    public static async Task<IpGeoLocationModel> ResolveCurrentLocationAsync(
        IEnumerable<NetworkAdapterModel> adapters, 
        HarvestedProxyModel? proxy = null, 
        bool forceRefresh = false, 
        CancellationToken token = default)
    {
        string targetKey = proxy != null ? proxy.Endpoint : "DIRECT_MULTI_WAN";

        // As soon as internet is detected post-rotation or connection change,
        // stop identifying network details any further until a triggering event occurs.
        if (!forceRefresh && _isSettled && string.Equals(_settledTargetKey, targetKey, StringComparison.OrdinalIgnoreCase))
        {
            UpdateIntranetIp(_cachedLocation, adapters);
            return _cachedLocation;
        }

        if (!forceRefresh && DateTime.UtcNow < _cacheExpiry && _cachedLocation.InternetIp != "Resolving..." && string.Equals(_settledTargetKey, targetKey, StringComparison.OrdinalIgnoreCase))
        {
            UpdateIntranetIp(_cachedLocation, adapters);
            return _cachedLocation;
        }

        if (!await _resolveLock.WaitAsync(5000, token).ConfigureAwait(false))
        {
            if (proxy != null)
            {
                var proxyFallback = new IpGeoLocationModel
                {
                    InternetIp = proxy.Host,
                    Country = string.IsNullOrEmpty(proxy.CountryCode) ? "Proxy Tunnel" : proxy.CountryCode,
                    CountryCode = string.IsNullOrEmpty(proxy.CountryCode) ? "UN" : proxy.CountryCode,
                    FlagEmoji = string.IsNullOrEmpty(proxy.FlagEmoji) ? IpGeoLocationModel.ConvertCountryCodeToFlag(proxy.CountryCode) : proxy.FlagEmoji,
                    City = "Proxy Node",
                    Isp = $"{proxy.Protocol} Upstream",
                    LastResolved = DateTime.Now
                };
                UpdateIntranetIp(proxyFallback, adapters);
                _cachedLocation = proxyFallback;
                _settledTargetKey = targetKey;
                _isSettled = true;
                _cacheExpiry = DateTime.UtcNow.AddMinutes(30);
                return proxyFallback;
            }
            UpdateIntranetIp(_cachedLocation, adapters);
            return _cachedLocation;
        }

        // Double check inside lock: has another thread settled this exact target while waiting?
        if (!forceRefresh && _isSettled && string.Equals(_settledTargetKey, targetKey, StringComparison.OrdinalIgnoreCase))
        {
            _resolveLock.Release();
            UpdateIntranetIp(_cachedLocation, adapters);
            return _cachedLocation;
        }

        HttpClient? proxyClient = null;
        try
        {
            var result = new IpGeoLocationModel();
            UpdateIntranetIp(result, adapters);

            // Pre-seed verified proxy details if connected through proxy
            if (proxy != null)
            {
                result.InternetIp = proxy.Host;
                result.Country = string.IsNullOrEmpty(proxy.CountryCode) ? "Proxy Tunnel" : proxy.CountryCode;
                result.CountryCode = string.IsNullOrEmpty(proxy.CountryCode) ? "UN" : proxy.CountryCode;
                result.FlagEmoji = string.IsNullOrEmpty(proxy.FlagEmoji) ? IpGeoLocationModel.ConvertCountryCodeToFlag(result.CountryCode) : proxy.FlagEmoji;
                result.City = "Proxy Node";
                result.Isp = $"{proxy.Protocol} Upstream";
                result.LastResolved = DateTime.Now;
            }

            HttpClient clientToUse = _httpClient;
            if (proxy != null)
            {
                try
                {
                    var handler = new SocketsHttpHandler
                    {
                        ConnectTimeout = TimeSpan.FromSeconds(2.5),
                        PooledConnectionLifetime = TimeSpan.FromMinutes(1)
                    };
                    if (proxy.Protocol == ProxyProtocol.Socks5 || proxy.Protocol == ProxyProtocol.Socks4)
                    {
                        handler.Proxy = new WebProxy($"socks5://{proxy.Host}:{proxy.Port}");
                    }
                    else
                    {
                        handler.Proxy = new WebProxy($"http://{proxy.Host}:{proxy.Port}");
                    }
                    if (!string.IsNullOrEmpty(proxy.Username))
                    {
                        handler.Proxy.Credentials = new NetworkCredential(proxy.Username, proxy.Password ?? "");
                    }
                    proxyClient = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(3) };
                    clientToUse = proxyClient;
                }
                catch
                {
                    // Never fall back to direct _httpClient when proxy is specified to prevent leaking client public IP
                    _cachedLocation = result;
                    _settledTargetKey = targetKey;
                    _isSettled = true;
                    _cacheExpiry = DateTime.UtcNow.AddMinutes(30);
                    return result;
                }
            }

            // Provider 1: ip-api.com (JSON, ultra-fast)
            try
            {
                using var cts = CancellationTokenSource.CreateLinkedTokenSource(token);
                cts.CancelAfter(2500);

                string json = await clientToUse.GetStringAsync("http://ip-api.com/json/", cts.Token).ConfigureAwait(false);
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                if (root.TryGetProperty("status", out var st) && st.GetString() == "success")
                {
                    result.InternetIp = root.TryGetProperty("query", out var q) ? q.GetString() ?? result.InternetIp : result.InternetIp;
                    result.Country = root.TryGetProperty("country", out var c) ? c.GetString() ?? result.Country : result.Country;
                    result.CountryCode = root.TryGetProperty("countryCode", out var cc) ? cc.GetString() ?? result.CountryCode : result.CountryCode;
                    result.Region = root.TryGetProperty("regionName", out var r) ? r.GetString() ?? "" : "";
                    result.City = root.TryGetProperty("city", out var cy) ? cy.GetString() ?? "" : "";
                    result.Isp = root.TryGetProperty("isp", out var isp) ? isp.GetString() ?? result.Isp : result.Isp;
                    result.FlagEmoji = IpGeoLocationModel.ConvertCountryCodeToFlag(result.CountryCode);
                    result.LastResolved = DateTime.Now;

                    _cachedLocation = result;
                    _settledTargetKey = targetKey;
                    _isSettled = true;
                    _cacheExpiry = DateTime.UtcNow.AddMinutes(30);
                    return result;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[GeoIp] Primary provider failed: {ex.Message}");
            }

            // If proxy was specified and remote lookup timed out or failed, settle on verified proxy properties
            if (proxy != null)
            {
                _cachedLocation = result;
                _settledTargetKey = targetKey;
                _isSettled = true;
                _cacheExpiry = DateTime.UtcNow.AddMinutes(30);
                return result;
            }

            // Provider 2: ipwho.is (HTTPS fallback for Direct Multi-WAN)
            try
            {
                using var cts = CancellationTokenSource.CreateLinkedTokenSource(token);
                cts.CancelAfter(2500);

                string json = await clientToUse.GetStringAsync("https://ipwho.is/", cts.Token).ConfigureAwait(false);
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                if (root.TryGetProperty("success", out var suc) && suc.GetBoolean())
                {
                    result.InternetIp = root.TryGetProperty("ip", out var ip) ? ip.GetString() ?? "Unknown" : "Unknown";
                    result.Country = root.TryGetProperty("country", out var c) ? c.GetString() ?? "Unknown" : "Unknown";
                    result.CountryCode = root.TryGetProperty("country_code", out var cc) ? cc.GetString() ?? "UN" : "UN";
                    result.Region = root.TryGetProperty("region", out var r) ? r.GetString() ?? "" : "";
                    result.City = root.TryGetProperty("city", out var cy) ? cy.GetString() ?? "" : "";
                    if (root.TryGetProperty("connection", out var conn) && conn.TryGetProperty("isp", out var isp))
                    {
                        result.Isp = isp.GetString() ?? "";
                    }
                    result.FlagEmoji = IpGeoLocationModel.ConvertCountryCodeToFlag(result.CountryCode);
                    result.LastResolved = DateTime.Now;

                    _cachedLocation = result;
                    _settledTargetKey = targetKey;
                    _isSettled = true;
                    _cacheExpiry = DateTime.UtcNow.AddMinutes(30);
                    return result;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[GeoIp] Secondary provider failed: {ex.Message}");
            }

            // Provider 3: api.ipify.org fallback for IP only (Direct Multi-WAN)
            try
            {
                using var cts = CancellationTokenSource.CreateLinkedTokenSource(token);
                cts.CancelAfter(2500);

                string ip = await clientToUse.GetStringAsync("https://api.ipify.org?format=text", cts.Token).ConfigureAwait(false);
                result.InternetIp = ip.Trim();
                result.Country = "Global / UN";
                result.CountryCode = "UN";
                result.FlagEmoji = "🌐";
                result.LastResolved = DateTime.Now;

                _cachedLocation = result;
                _settledTargetKey = targetKey;
                _isSettled = true;
                _cacheExpiry = DateTime.UtcNow.AddMinutes(30);
                return result;
            }
            catch
            {
                // Fallback retained
            }

            if (result.InternetIp != "Resolving...")
            {
                _cachedLocation = result;
                _settledTargetKey = targetKey;
                _isSettled = true;
                _cacheExpiry = DateTime.UtcNow.AddMinutes(30);
                return result;
            }

            return _cachedLocation;
        }
        finally
        {
            proxyClient?.Dispose();
            _resolveLock.Release();
        }
    }

    public static async Task ResolveAdapterLocationAsync(NetworkAdapterModel adapter, IPAddress localIp, CancellationToken token = default)
    {
        try
        {
            var handler = new SocketsHttpHandler
            {
                ConnectCallback = async (context, ct) =>
                {
                    var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                    socket.Bind(new IPEndPoint(localIp, 0)); // BIND SOCKET TO PHYSICAL ADAPTER!
                    await socket.ConnectAsync(context.DnsEndPoint.Host, context.DnsEndPoint.Port, ct);
                    return new NetworkStream(socket, ownsSocket: true);
                }
            };

            using var client = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(3) };

            // Query ip-api via adapter
            try
            {
                string json = await client.GetStringAsync("http://ip-api.com/json/", token);
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                if (root.TryGetProperty("status", out var st) && st.GetString() == "success")
                {
                    adapter.WanIp = root.TryGetProperty("query", out var q) ? q.GetString() ?? "Unknown" : "Unknown";
                    adapter.Country = root.TryGetProperty("country", out var c) ? c.GetString() ?? "" : "";
                    adapter.CountryCode = root.TryGetProperty("countryCode", out var cc) ? cc.GetString() ?? "UN" : "UN";
                    adapter.City = root.TryGetProperty("city", out var cy) ? cy.GetString() ?? "" : "";
                    adapter.Isp = root.TryGetProperty("isp", out var isp) ? isp.GetString() ?? "" : "";
                    return;
                }
            }
            catch
            {
                // Fallback to ipify
                string json = await client.GetStringAsync("https://api.ipify.org?format=json", token);
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("ip", out var ipProp))
                {
                    adapter.WanIp = ipProp.GetString() ?? "Unknown";
                }
            }
        }
        catch
        {
            // Ignored; retry on next health check
        }
    }

    private static void UpdateIntranetIp(IpGeoLocationModel model, IEnumerable<NetworkAdapterModel> adapters)
    {
        var active = adapters.Where(a => a.IsEnabled && !string.IsNullOrWhiteSpace(a.Address) && a.Address != "0.0.0.0").ToList();
        if (active.Count == 0)
        {
            model.IntranetIp = "127.0.0.1 (Loopback)";
        }
        else if (active.Count == 1)
        {
            model.IntranetIp = $"{active[0].Address} ({active[0].Name})";
        }
        else
        {
            model.IntranetIp = string.Join(" + ", active.Select(a => $"{a.Address} ({a.Name})"));
        }
    }
}
