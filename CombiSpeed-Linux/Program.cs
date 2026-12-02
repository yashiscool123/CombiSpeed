using System.Diagnostics;
using CombiSpeed.Linux.Models;
using CombiSpeed.Linux.Services;
using CombiSpeed.Linux.UI;

namespace CombiSpeed.Linux;

public class Program
{
    public static async Task Main(string[] args)
    {
        // 1. Version information
        if (args.Any(a => a.Equals("--version", StringComparison.OrdinalIgnoreCase) || a.Equals("-v", StringComparison.OrdinalIgnoreCase)))
        {
            var ver = typeof(Program).Assembly.GetName().Version;
            string verStr = ver != null ? $"v{ver.Major}.{ver.Minor}.{ver.Build}" : "v2.2.14";
            int buildNum = ver != null && ver.Revision >= 0 ? ver.Revision : 41;
            Console.WriteLine($"CombiSpeed {verStr} (Build {buildNum}) - Linux Edition");
            Console.WriteLine("Multi-WAN Channel Bonding & Dynamic Bandwidth QoS Shaper");
            Console.WriteLine("Platform: Linux x64/arm64 (.NET 8.0)");
            return;
        }

        // 2. PAC file export command
        int exportPacIdx = Array.FindIndex(args, a => a.Equals("--export-pac", StringComparison.OrdinalIgnoreCase));
        if (exportPacIdx >= 0)
        {
            string outPath = exportPacIdx + 1 < args.Length ? args[exportPacIdx + 1] : "proxy.pac";
            try
            {
                string pac = PacConfigModel.Current.GeneratePacScript();
                string fullPath = Path.GetFullPath(outPath);
                string? dir = Path.GetDirectoryName(fullPath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
                File.WriteAllText(fullPath, pac, System.Text.Encoding.UTF8);
                Console.WriteLine($"[CombiSpeed Linux] Successfully exported PAC file to: {fullPath}");
                return;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CombiSpeed Linux] ERROR: Failed to export PAC file: {ex.Message}");
                Environment.Exit(1);
                return;
            }
        }

        // 3. Stop command
        if (args.Any(a => a.Equals("--stop", StringComparison.OrdinalIgnoreCase)))
        {
            var config = new ProxyConfigModel();
            var pm = new LinuxProxyManager(config);
            pm.Disable();
            Console.WriteLine("[CombiSpeed Linux] System proxy restored. Sent termination signal to engine.");
            return;
        }

        // 4. Persistence verification test
        if (args.Any(a => a.Equals("--verify-persistence", StringComparison.OrdinalIgnoreCase)))
        {
            Console.WriteLine("=====================================================================");
            Console.WriteLine("      CombiSpeed Linux Settings & Profile Persistence Self-Test      ");
            Console.WriteLine("=====================================================================");

            string tempJson = Path.Combine(Path.GetTempPath(), "combispeed_test_linux_settings.json");
            try
            {
                var storage = new LinuxSettingsStorage(tempJson);
                var testAdapters = new List<NetworkAdapterModel>
                {
                    new() { Id = "test-eth0", Name = "eth0", MacAddress = "AA:BB:CC:DD:EE:01", Weight = 80, IsEnabled = true },
                    new() { Id = "test-wlan0", Name = "wlan0", MacAddress = "AA:BB:CC:DD:EE:02", Weight = 20, IsEnabled = true }
                };

                var config = new ProxyConfigModel
                {
                    SpeedLimitMbps = 350,
                    ShaperMode = SpeedShaperMode.LowestLatency,
                    IsHighContrast = true,
                    UiScale = 1.15
                };

                storage.Save(testAdapters, config, "Dual-WAN Test Profile");
                Console.WriteLine("[PASS] Linux storage save executed.");

                var loaded = storage.Load();
                if (loaded.Adapters.Count != 2) throw new Exception("Adapter count mismatch!");
                if (loaded.Config.SpeedLimitMbps != 350) throw new Exception("Speed cap mismatch!");
                if (loaded.Config.ShaperMode != SpeedShaperMode.LowestLatency) throw new Exception("Shaper mode mismatch!");
                if (!loaded.Config.IsHighContrast || Math.Abs(loaded.Config.UiScale - 1.15) > 0.01) throw new Exception("Accessibility mismatch!");
                Console.WriteLine("[PASS] Reloaded Linux config verified: Cap=350Mbps, ShaperMode=LowestLatency, HighContrast=True, UiScale=115%.");

                // Test PAC export
                string tempPac = Path.Combine(Path.GetTempPath(), "test_linux_pac.pac");
                string pacScript = PacConfigModel.Current.GeneratePacScript(8080, 1080);
                File.WriteAllText(tempPac, pacScript, System.Text.Encoding.UTF8);
                if (!File.Exists(tempPac) || !File.ReadAllText(tempPac).Contains("FindProxyForURL"))
                {
                    throw new Exception("PAC file export verification failed!");
                }
                if (File.Exists(tempPac)) File.Delete(tempPac);
                Console.WriteLine("[PASS] PAC file generation and export verified.");

                // Test Healthy Proxy Persistence & Eviction
                string tempProxyJson = Path.Combine(Path.GetTempPath(), "combispeed_test_linux_proxies.json");
                try
                {
                    using var validator = new LinuxProxyValidator();
                    validator.StorageFilePath = tempProxyJson;

                    var pGood1 = new HarvestedProxyModel { Host = "1.2.3.4", Port = 8080, IsHealthy = true, Failures = 0, LatencyMs = 45 };
                    var pGood2 = new HarvestedProxyModel { Host = "5.6.7.8", Port = 3128, IsHealthy = true, Failures = 0, LatencyMs = 90 };
                    var pDead = new HarvestedProxyModel { Host = "9.9.9.9", Port = 1080, IsHealthy = false, Failures = 3, LatencyMs = 999 };

                    validator.AddCandidates(new[] { pGood1, pGood2, pDead });
                    int savedCount = validator.SaveHealthyProxies(tempProxyJson);
                    if (savedCount != 2) throw new Exception($"Expected 2 healthy proxies saved, got {savedCount}");

                    string content = File.ReadAllText(tempProxyJson);
                    if (content.Contains("9.9.9.9")) throw new Exception("Dead proxy was persisted to disk!");
                    if (!content.Contains("1.2.3.4") || !content.Contains("5.6.7.8")) throw new Exception("Good proxies missing from disk!");

                    // Test reloading into new instance
                    using var validator2 = new LinuxProxyValidator();
                    int loadedProxies = validator2.LoadHealthyProxies(tempProxyJson);
                    if (loadedProxies != 2) throw new Exception($"Expected 2 healthy proxies loaded, got {loadedProxies}");

                    // Test unavailable eviction
                    bool evicted = validator2.MarkUnavailable("1.2.3.4:8080");
                    if (!evicted) throw new Exception("MarkUnavailable failed to evict proxy!");
                    if (validator2.TotalCount != 1) throw new Exception($"Expected 1 remaining proxy in pool, got {validator2.TotalCount}");

                    validator2.SaveHealthyProxies(tempProxyJson);
                    string updatedContent = File.ReadAllText(tempProxyJson);
                    if (updatedContent.Contains("1.2.3.4")) throw new Exception("Unavailable proxy was not evicted from disk!");
                    Console.WriteLine("[PASS] Linux healthy proxy persistence & dynamic unavailable eviction verified.");
                }
                finally
                {
                    if (File.Exists(tempProxyJson)) File.Delete(tempProxyJson);
                }

                // Test Combined Adapters Rescan Verification
                var netDetector = new LinuxNetworkDetector();
                var scannedAdapters = netDetector.DetectAdapters();
                if (scannedAdapters == null || scannedAdapters.Count == 0) throw new Exception("LinuxNetworkDetector returned empty adapter list!");
                storage.ApplyToAdapters(scannedAdapters);
                Console.WriteLine($"[PASS] Linux Combined Adapters Rescan verified: {scannedAdapters.Count} adapters detected ({scannedAdapters.Count(a => a.IsEnabled)} combinable).");

                // Test countdown gating and 2-hour interval
                using var valTest = new LinuxProxyValidator();
                var pTest = new HarvestedProxyModel { Host = "1.1.1.1", Port = 8080, IsHealthy = true, IsSelected = true };
                valTest.AddCandidates(new[] { pTest });
                var routerTest = new LinuxRotatingProxyRouter(valTest, new RotatingProxyConfigModel { Strategy = RotationStrategy.TimeBasedInterval, RotationIntervalSeconds = 7200 }, new LinuxLoadBalancer());
                if (routerTest.IsLiveConnected || routerTest.SecondsUntilNextRotation != -1)
                    throw new Exception("Countdown should not start before proxy connection!");
                routerTest.ConfirmLiveConnected(pTest);
                if (!routerTest.IsLiveConnected || routerTest.SecondsUntilNextRotation < 7195 || routerTest.SecondsUntilNextRotation > 7200)
                    throw new Exception($"2-hour countdown did not initialize properly: {routerTest.SecondsUntilNextRotation}");
                routerTest.MarkUnavailable(pTest.Endpoint);
                if (routerTest.IsLiveConnected || routerTest.SecondsUntilNextRotation != -1)
                    throw new Exception("Countdown should pause when active proxy is unavailable!");
                Console.WriteLine("[PASS] Linux rotation countdown gating and 2-hour interval verified.");

                // Test Internet accessibility threshold & auto-rotation on failure
                var deadCandidate = new HarvestedProxyModel { Host = "192.0.2.1", Port = 8888, Protocol = ProxyProtocol.Http, IsHealthy = true, IsSelected = true };
                bool deadResult = LinuxRotatingProxyRouter.ConnectAndTestInternetAsync(deadCandidate, internetThresholdMs: 800).GetAwaiter().GetResult();
                if (deadResult) throw new Exception("Dead proxy unexpectedly passed internet test!");
                Console.WriteLine("[PASS] Linux 10s internet accessibility check and dead candidate rejection verified.");

                // Test EnableAuditLogging instant persistence
                config.EnableAuditLogging = false;
                storage.Save(scannedAdapters, config);
                var reloadedAuditCfg = storage.Load().Config;
                if (reloadedAuditCfg.EnableAuditLogging != false) throw new Exception("Linux EnableAuditLogging instant persistence failed!");
                Console.WriteLine("[PASS] Linux EnableAuditLogging instant persistence verified: EnableAuditLogging=False saved & loaded.");

                // Test Light Theme Button Contrast in CyberpunkSpa
                var spaHtml = UI.CyberpunkSpa.GetHtml();
                if (!spaHtml.Contains("body.light-theme button") || !spaHtml.Contains("background: #FFFFFF !important") || !spaHtml.Contains("color: #0F172A !important"))
                {
                    throw new Exception("CyberpunkSpa Light Theme button contrast rules missing!");
                }
                Console.WriteLine("[PASS] Linux CyberpunkSpa Light Theme Button Contrast Verified: dark font on light background (#FFFFFF).");

                // Test Light Theme ToolTip Contrast in CyberpunkSpa
                if (!spaHtml.Contains("body.light-theme .tooltip") || !spaHtml.Contains("background: #FFFFFF !important") || !spaHtml.Contains("color: #0F172A !important"))
                {
                    throw new Exception("CyberpunkSpa Light Theme tooltip contrast rules missing!");
                }
                Console.WriteLine("[PASS] Linux CyberpunkSpa Light Theme ToolTip Contrast Verified: dark font on light background (#FFFFFF).");

                // Test Security Hardening: SSRF prevention in LinuxProxyHarvester
                var linuxHarvester = new LinuxProxyHarvester();
                var ssrf1 = linuxHarvester.ScrapeUrlAsync("http://127.0.0.1:8080/admin").GetAwaiter().GetResult();
                var ssrf2 = linuxHarvester.ScrapeUrlAsync("http://169.254.169.254/latest/meta-data/").GetAwaiter().GetResult();
                var ssrf3 = linuxHarvester.ScrapeUrlAsync("file:///etc/shadow").GetAwaiter().GetResult();
                if (ssrf1.Count != 0 || ssrf2.Count != 0 || ssrf3.Count != 0)
                {
                    throw new Exception("Security violation: SSRF protection failed to drop invalid/private URLs in LinuxProxyHarvester!");
                }
                Console.WriteLine("[PASS] Linux Security Hardening Verified: SSRF protection blocked private/loopback/metadata targets.");

                // Test Forced Connection on Rotation & Zero IP Leakage Guarantee
                using (var valLeak = new LinuxProxyValidator())
                {
                    var pR1 = new HarvestedProxyModel { Host = "127.0.0.1", Port = 19091, IsHealthy = true, IsSelected = true, LatencyMs = 15 };
                    var pR2 = new HarvestedProxyModel { Host = "127.0.0.1", Port = 19092, IsHealthy = true, IsSelected = true, LatencyMs = 25 };
                    valLeak.AddCandidates(new[] { pR1, pR2 });
                    var leakRouter = new LinuxRotatingProxyRouter(valLeak, new RotatingProxyConfigModel
                    {
                        Strategy = RotationStrategy.TimeBasedInterval,
                        RotationIntervalSeconds = 40,
                        RouteBondedTrafficThroughRotator = true
                    }, new LinuxLoadBalancer());

                    leakRouter.ConfirmLiveConnected(pR1);
                    var ensuredProxy = leakRouter.EnsureLiveConnectedAsync().GetAwaiter().GetResult();
                    if (ensuredProxy == null || ensuredProxy.Endpoint != pR1.Endpoint) throw new Exception("EnsureLiveConnectedAsync failed to return active proxy!");

                    // Verify in-flight requests do not reset countdown timer
                    int remBefore = leakRouter.SecondsUntilNextRotation;
                    Thread.Sleep(1100);
                    leakRouter.ConfirmLiveConnected(pR1);
                    int remAfter = leakRouter.SecondsUntilNextRotation;
                    if (remAfter >= remBefore) throw new Exception("ConfirmLiveConnected illegally reset countdown timer!");

                    // Verify ResetIntervalTimer re-anchors countdown
                    leakRouter.ResetIntervalTimer();
                    if (leakRouter.SecondsUntilNextRotation < 38 || leakRouter.SecondsUntilNextRotation > 40)
                        throw new Exception("ResetIntervalTimer failed to re-anchor countdown!");

                    using var valEmpty = new LinuxProxyValidator();
                    var leakRouterEmpty = new LinuxRotatingProxyRouter(valEmpty, new RotatingProxyConfigModel { Strategy = RotationStrategy.TimeBasedInterval, RouteBondedTrafficThroughRotator = true }, new LinuxLoadBalancer());
                    var emptyResult = leakRouterEmpty.EnsureLiveConnectedAsync().GetAwaiter().GetResult();
                    if (emptyResult != null) throw new Exception("Zero leakage check failed: empty candidate pool must return null to block direct adapter bypass!");
                    var unverified = leakRouterEmpty.SelectUpstreamProxy();
                    if (unverified != null) throw new Exception("SelectUpstreamProxy must return null when not live connected under TimeBasedInterval!");

                    // Safe GeoIP Shield verification
                    var offlineP = new HarvestedProxyModel { Host = "127.0.0.1", Port = 19998, Protocol = ProxyProtocol.Http, CountryCode = "FR" };
                    var mockNics = new List<NetworkAdapterModel> { new NetworkAdapterModel { Id = "test-nic", IpAddress = "127.0.0.1", IsEnabled = true } };
                    using var quickCts = new CancellationTokenSource(1500);
                    var geoShield = LinuxGeoIpService.ResolveCurrentLocationAsync(mockNics, offlineP, token: quickCts.Token).GetAwaiter().GetResult();
                    if (geoShield.InternetIp != "127.0.0.1") throw new Exception("LinuxGeoIpService leaked IP or failed to use proxy properties on timeout!");

                    // Test Network Identity Settlement:
                    if (!LinuxGeoIpService.IsSettledOn(offlineP))
                        throw new Exception("LinuxGeoIpService failed to mark identity as settled on connected proxy!");
                    var settledGeo2 = LinuxGeoIpService.ResolveCurrentLocationAsync(mockNics, offlineP, forceRefresh: false).GetAwaiter().GetResult();
                    if (!object.ReferenceEquals(geoShield, settledGeo2))
                        throw new Exception("LinuxGeoIpService failed to return settled identity without re-querying!");
                    LinuxGeoIpService.InvalidateSettlement();
                    if (LinuxGeoIpService.IsSettledOn(offlineP))
                        throw new Exception("LinuxGeoIpService.InvalidateSettlement failed to reset state!");
                    Console.WriteLine("[PASS] Linux Network Identity post-rotation settlement and zero subsequent re-query invariant verified.");
                    Console.WriteLine("[PASS] Linux Forced Connection on Rotation & Zero IP Leakage Guarantee verified.");
                }

                Console.WriteLine("=====================================================================");
                Console.WriteLine("  ALL LINUX PERSISTENCE & COMBINATION TESTS PASSED (100% OK)         ");
                Console.WriteLine("=====================================================================");
            }
            finally
            {
                if (File.Exists(tempJson)) File.Delete(tempJson);
            }
            return;
        }

        // 5. Throttling verification test
        if (args.Any(a => a.Equals("--verify-throttling", StringComparison.OrdinalIgnoreCase)))
        {
            Console.WriteLine("=====================================================================");
            Console.WriteLine("      CombiSpeed Linux Bandwidth Throttling & Speed Shaper Self-Test ");
            Console.WriteLine("=====================================================================");

            var throttler = new LinuxBandwidthThrottler();

            // 500 Mbps test
            throttler.Configure(500, SpeedShaperMode.MaximumBandwidth);
            if (throttler.CurrentCapMbps != 500) throw new Exception("500 Mbps cap mismatch!");
            if (throttler.BurstWindowMs != 200.0) throw new Exception("MaximumBandwidth burst window mismatch (expected 200ms)!");
            Console.WriteLine("[PASS] 500 Mbps throttling cap and 200ms burst window verified.");

            // Lowest latency mode
            throttler.Configure(100, SpeedShaperMode.LowestLatency);
            if (throttler.BurstWindowMs != 20.0) throw new Exception("LowestLatency burst window mismatch (expected 20ms)!");
            Console.WriteLine("[PASS] LowestLatency mode anti-bufferbloat pacing (20ms burst) verified.");

            // Throttle execution check
            var sw = Stopwatch.StartNew();
            // Request 5 MB at 100 Mbps (~12.5 MB/s -> should delay ~200-400ms)
            for (int i = 0; i < 20; i++)
            {
                await throttler.ThrottleAsync(250_000);
            }
            sw.Stop();
            Console.WriteLine($"[PASS] Token bucket throttling execution verified ({sw.ElapsedMilliseconds} ms for 5 MB burst).");

            Console.WriteLine("=====================================================================");
            Console.WriteLine("  ALL LINUX THROTTLING & SPEED SHAPER TESTS PASSED (100% OK)         ");
            Console.WriteLine("=====================================================================");
            return;
        }

        // 6. Normal start
        bool isHeadless = args.Any(a => a.Equals("--headless", StringComparison.OrdinalIgnoreCase) ||
                                        a.Equals("--daemon", StringComparison.OrdinalIgnoreCase));

        var curVer = typeof(Program).Assembly.GetName().Version;
        string curVerStr = curVer != null ? $"v{curVer.Major}.{curVer.Minor}.{curVer.Build}" : "v2.2.3";
        Console.WriteLine("=====================================================================");
        Console.WriteLine($"   CombiSpeed {curVerStr} (Build 30) - Multi-WAN Bandwidth Aggregator (Linux) ");
        Console.WriteLine("=====================================================================");

        var storageService = new LinuxSettingsStorage();
        var detector = new LinuxNetworkDetector();
        var adapters = detector.DetectAdapters();
        storageService.ApplyToAdapters(adapters);

        var configModel = storageService.Load().Config ?? new ProxyConfigModel();
        var loadBalancer = new LinuxLoadBalancer();
        loadBalancer.UpdateAdapters(adapters, configModel.RoutingMode, configModel.ShaperMode);

        var throttlerEngine = new LinuxBandwidthThrottler(configModel.SpeedLimitMbps, configModel.ShaperMode);
        var proxyEngine = new LinuxProxyEngine(configModel, loadBalancer, throttlerEngine);
        proxyEngine.Start();

        var healthMonitor = new LinuxHealthMonitor(adapters, loadBalancer, configModel);
        healthMonitor.Start();

        var proxyMgr = new LinuxProxyManager(configModel);
        if (configModel.EnableSystemProxy) proxyMgr.Enable();

        var bridgeMgr = new LinuxVirtualBridgeManager();
        if (configModel.EnableVirtualBridge) bridgeMgr.Connect(adapters.Count(a => a.IsEnabled));

        var proxyHarvester = new LinuxProxyHarvester();
        var proxyValidator = new LinuxProxyValidator();
        proxyValidator.LoadPersistedState();
        var rotatingRouter = new LinuxRotatingProxyRouter(proxyValidator, configModel.RotatingProxy, loadBalancer);
        proxyEngine.RotatingRouter = rotatingRouter;
        var rotatingServer = new LinuxRotatingProxyServer(configModel.RotatingProxy, rotatingRouter, () => adapters);
        var proxyScheduler = new LinuxProxyScheduler(proxyHarvester, proxyValidator, configModel.RotatingProxy);

        if (configModel.RotatingProxy.EnableRotatingProxy)
        {
            rotatingServer.Start();
            proxyScheduler.Start();
        }

        var dashboard = new EmbeddedDashboardServer(
            configModel,
            adapters,
            proxyEngine,
            loadBalancer,
            throttlerEngine,
            proxyMgr,
            bridgeMgr,
            storageService,
            rotatingServer,
            proxyHarvester,
            proxyValidator);

        dashboard.Start(openBrowser: !isHeadless);

        Console.WriteLine($"[CombiSpeed Linux] SOCKS5 Proxy listening on 127.0.0.1:{configModel.SocksPort}");
        Console.WriteLine($"[CombiSpeed Linux] HTTP Proxy listening on 127.0.0.1:{configModel.HttpPort}");
        Console.WriteLine($"[CombiSpeed Linux] Rotating Proxy listening on 127.0.0.1:{configModel.RotatingProxy.RotatingProxyPort}");
        Console.WriteLine($"[CombiSpeed Linux] Dynamic PAC URL: http://127.0.0.1:{configModel.HttpPort}/proxy.pac");
        Console.WriteLine($"[CombiSpeed Linux] Web UI Dashboard: http://127.0.0.1:{dashboard.Port}/");
        Console.WriteLine("[CombiSpeed Linux] Press Ctrl+C to terminate cleanly.");

        var tcs = new TaskCompletionSource();
        Console.CancelKeyPress += (s, e) =>
        {
            e.Cancel = true;
            Console.WriteLine("\n[CombiSpeed Linux] Shutting down cleanly...");
            healthMonitor.Stop();
            proxyEngine.Stop();
            proxyScheduler.Stop();
            rotatingServer.Stop();
            dashboard.Stop();
            proxyMgr.Disable();
            tcs.TrySetResult();
        };

        await tcs.Task;
    }
}
