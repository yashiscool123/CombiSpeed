using System.Diagnostics;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using CombiSpeed.Linux.Models;
using CombiSpeed.Linux.Services;

namespace CombiSpeed.Linux.UI;

public class EmbeddedDashboardServer
{
    private readonly ProxyConfigModel _config;
    private readonly List<NetworkAdapterModel> _adapters;
    private readonly LinuxProxyEngine _engine;
    private readonly LinuxLoadBalancer _loadBalancer;
    private readonly LinuxBandwidthThrottler _throttler;
    private readonly LinuxProxyManager _proxyManager;
    private readonly LinuxVirtualBridgeManager _bridgeManager;
    private readonly LinuxSettingsStorage _storage;
    private readonly LinuxRotatingProxyServer? _rotatingServer;
    private readonly LinuxProxyHarvester? _harvester;
    private readonly LinuxProxyValidator? _validator;
    private readonly LinuxNetworkDetector _detector;
    private HttpListener? _listener;
    private CancellationTokenSource? _cts;
    private bool _isEngineActive = true;

    public int Port => _config.DashboardPort;

    public EmbeddedDashboardServer(
        ProxyConfigModel config,
        List<NetworkAdapterModel> adapters,
        LinuxProxyEngine engine,
        LinuxLoadBalancer loadBalancer,
        LinuxBandwidthThrottler throttler,
        LinuxProxyManager proxyManager,
        LinuxVirtualBridgeManager bridgeManager,
        LinuxSettingsStorage storage,
        LinuxRotatingProxyServer? rotatingServer = null,
        LinuxProxyHarvester? harvester = null,
        LinuxProxyValidator? validator = null,
        LinuxNetworkDetector? detector = null)
    {
        _config = config;
        _adapters = adapters;
        _engine = engine;
        _loadBalancer = loadBalancer;
        _throttler = throttler;
        _proxyManager = proxyManager;
        _bridgeManager = bridgeManager;
        _storage = storage;
        _rotatingServer = rotatingServer;
        _harvester = harvester;
        _validator = validator;
        _detector = detector ?? new LinuxNetworkDetector();

        if (_rotatingServer?.Router != null)
        {
            _rotatingServer.Router.OnTimedRotation += (proxy) =>
            {
                if (proxy != null)
                {
                    if (!LinuxGeoIpService.IsSettledOn(proxy))
                    {
                        LinuxGeoIpService.InvalidateSettlement();
                        _ = LinuxGeoIpService.ResolveCurrentLocationAsync(_adapters, proxy, forceRefresh: true);
                    }
                }
                else
                {
                    LinuxGeoIpService.InvalidateSettlement();
                    _ = LinuxGeoIpService.ResolveCurrentLocationAsync(_adapters, null, forceRefresh: true);
                }
            };
        }
    }

    public void Start(bool openBrowser = true)
    {
        _cts = new CancellationTokenSource();
        int attempts = 0;
        int port = _config.DashboardPort;

        while (attempts < 10)
        {
            try
            {
                _listener = new HttpListener();
                _listener.Prefixes.Add($"http://127.0.0.1:{port}/");
                _listener.Start();
                _config.DashboardPort = port;
                break;
            }
            catch
            {
                port++;
                attempts++;
            }
        }

        if (_listener == null || !_listener.IsListening)
        {
            Console.WriteLine("[CombiSpeed] Could not bind HTTP Dashboard Listener.");
            return;
        }

        Console.WriteLine($"[CombiSpeed] Dashboard active on http://127.0.0.1:{port}/");
        _ = ProcessRequestsAsync(_cts.Token);

        if (openBrowser)
        {
            OpenBrowser($"http://127.0.0.1:{port}/");
        }
    }

    public void Stop()
    {
        _cts?.Cancel();
        try { _listener?.Stop(); } catch { }
        _listener = null;
    }

