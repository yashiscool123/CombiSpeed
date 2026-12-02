using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text.Json;
using CombiSpeed.Linux.Models;

namespace CombiSpeed.Linux.Services;

public static class LinuxGeoIpService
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

        if (!await _resolveLock.WaitAsync(5000, token))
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

            // Provider 1: ip-api.com
            try
            {
                using var cts = CancellationTokenSource.CreateLinkedTokenSource(token);
                cts.CancelAfter(2500);

                string json = await clientToUse.GetStringAsync("http://ip-api.com/json/", cts.Token);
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
                Debug.WriteLine($"[LinuxGeoIp] Primary failed: {ex.Message}");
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

            // Provider 2: ipwho.is
            try
            {
                using var cts = CancellationTokenSource.CreateLinkedTokenSource(token);
                cts.CancelAfter(2500);

                string json = await clientToUse.GetStringAsync("https://ipwho.is/", cts.Token);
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
                Debug.WriteLine($"[LinuxGeoIp] Fallback failed: {ex.Message}");
            }

            // Direct Multi-WAN Provider 3: api.ipify.org fallback
            try
            {
                using var cts = CancellationTokenSource.CreateLinkedTokenSource(token);
                cts.CancelAfter(2500);

                string ip = await clientToUse.GetStringAsync("https://api.ipify.org?format=text", cts.Token);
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
            catch { }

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

    private static void UpdateIntranetIp(IpGeoLocationModel model, IEnumerable<NetworkAdapterModel> adapters)
    {
        var active = adapters.Where(a => a.IsEnabled && !string.IsNullOrWhiteSpace(a.IpAddress) && a.IpAddress != "0.0.0.0").ToList();
        if (active.Count == 0)
        {
            model.IntranetIp = "127.0.0.1 (Loopback)";
        }
        else if (active.Count == 1)
        {
            model.IntranetIp = $"{active[0].IpAddress} ({active[0].Name})";
        }
        else
        {
            model.IntranetIp = string.Join(" + ", active.Select(a => $"{a.IpAddress} ({a.Name})"));
        }
    }
}