    private void OpenBrowser(string url)
    {
        try
        {
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || (uri.Host != "127.0.0.1" && uri.Host != "localhost"))
                return;

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                Process.Start("xdg-open", url);
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            {
                Process.Start("open", url);
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            }
        }
        catch { }
    }

    private async Task ProcessRequestsAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested && _listener != null && _listener.IsListening)
        {
            try
            {
                var context = await _listener.GetContextAsync();
                _ = HandleRequestAsync(context);
            }
            catch when (ct.IsCancellationRequested) { break; }
            catch { }
        }
    }

    private async Task HandleRequestAsync(HttpListenerContext ctx)
    {
        var req = ctx.Request;
        var res = ctx.Response;

        // 1. DNS Rebinding Protection (Validate Host Header)
        string hostHeader = req.Headers["Host"] ?? "";
        string hostOnly = hostHeader.Split(':')[0].Trim().ToLowerInvariant();
        if (!string.IsNullOrEmpty(hostOnly) && hostOnly != "127.0.0.1" && hostOnly != "localhost")
        {
            res.StatusCode = 403;
            res.StatusDescription = "Forbidden (Invalid Host Header)";
            res.Close();
            return;
        }

        // 2. Strict Origin & CORS Validation (Prevent Remote Cross-Origin Hijacking)
        string? origin = req.Headers["Origin"];
        if (!string.IsNullOrEmpty(origin))
        {
            if (Uri.TryCreate(origin, UriKind.Absolute, out var originUri) &&
                (originUri.Host.Equals("127.0.0.1", StringComparison.OrdinalIgnoreCase) || originUri.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase)))
            {
                res.Headers.Add("Access-Control-Allow-Origin", origin);
                res.Headers.Add("Access-Control-Allow-Methods", "GET, POST, OPTIONS");
                res.Headers.Add("Access-Control-Allow-Headers", "Content-Type");
            }
            else
            {
                res.StatusCode = 403;
                res.StatusDescription = "Forbidden (Cross-Origin Request Blocked)";
                res.Close();
                return;
            }
        }

        // 3. Request Body Size Limit (Prevent DoS Memory Exhaustion)
        if (req.ContentLength64 > 1_048_576)
        {
            res.StatusCode = 413;
            res.StatusDescription = "Payload Too Large";
            res.Close();
            return;
        }

        if (req.HttpMethod == "OPTIONS")
        {
            res.StatusCode = 204;
            res.Close();
            return;
        }

        string path = req.Url?.AbsolutePath.ToLowerInvariant() ?? "/";

        try
        {
            if (path == "/" || path == "/index.html")
            {
                string html = CyberpunkSpa.GetHtml("LINUX EDITION");
                byte[] bytes = Encoding.UTF8.GetBytes(html);
                res.ContentType = "text/html; charset=utf-8";
                res.ContentLength64 = bytes.Length;
                await res.OutputStream.WriteAsync(bytes);
            }
            else if (path == "/api/pac/export")
            {
                string pac = PacConfigModel.Current.GeneratePacScript(_config.HttpPort, _config.SocksPort);
                byte[] bytes = Encoding.UTF8.GetBytes(pac);
                res.ContentType = "application/x-ns-proxy-autoconfig";
                res.Headers.Add("Content-Disposition", "attachment; filename=\"proxy.pac\"");
                res.ContentLength64 = bytes.Length;
                await res.OutputStream.WriteAsync(bytes);
            }
            else if (path == "/api/geoip")
            {
                bool forceRefresh = req.QueryString["force"] == "true";
                var activeProxy = _rotatingServer?.Router?.ActiveTimedProxy;
                IpGeoLocationModel loc;
                if (_config.RotatingProxy.RouteBondedTrafficThroughRotator && activeProxy == null)
                {
                    loc = new IpGeoLocationModel
                    {
                        InternetIp = "Awaiting Proxy Connection...",
                        Country = "Secure Tunnel",
                        CountryCode = "UN",
                        Isp = "CombiSpeed Proxy Guard",
                        City = "Protected"
                    };
                }
                else
                {
                    loc = await LinuxGeoIpService.ResolveCurrentLocationAsync(_adapters, activeProxy, forceRefresh: forceRefresh);
                }
                string json = JsonSerializer.Serialize(loc);
                byte[] bytes = Encoding.UTF8.GetBytes(json);
                res.ContentType = "application/json";
                res.ContentLength64 = bytes.Length;
                await res.OutputStream.WriteAsync(bytes);
            }
            else if (path == "/api/rotating-proxy/status")
            {
                var status = new
                {
                    isRunning = _rotatingServer?.IsRunning ?? false,
                    port = _config.RotatingProxy.RotatingProxyPort,
                    strategy = _config.RotatingProxy.Strategy.ToString(),
                    countryFilter = _config.RotatingProxy.CountryFilter,
                    autoHarvestEnabled = _config.RotatingProxy.AutoHarvestEnabled,
                    autoValidateEnabled = _config.RotatingProxy.AutoValidateEnabled,
                    poolCount = _validator?.TotalCount ?? 0,
                    healthyCount = _validator?.HealthyCount ?? 0,
                    selectedCount = _validator?.AllProxies.Count(p => p.IsSelected) ?? 0,
                    chainPhysicalAdapters = _config.RotatingProxy.ChainPhysicalAdapters,
                    strictAnonymity = _config.RotatingProxy.StrictAnonymity,
                    routeBondedTrafficThroughRotator = _config.RotatingProxy.RouteBondedTrafficThroughRotator,
                    combineAdaptersWithProxy = _config.RotatingProxy.CombineAdaptersWithProxy,
                    autoRotateEnabled = _config.RotatingProxy.AutoRotateEnabled,
                    rotationIntervalSeconds = _config.RotatingProxy.RotationIntervalSeconds,
                    activeTimedProxy = _rotatingServer?.Router?.ActiveTimedProxy?.Endpoint,
                    isLiveConnected = _rotatingServer?.Router?.IsLiveConnected ?? false,
                    secondsUntilNextRotation = _rotatingServer?.Router?.SecondsUntilNextRotation ?? -1
                };
                _ = _rotatingServer?.Router?.CheckAutoRotationAsync();
                string json = JsonSerializer.Serialize(status);
                byte[] bytes = Encoding.UTF8.GetBytes(json);
                res.ContentType = "application/json";
                res.ContentLength64 = bytes.Length;
                await res.OutputStream.WriteAsync(bytes);
            }
            else if (path == "/api/rotating-proxy/config" && req.HttpMethod == "POST")
            {
                using var reader = new StreamReader(req.InputStream, req.ContentEncoding);
                string body = await reader.ReadToEndAsync();
                var doc = JsonDocument.Parse(body);
                if (doc.RootElement.TryGetProperty("countryFilter", out var cf))
                    _config.RotatingProxy.CountryFilter = cf.GetString() ?? "ALL";
                if (doc.RootElement.TryGetProperty("autoHarvest", out var ah))
                    _config.RotatingProxy.AutoHarvestEnabled = ah.GetBoolean();
                if (doc.RootElement.TryGetProperty("autoValidate", out var av))
                    _config.RotatingProxy.AutoValidateEnabled = av.GetBoolean();
                if (doc.RootElement.TryGetProperty("strategy", out var st) && Enum.TryParse<RotationStrategy>(st.GetString(), out var strat))
                    _config.RotatingProxy.Strategy = strat;
                if (doc.RootElement.TryGetProperty("chainPhysicalAdapters", out var cpa))
                    _config.RotatingProxy.ChainPhysicalAdapters = cpa.GetBoolean();
                if (doc.RootElement.TryGetProperty("routeBondedTrafficThroughRotator", out var rb))
                    _config.RotatingProxy.RouteBondedTrafficThroughRotator = rb.GetBoolean();
                if (doc.RootElement.TryGetProperty("rotationIntervalSeconds", out var ris))
                {
                    _config.RotatingProxy.RotationIntervalSeconds = Math.Clamp(ris.GetInt32(), 5, 7200);
                    _config.RotatingProxy.Strategy = RotationStrategy.TimeBasedInterval;
                    _rotatingServer?.Router?.ResetIntervalTimer();
                }

                _storage.Save(_adapters, _config);
                res.StatusCode = 200;
            }
            else if (path == "/api/rotating-proxy/select-all" && req.HttpMethod == "POST")
            {
                if (_validator != null)
                {
                    foreach (var p in _validator.AllProxies) p.IsSelected = true;
                    _validator.SavePersistedState(new PersistedProxyStateModel
                    {
                        SelectedCountryFilter = _config.RotatingProxy.CountryFilter,
                        RouteBondedTrafficThroughRotator = _config.RotatingProxy.RouteBondedTrafficThroughRotator,
                        RotationIntervalSeconds = _config.RotatingProxy.RotationIntervalSeconds
                    });
                }
                string json = JsonSerializer.Serialize(new { status = "All selected", count = _validator?.AllProxies.Count(p => p.IsSelected) ?? 0 });
                byte[] bytes = Encoding.UTF8.GetBytes(json);
                res.ContentType = "application/json";
                res.ContentLength64 = bytes.Length;
                await res.OutputStream.WriteAsync(bytes);
            }
            else if (path == "/api/rotating-proxy/deselect-all" && req.HttpMethod == "POST")
            {
                if (_validator != null)
                {
                    foreach (var p in _validator.AllProxies) p.IsSelected = false;
                    _validator.SavePersistedState(new PersistedProxyStateModel
                    {
                        SelectedCountryFilter = _config.RotatingProxy.CountryFilter,
                        RouteBondedTrafficThroughRotator = _config.RotatingProxy.RouteBondedTrafficThroughRotator,
                        RotationIntervalSeconds = _config.RotatingProxy.RotationIntervalSeconds
                    });
                }
                string json = JsonSerializer.Serialize(new { status = "All deselected", count = 0 });
                byte[] bytes = Encoding.UTF8.GetBytes(json);
                res.ContentType = "application/json";
                res.ContentLength64 = bytes.Length;
                await res.OutputStream.WriteAsync(bytes);
            }
            else if (path == "/api/rotating-proxy/select-fast" && req.HttpMethod == "POST")
            {
                if (_validator != null)
                {
                    foreach (var p in _validator.AllProxies) p.IsSelected = p.IsHealthy && p.LatencyMs <= 300;
                    _validator.SavePersistedState(new PersistedProxyStateModel
                    {
                        SelectedCountryFilter = _config.RotatingProxy.CountryFilter,
                        RouteBondedTrafficThroughRotator = _config.RotatingProxy.RouteBondedTrafficThroughRotator,
                        RotationIntervalSeconds = _config.RotatingProxy.RotationIntervalSeconds
                    });
                }
                string json = JsonSerializer.Serialize(new { status = "Fast selected", count = _validator?.AllProxies.Count(p => p.IsSelected) ?? 0 });
                byte[] bytes = Encoding.UTF8.GetBytes(json);
                res.ContentType = "application/json";
                res.ContentLength64 = bytes.Length;
                await res.OutputStream.WriteAsync(bytes);
            }
            else if (path == "/api/rotating-proxy/toggle-select" && req.HttpMethod == "POST")
            {
                using var reader = new StreamReader(req.InputStream, req.ContentEncoding);
                string body = await reader.ReadToEndAsync();
                var doc = JsonDocument.Parse(body);
                if (doc.RootElement.TryGetProperty("endpoint", out var epProp))
                {
                    string ep = epProp.GetString() ?? "";
                    var match = _validator?.AllProxies.FirstOrDefault(p => p.Endpoint.Equals(ep, StringComparison.OrdinalIgnoreCase));
                    if (match != null) match.IsSelected = !match.IsSelected;
                    _validator?.SavePersistedState(new PersistedProxyStateModel
                    {
                        SelectedCountryFilter = _config.RotatingProxy.CountryFilter,
                        RouteBondedTrafficThroughRotator = _config.RotatingProxy.RouteBondedTrafficThroughRotator,
                        RotationIntervalSeconds = _config.RotatingProxy.RotationIntervalSeconds
                    });
                }
                string json = JsonSerializer.Serialize(new { status = "Toggled", count = _validator?.AllProxies.Count(p => p.IsSelected) ?? 0 });
                byte[] bytes = Encoding.UTF8.GetBytes(json);
                res.ContentType = "application/json";
                res.ContentLength64 = bytes.Length;
                await res.OutputStream.WriteAsync(bytes);
            }
            else if (path == "/api/rotating-proxy/rotate-now" && req.HttpMethod == "POST")
            {
                var live = await (_rotatingServer?.Router?.ForceConnectToLiveProxyAsync(null, forceNext: true) ?? Task.FromResult<HarvestedProxyModel?>(null));
                if (live != null)
                {
                    _config.RotatingProxy.RouteBondedTrafficThroughRotator = true;
                }
                string json = JsonSerializer.Serialize(new { status = live != null ? "Rotated & Connected" : "Rotated (No live response)", active = live?.Endpoint, country = live?.CountryCode, flag = live?.FlagEmoji });
                byte[] bytes = Encoding.UTF8.GetBytes(json);
                res.ContentType = "application/json";
                res.ContentLength64 = bytes.Length;
                await res.OutputStream.WriteAsync(bytes);
            }
            else if (path == "/api/rotating-proxy/force-connect" && req.HttpMethod == "POST")
            {
                HarvestedProxyModel? preferred = null;
                using var reader = new StreamReader(req.InputStream, req.ContentEncoding);
                string body = await reader.ReadToEndAsync();
                if (!string.IsNullOrWhiteSpace(body))
                {
                    try
                    {
                        var doc = JsonDocument.Parse(body);
                        if (doc.RootElement.TryGetProperty("endpoint", out var epProp))
                        {
                            string ep = epProp.GetString() ?? "";
                            preferred = _validator?.AllProxies.FirstOrDefault(p => p.Endpoint.Equals(ep, StringComparison.OrdinalIgnoreCase));
                        }
                    }
                    catch { }
                }

                var live = await (_rotatingServer?.Router?.ForceConnectToLiveProxyAsync(preferred) ?? Task.FromResult<HarvestedProxyModel?>(null));
                if (live != null)
                {
                    _config.RotatingProxy.RouteBondedTrafficThroughRotator = true;
                    _storage.Save(_adapters, _config);
                }

                string json = JsonSerializer.Serialize(new
                {
                    success = live != null,
                    status = live != null ? $"Connected to {live.Endpoint}" : "Failed to establish live connection",
                    active = live?.Endpoint,
                    country = live?.CountryCode,
                    flag = live?.FlagEmoji
                });
                byte[] bytes = Encoding.UTF8.GetBytes(json);
                res.ContentType = "application/json";
                res.ContentLength64 = bytes.Length;
                await res.OutputStream.WriteAsync(bytes);
            }
            else if (path == "/api/rotating-proxy/toggle-auto-rotate" && req.HttpMethod == "POST")
            {
                _config.RotatingProxy.AutoRotateEnabled = !_config.RotatingProxy.AutoRotateEnabled;
                _storage.Save(_adapters, _config);
                string json = JsonSerializer.Serialize(new { autoRotateEnabled = _config.RotatingProxy.AutoRotateEnabled });
                byte[] bytes = Encoding.UTF8.GetBytes(json);
                res.ContentType = "application/json";
                res.ContentLength64 = bytes.Length;
                await res.OutputStream.WriteAsync(bytes);
            }
            else if (path == "/api/rotating-proxy/disconnect" && req.HttpMethod == "POST")
            {
                _rotatingServer?.Router?.DisconnectProxy();
                LinuxGeoIpService.InvalidateSettlement();
                _ = LinuxGeoIpService.ResolveCurrentLocationAsync(_adapters, null, forceRefresh: true);
                string json = JsonSerializer.Serialize(new { status = "Disconnected", active = (string?)null });
                byte[] bytes = Encoding.UTF8.GetBytes(json);
                res.ContentType = "application/json";
                res.ContentLength64 = bytes.Length;
                await res.OutputStream.WriteAsync(bytes);
            }
            else if (path == "/api/rotating-proxy/combine-with-proxy" && req.HttpMethod == "POST")
            {
                using var reader = new StreamReader(req.InputStream, req.ContentEncoding);
                string body = await reader.ReadToEndAsync();
                try
                {
                    var doc = JsonDocument.Parse(body);
                    if (doc.RootElement.TryGetProperty("combine", out var cProp))
                    {
                        _config.RotatingProxy.CombineAdaptersWithProxy = cProp.GetBoolean();
                        _storage.Save(_adapters, _config);
                    }
                }
                catch { }
                res.StatusCode = 200;
            }
            else if (path == "/api/rotating-proxy/pool")
            {
                var list = _validator?.AllProxies.OrderByDescending(p => p.IsHealthy).ThenBy(p => p.LatencyMs).Take(150).ToList() ?? new();
                string json = JsonSerializer.Serialize(list);
                byte[] bytes = Encoding.UTF8.GetBytes(json);
                res.ContentType = "application/json";
                res.ContentLength64 = bytes.Length;
                await res.OutputStream.WriteAsync(bytes);
            }
            else if (path == "/api/rotating-proxy/sources" && req.HttpMethod == "GET")
            {
                var effective = _config.RotatingProxy.GetEffectiveSources();
                var responseObj = new
                {
                    sources = effective,
                    count = effective.Count,
                    defaultSources = RotatingProxyConfigModel.GetDefaultSources(),
                    rawText = string.Join("\n", effective)
                };
                string json = JsonSerializer.Serialize(responseObj);
                byte[] bytes = Encoding.UTF8.GetBytes(json);
                res.ContentType = "application/json";
                res.ContentLength64 = bytes.Length;
                await res.OutputStream.WriteAsync(bytes);
            }
            else if (path == "/api/rotating-proxy/sources" && req.HttpMethod == "POST")
            {
                using var reader = new StreamReader(req.InputStream, req.ContentEncoding);
                string body = await reader.ReadToEndAsync();
                var doc = JsonDocument.Parse(body);
                int count = 0;
                if (doc.RootElement.TryGetProperty("rawText", out var rawProp))
                {
                    count = _config.RotatingProxy.SetSourcesFromText(rawProp.GetString() ?? "");
                }
                else if (doc.RootElement.TryGetProperty("sources", out var sourcesProp) && sourcesProp.ValueKind == JsonValueKind.Array)
                {
                    var newSources = new List<string>();
                    foreach (var elem in sourcesProp.EnumerateArray())
                    {
                        string? url = elem.GetString();
                        if (!string.IsNullOrWhiteSpace(url)) newSources.Add(url.Trim());
                    }
                    _config.RotatingProxy.RepositorySources = newSources;
                    count = newSources.Count;
                }

                _storage.Save(_adapters, _config);
                string json = JsonSerializer.Serialize(new { status = "Saved", count, sources = _config.RotatingProxy.GetEffectiveSources() });
                byte[] bytes = Encoding.UTF8.GetBytes(json);
                res.ContentType = "application/json";
                res.ContentLength64 = bytes.Length;
                await res.OutputStream.WriteAsync(bytes);
            }
            else if (path == "/api/rotating-proxy/sources/reset" && req.HttpMethod == "POST")
            {
                _config.RotatingProxy.ResetSourcesToDefault();
                _storage.Save(_adapters, _config);
                var effective = _config.RotatingProxy.GetEffectiveSources();
                string json = JsonSerializer.Serialize(new { status = "Reset", count = effective.Count, sources = effective });
                byte[] bytes = Encoding.UTF8.GetBytes(json);
                res.ContentType = "application/json";
                res.ContentLength64 = bytes.Length;
                await res.OutputStream.WriteAsync(bytes);
            }
            else if (path == "/api/rotating-proxy/harvest" && req.HttpMethod == "POST")
            {
                _ = Task.Run(async () =>
                {
                    if (_harvester != null && _validator != null)
                    {
                        var sources = _config.RotatingProxy.GetEffectiveSources();
                        var harvested = await _harvester.HarvestAllAsync(sources, _config.RotatingProxy.MaxPoolSize);
                        int newCount = _validator.IdempotentAddCandidates(harvested);
                        _validator.SavePersistedState(new PersistedProxyStateModel
                        {
                            SelectedCountryFilter = _config.RotatingProxy.CountryFilter,
                            RouteBondedTrafficThroughRotator = _config.RotatingProxy.RouteBondedTrafficThroughRotator,
                            RotationIntervalSeconds = _config.RotatingProxy.RotationIntervalSeconds
                        });
                        await _validator.ValidateAllAsync(harvested.Take(80), 30, 2000);
                        _validator.SavePersistedState(new PersistedProxyStateModel
                        {
                            SelectedCountryFilter = _config.RotatingProxy.CountryFilter,
                            RouteBondedTrafficThroughRotator = _config.RotatingProxy.RouteBondedTrafficThroughRotator,
                            RotationIntervalSeconds = _config.RotatingProxy.RotationIntervalSeconds
                        });
                    }
                });
                string json = JsonSerializer.Serialize(new { status = "Harvest started in Idempotence mode" });
                byte[] bytes = Encoding.UTF8.GetBytes(json);
                res.ContentType = "application/json";
                await res.OutputStream.WriteAsync(bytes);
            }
            else if (path == "/api/rotating-proxy/validate" && req.HttpMethod == "POST")
            {
                _ = Task.Run(async () =>
                {
                    if (_validator != null)
                    {
                        await _validator.ValidateAllAsync(null, 40, 2000);
                    }
                });
                string json = JsonSerializer.Serialize(new { status = "Validation started" });
                byte[] bytes = Encoding.UTF8.GetBytes(json);
                res.ContentType = "application/json";
                await res.OutputStream.WriteAsync(bytes);
            }
            else if (path == "/api/rotating-proxy/toggle" && req.HttpMethod == "POST")
            {
                if (_rotatingServer != null)
                {
                    if (_rotatingServer.IsRunning) _rotatingServer.Stop();
                    else _rotatingServer.Start();
                }
                string json = JsonSerializer.Serialize(new { isRunning = _rotatingServer?.IsRunning ?? false });
                byte[] bytes = Encoding.UTF8.GetBytes(json);
                res.ContentType = "application/json";
                await res.OutputStream.WriteAsync(bytes);
            }
            else if (path == "/api/telemetry")
            {
                var telem = new
                {
                    isEngineActive = _isEngineActive,
                    totalDownloadKbps = _adapters.Sum(a => a.DownloadSpeedKbps),
                    totalUploadKbps = _adapters.Sum(a => a.UploadSpeedKbps),
                    totalBytesDownloaded = _engine.TotalBytesDownloaded,
                    totalBytesUploaded = _engine.TotalBytesUploaded,
                    activeConnections = _engine.ActiveConnections,
                    shaperMode = _throttler.Mode.ToString(),
                    currentCapMbps = _throttler.CurrentCapMbps,
                    adapters = _adapters,
                    auditLogs = _config.EnableAuditLogging ? _engine.RecentLogs.Take(25).ToList() : new List<AuditLogModel>(),
                    enableAuditLogging = _config.EnableAuditLogging,
                    selectedTheme = _config.SelectedTheme
                };

                // Clear momentary speeds for next sample
                foreach (var a in _adapters)
                {
                    a.DownloadSpeedKbps = 0;
                    a.UploadSpeedKbps = 0;
                }

                string json = JsonSerializer.Serialize(telem);
                byte[] bytes = Encoding.UTF8.GetBytes(json);
                res.ContentType = "application/json";
                res.ContentLength64 = bytes.Length;
                await res.OutputStream.WriteAsync(bytes);
            }
            else if (path == "/api/power/toggle" && req.HttpMethod == "POST")
            {
                _isEngineActive = !_isEngineActive;
                if (_isEngineActive) _engine.Start();
                else _engine.Stop();

                string json = JsonSerializer.Serialize(new { isActive = _isEngineActive });
                byte[] bytes = Encoding.UTF8.GetBytes(json);
                res.ContentType = "application/json";
                await res.OutputStream.WriteAsync(bytes);
            }
            else if (path == "/api/adapters/update" && req.HttpMethod == "POST")
            {
                using var reader = new StreamReader(req.InputStream, req.ContentEncoding);
                string body = await reader.ReadToEndAsync();
                var doc = JsonDocument.Parse(body);
                string id = doc.RootElement.GetProperty("id").GetString() ?? "";
                bool isEnabled = doc.RootElement.GetProperty("isEnabled").GetBoolean();
                int weight = doc.RootElement.GetProperty("weight").GetInt32();

                var target = _adapters.FirstOrDefault(a => a.Id == id);
                if (target != null)
                {
                    target.IsEnabled = isEnabled;
                    target.Weight = weight;
                    _loadBalancer.UpdateAdapters(_adapters, _config.RoutingMode, _config.ShaperMode);
                    _storage.Save(_adapters, _config);
                }

                res.StatusCode = 200;
            }
            else if (path == "/api/adapters/rescan" && req.HttpMethod == "POST")
            {
                var fresh = _detector.DetectAdapters();
                _adapters.Clear();
                _adapters.AddRange(fresh);
                _storage.ApplyToAdapters(_adapters);
                _loadBalancer.UpdateAdapters(_adapters, _config.RoutingMode, _config.ShaperMode);

                string json = JsonSerializer.Serialize(new
                {
                    status = "ok",
                    count = _adapters.Count,
                    combinedCount = _adapters.Count(a => a.IsEnabled),
                    adapters = _adapters
                });
                byte[] bytes = Encoding.UTF8.GetBytes(json);
                res.ContentType = "application/json";
                await res.OutputStream.WriteAsync(bytes);
            }
            else if (path == "/api/shaper/mode" && req.HttpMethod == "POST")
            {
                using var reader = new StreamReader(req.InputStream, req.ContentEncoding);
                string body = await reader.ReadToEndAsync();
                var doc = JsonDocument.Parse(body);
                string modeStr = doc.RootElement.GetProperty("mode").GetString() ?? "";
                if (Enum.TryParse<SpeedShaperMode>(modeStr, out var mode))
                {
                    _config.ShaperMode = mode;
                    _throttler.Configure(_config.SpeedLimitMbps, mode, null, _config.EnableDynamicAdaptation);
                    _loadBalancer.UpdateAdapters(_adapters, _config.RoutingMode, mode);
                    _storage.Save(_adapters, _config);
                }
                res.StatusCode = 200;
            }
            else if (path == "/api/shaper/throttle" && req.HttpMethod == "POST")
            {
                using var reader = new StreamReader(req.InputStream, req.ContentEncoding);
                string body = await reader.ReadToEndAsync();
                var doc = JsonDocument.Parse(body);
                double limit = doc.RootElement.GetProperty("limitMbps").GetDouble();
                double burst = doc.RootElement.TryGetProperty("burstTolerance", out var b) ? b.GetDouble() : _config.BurstToleranceSeconds;

                _config.SpeedLimitMbps = limit;
                _config.BurstToleranceSeconds = burst;
                _throttler.Configure(limit, _config.ShaperMode, burst, _config.EnableDynamicAdaptation);
                _storage.Save(_adapters, _config);
                res.StatusCode = 200;
            }
            else if (path == "/api/shaper/borrowing" && req.HttpMethod == "POST")
            {
                using var reader = new StreamReader(req.InputStream, req.ContentEncoding);
                string body = await reader.ReadToEndAsync();
                var doc = JsonDocument.Parse(body);
                bool borrowing = doc.RootElement.GetProperty("borrowing").GetBoolean();
                _config.EnableDynamicAdaptation = borrowing;
                _throttler.Configure(_config.SpeedLimitMbps, _config.ShaperMode, _config.BurstToleranceSeconds, borrowing);
                _storage.Save(_adapters, _config);
                res.StatusCode = 200;
            }
            else if (path == "/api/bridge/toggle" && req.HttpMethod == "POST")
            {
                if (_bridgeManager.Model.IsActive) _bridgeManager.Disconnect();
                else _bridgeManager.Connect(_adapters.Count(a => a.IsEnabled));
                res.StatusCode = 200;
            }
            else if (path == "/api/proxy/toggle" && req.HttpMethod == "POST")
            {
                _config.EnableSystemProxy = !_config.EnableSystemProxy;
                if (_config.EnableSystemProxy) _proxyManager.Enable();
                else _proxyManager.Disable();
                res.StatusCode = 200;
            }
            else if (path == "/api/audit/clear" && req.HttpMethod == "POST")
            {
                lock (_engine.RecentLogs) _engine.RecentLogs.Clear();
                res.StatusCode = 200;
            }
            else if (path == "/api/speedtest/start" && req.HttpMethod == "POST")
            {
                var tester = new LinuxSpeedTester();
                var result = await tester.RunTestAsync(_adapters);
                var responseObj = new
                {
                    bondedMbps = result.BondedDownloadMbps,
                    boostPercent = result.BoostPercentage,
                    latencyMs = result.BondedLatencyMs,
                    adapters = result.AdapterResults
                };
                string json = JsonSerializer.Serialize(responseObj);
                byte[] bytes = Encoding.UTF8.GetBytes(json);
                res.ContentType = "application/json";
                res.ContentLength64 = bytes.Length;
                await res.OutputStream.WriteAsync(bytes);
            }
            else if (path == "/api/accessibility" && req.HttpMethod == "POST")
            {
                using var reader = new StreamReader(req.InputStream, req.ContentEncoding);
                string body = await reader.ReadToEndAsync();
                var doc = JsonDocument.Parse(body);
                if (doc.RootElement.TryGetProperty("isHighContrast", out var hc)) _config.IsHighContrast = hc.GetBoolean();
                if (doc.RootElement.TryGetProperty("isReduceMotion", out var rm)) _config.IsReduceMotion = rm.GetBoolean();
                if (doc.RootElement.TryGetProperty("uiScale", out var us)) _config.UiScale = us.GetDouble();
                _storage.Save(_adapters, _config);
                res.StatusCode = 200;
            }
            else if (path == "/api/settings/theme" && req.HttpMethod == "POST")
            {
                using var reader = new StreamReader(req.InputStream, req.ContentEncoding);
                string body = await reader.ReadToEndAsync();
                try
                {
                    var doc = JsonDocument.Parse(body);
                    if (doc.RootElement.TryGetProperty("theme", out var tProp))
                    {
                        _config.SelectedTheme = tProp.GetString() ?? "Dark";
                        _storage.Save(_adapters, _config);
                    }
                }
                catch { }
                res.StatusCode = 200;
            }
            else if (path == "/api/settings/audit-logging" && req.HttpMethod == "POST")
            {
                using var reader = new StreamReader(req.InputStream, req.ContentEncoding);
                string body = await reader.ReadToEndAsync();
                try
                {
                    var doc = JsonDocument.Parse(body);
                    if (doc.RootElement.TryGetProperty("enabled", out var enProp))
                    {
                        _config.EnableAuditLogging = enProp.GetBoolean();
                        if (!_config.EnableAuditLogging)
                        {
                            _engine.ClearAuditLogs();
                        }
                        _storage.Save(_adapters, _config);
                    }
                }
                catch { }
                res.StatusCode = 200;
            }
            else
            {
                res.StatusCode = 404;
            }
        }
        catch (Exception ex)
        {
            res.StatusCode = 500;
            byte[] err = Encoding.UTF8.GetBytes(ex.Message);
            await res.OutputStream.WriteAsync(err);
        }
        finally
        {
            try { res.Close(); } catch { }
        }
    }
}

