# CombiSpeed - Project ToDo Tracker (C# .NET Edition)

## Milestone 1: C# .NET Architecture & Solution Setup [COMPLETED]
- [x] Verify .NET SDK and Windows Desktop runtime availability (.NET 8.0 Windows Desktop).
- [x] Initialize `CombiSpeed.sln` and `CombiSpeed.csproj` (`net8.0-windows` WPF application).
- [x] Define core models (`NetworkAdapterModel.cs`, `TelemetryModel.cs`, `ProxyConfigModel.cs`, `AuditLogModel.cs`).
- [x] Implement `NetworkDetector.cs`: Native .NET `NetworkInterface` + WMI/PowerShell integration to detect all active NICs (Ethernet, Wi-Fi, Cellular, Bridge).
- [x] Implement `HealthMonitor.cs`: Real-time RTT ping and latency probing via raw sockets bound to adapter local IPv4.
- [x] Implement `LoadBalancerEngine.cs`: High-concurrency routing (Weighted Round-Robin, Equal Share, Least-Latency, Failover).

## Milestone 2: Native High-Performance Proxy Engine [COMPLETED]
- [x] Implement `ProxyEngine.cs`: Async multi-threaded socket server with duplex stream piping.
- [x] Implement `Socks5Handler`: RFC 1928 SOCKS5 proxy protocol with adapter socket binding (`Socket.Bind(new IPEndPoint(adapterIp, 0))`).
- [x] Implement `HttpProxyHandler`: HTTP & HTTPS `CONNECT` tunneling proxy with adapter socket binding.
- [x] Implement `ThroughputMonitor`: Thread-safe byte counters tracking per-adapter and aggregate download/upload speeds (KB/s, MB/s).
- [x] Implement `WindowsProxyManager.cs`: 1-click Windows System Proxy toggle via WinINet registry and `InternetSetOption` API with fail-safe auto-revert.

## Milestone 3: Cyberpunk Glassmorphic WPF Dashboard [COMPLETED]
- [x] Custom dark glassmorphic window styling with frameless borderless draggable titlebar.
- [x] Master Glowing Power Toggle with animated state indicators.
- [x] Real-time 4-card telemetry metrics (Bonded Rx, Bonded Tx, Active Sockets, Transferred Data Volume & Uptime).
- [x] Dynamic 60-Second Real-Time Scrolling Bandwidth Waveform Graph (WPF Polyline / Canvas geometry).
- [x] Adapter Cards with real-time ping badge, link speed, per-adapter live speedometer, and interactive weight percentage sliders.
- [x] Live Connection Audit Stream with filter search and clear functionality.
- [x] Built-in Multi-Stream Speed Benchmark dialog (testing individual vs bonded throughput).
- [x] Settings dialog for custom proxy ports and load balancing modes.

## Milestone 4: One-Click Start, Stop & Installer Scripts [COMPLETED]
- [x] Add CLI arguments parsing (`--start`, `--stop`, `--minimized`) and IPC in `App.xaml.cs`.
- [x] Create `Start-CombiSpeed.bat`: 1-click launcher that launches CombiSpeed and automatically activates bonding mode.
- [x] Create `Stop-CombiSpeed.bat`: 1-click stopper that halts running instances and safely resets Windows proxy settings.
- [x] Create `Install-CombiSpeed.bat`: 1-click automated installer deploying to `%LOCALAPPDATA%\Programs\CombiSpeed`, creating Desktop & Start Menu shortcuts, and registering in Windows "Add or Remove Programs".
- [x] Create `Uninstall-CombiSpeed.bat`: Clean uninstaller removing files, shortcuts, and registry entries.
- [x] Embed native application icon (`app.ico`) in `.csproj`, window icons, desktop shortcuts, and executable metadata.
- [x] Test and verify start, stop, installer, and uninstaller flows.
- [x] Update documentation (`ReadMe.md`, `KnownIssues.md`, `ReleaseNotes.md`, `version.json`).
- [x] Git commit and tag `v1.1.1`.

## Milestone 5: Virtual VPN / Adapter Connection & Bandwidth Bridge Subsystem [COMPLETED]
- [x] Design and implement `VirtualBridgeModel.cs` for Windows virtual adapter and bonded bridge telemetry.
- [x] Implement `VirtualBridgeManager.cs`: Native Windows VPN adapter connection provisioning via `Add-VpnConnection` and user-mode phonebook (`rasphone.pbk`) with zero UAC friction.
- [x] Implement `VirtualBridgeServer.cs`: Dedicated high-throughput local tunnel gateway (port 8443) dispatching connections across physical NICs with Smooth Weighted Round Robin.
- [x] Implement mathematically optimal Smooth Weighted Round Robin (SWRR) in `LoadBalancerEngine.cs` to strictly enforce user % bandwidth allocations without burstiness or clustering.
- [x] Implement dynamic Effective % of Bonded Pool calculation (`RecalculateEffectivePercentages`) across active physical adapters with real-time UI updates.
- [x] Add Cyberpunk Virtual Bonded Bridge Card in `MainWindow.xaml`:
  - Real-time connection status badge (`BONDED & ACTIVE` / `READY TO CONNECT`).
  - Merged physical adapters summary text with active percentages.
  - Multi-Color Segmented Bandwidth Distribution Bar visually rendering each adapter's proportional share.
  - 1-Click buttons: `Toggle Bridge`, `View in Windows (ncpa.cpl)`, `Re-provision`.
- [x] Enhance individual physical adapter cards with distinct accent colors, `BANDWIDTH: XX.X% of Bonded Pool` indicator, and live speedometers.
- [x] Update `SettingsWindow` to configure Virtual Bridge port and auto-connect toggle.
- [x] Update `Start-CombiSpeed.bat`, `Stop-CombiSpeed.bat`, `Install-CombiSpeed.bat`, and `Uninstall-CombiSpeed.bat` to manage the Virtual Bridge lifecycle cleanly.
- [x] Increment version to `1.2.0` (versionCode: 4) and verify release build.

## Milestone 6: Enterprise & High-Performance Capabilities [COMPLETED]
- [x] Implement PAC (Proxy Auto-Config) rule generator & models (`PacRuleModel.cs`, `PacConfigModel.cs`) with RFC-compliant JavaScript compilation (`FindProxyForURL`).
- [x] Embed dynamic PAC script server in `ProxyEngine.cs` serving `http://127.0.0.1:8080/proxy.pac` with zero port overhead.
- [x] Add Windows `AutoConfigURL` registry and WinINet hook in `WindowsProxyManager.cs` (`EnablePac`/`DisablePac`).
- [x] Implement PAC Rule Editor and Preview dialog in `SettingsWindow.xaml` and `SettingsWindow.xaml.cs`.
- [x] Implement RFC 1928 SOCKS5 UDP Associate Relay (`Socks5UdpRelay.cs`) with physical adapter socket binding (`Socket.Bind(new IPEndPoint(adapterIp, 0))`) for gaming, VoIP, DNS, and UDP video acceleration.
- [x] Implement Headless Execution Engine (`HeadlessEngine.cs`) and Windows Service mode (`--service`, `--headless`, `--proxy`).
- [x] Add CLI Service management commands (`--service-install`, `--service-uninstall`, `--service-start`, `--service-stop`).
- [x] Create 1-click Windows Service management scripts: `Install-Service.bat` and `Uninstall-Service.bat`.
- [x] Update `Install-CombiSpeed.bat`, `Stop-CombiSpeed.bat`, and `Uninstall-CombiSpeed.bat` for service lifecycle integration.
- [x] Increment version to `1.3.0` (versionCode: 5) and verify release build.

## Milestone 7: Adapter Settings & Combination Profiles Persistence Subsystem [COMPLETED]
- [x] Design persistence models (`AdapterProfileModel.cs`: `AdapterSettingItem`, `CombinationProfileModel`, `PersistedAppDataModel`).
- [x] Implement `ConfigurationStore.cs`:
  - Persistent storage in `%LOCALAPPDATA%\CombiSpeed\adapter_settings.json`.
  - Atomic two-stage file commits (`.tmp` -> replace) to prevent corruption during sudden power-off.
  - Debounced auto-save (400ms) on slider dragging and toggle changes.
  - Multi-attribute adapter binding (stable MAC address primary key with Name fallback).
  - Combination profiles management (Save, Switch, Delete).
- [x] Implement Cyberpunk `InputDialog.xaml` and `InputDialog.xaml.cs` for saving named combination profiles.
- [x] Enhance `MainViewModel.cs` to integrate `ConfigurationStore`:
  - Automatic restore of enabled adapters and weight percentages on application launch and rescan.
  - Automatic restore of Proxy and Virtual Bridge configurations.
  - Immediate save on application exit.
  - Profile switcher and auto-save timestamp badge.
- [x] Update `MainWindow.xaml`:
  - Added "ADAPTER COMBINATIONS & ALLOCATION" header toolbar.
  - Real-time Auto-Save status badge (`💾 Auto-Saved: HH:mm:ss`).
  - Combination profile selector dropdown.
  - 1-Click "💾 Save Combination" and "+ New Profile" buttons.
- [x] Integrated `ConfigurationStore` with `HeadlessEngine.cs` for headless daemon and Windows Service auto-restore.
- [x] Added `--verify-persistence` CLI diagnostic suite and verified 100% test pass rate.
- [x] Updated `Install-CombiSpeed.bat` and `Uninstall-CombiSpeed.bat` to handle configuration lifecycle.
- [x] Increment version to `1.3.1` (versionCode: 6) and verify release build.

## Milestone 8: Real-Time Bandwidth Throttling & Speed Shaper Subsystem [COMPLETED]
- [x] Design and implement `BandwidthThrottler.cs` using high-precision asynchronous Token Bucket algorithm.
- [x] Implement real-time byte rate limiting in `ProxyEngine.cs` for HTTP, HTTPS CONNECT, and SOCKS5 TCP streaming.
- [x] Implement real-time packet rate limiting in `Socks5UdpRelay.cs` for UDP Associate uploads and downloads.
- [x] Implement real-time stream rate limiting in `VirtualBridgeServer.cs` for Windows Virtual Bonded Bridge adapter connections.
- [x] Support Proportional Bandwidth Shaping: strictly allocates and throttles byte rates across combined adapters according to user-configured percentage weights.
- [x] Add configurable global speed caps (Presets: Unlimited, 2 MB/s, 5 MB/s, 10 MB/s, 20 MB/s, 50 MB/s, 100 MB/s, Custom) and per-adapter speed limits.
- [x] Add Bandwidth Throttling & Speed Shaper toolbar to `MainWindow.xaml` with live status badge and quick throttle preset selector.
- [x] Enhance individual adapter cards with real-time `⚡ Capped: XX MB/s` allocation indicators.
- [x] Add Bandwidth Throttling settings section in `SettingsWindow.xaml` and `SettingsWindow.xaml.cs`.
- [x] Integrate Throttling state and per-adapter speed limits into `ConfigurationStore` for automatic persistence across reboots.
- [x] Integrate Throttling into `HeadlessEngine.cs` for Windows Service and CLI background execution.
- [x] Add `--verify-throttling` CLI diagnostic test suite and verified 100% test pass rate.
- [x] Increment version to `1.3.2` (versionCode: 7) and publish release binaries.

## Milestone 9: Production Release v1.3.3 Build & Packaging [COMPLETED]
- [x] Increment version to `1.3.3` and `versionCode: 8` in `CombiSpeed.csproj` and `version.json`.
- [x] Execute clean build and publish release binaries to `publish/` for `win-x64` with 0 warnings and 0 errors.
- [x] Create standalone zipped release archive (`publish/CombiSpeed-v1.3.3-win-x64.zip`) containing binaries, icons, launcher scripts, and uninstaller.
- [x] Run automated regression test suites (`--verify-persistence`, `--verify-throttling`) and confirm 100% pass rates.
- [x] Synchronize documentation (`ReadMe.md`, `ReleaseNotes.md`, `KnownIssues.md`, `ToDos.md`).
- [x] Commit changes to git and create release tag `v1.3.3`.

## Milestone 10: Application Version Visibility & v1.3.4 Release [COMPLETED]
- [x] Increment version to 1.3.4 and ersionCode: 9 in CombiSpeed.csproj and ersion.json.
- [x] Expose AppVersion, AppVersionFull, and WindowTitle in MainViewModel.cs.
- [x] Add Cyberpunk version badge to custom TitleBar in MainWindow.xaml next to application branding.
- [x] Integrate pinned glassmorphic footer status bar in MainWindow.xaml displaying full build attribution, auto-sync status, and runtime environment.
- [x] Add --version, -v, and /version CLI argument flags in App.xaml.cs.
- [x] Execute clean build and publish release binaries to publish/ with 0 warnings and 0 errors.
- [x] Create standalone zipped release archive (publish/CombiSpeed-v1.3.4-win-x64.zip).
- [x] Validate automated test suites (--verify-throttling, --verify-persistence) and verify 100% pass rates.
- [x] Synchronize documentation (ReadMe.md, ReleaseNotes.md, KnownIssues.md, ToDos.md, 	ask_log.json).
- [x] Commit changes to git and create release tag 1.3.4.

## Milestone 11: 500 Mbps Bandwidth Throttling & Custom Throttling Parameters [COMPLETED]
- [x] Increment version to 1.3.5 and ersionCode: 10 in CombiSpeed.csproj and ersion.json.
- [x] Expand throttling presets in MainViewModel.cs up to 500 Mbps (62.5 MB/s).
- [x] Implement CustomThrottleDialog.xaml modal window allowing users to enter custom speed caps, multi-unit rates (Mbps, MB/s, Kbps, KB/s), burst tolerance window, and per-adapter limits.
- [x] Add ⚙ Custom... button to the Bandwidth Throttling toolbar in MainWindow.xaml and wire Custom... dropdown action.
- [x] Update SettingsWindow.xaml and SettingsWindow.xaml.cs to support custom speed limits in Mbps / MB/s and configurable burst window.
- [x] Support configurable Token Bucket burst window (BurstToleranceSeconds) in BandwidthThrottler.cs and ProxyConfigModel.cs.
- [x] Add CustomSpeedLimitMbps to NetworkAdapterModel.cs for direct two-way per-adapter speed limit editing.
- [x] Update --verify-throttling test suite with 500 Mbps cap validation, parameter conversion checks, and per-adapter overrides (100% pass rate).
- [x] Package release distribution publish/CombiSpeed-v1.3.5-win-x64.zip.
- [x] Synchronize documentation (ReadMe.md, ReleaseNotes.md, KnownIssues.md, ToDos.md, task_log.json).
- [x] Commit changes to git and create release tag v1.3.5.

## Milestone 12: Dynamic Cross-Connection Speed Shaper & Latency Modes [COMPLETED]
- [x] Increment version to 1.3.6 and versionCode: 11 in CombiSpeed.csproj, version.json, MainViewModel.cs, and App.xaml.cs.
- [x] Define SpeedShaperMode enum (MaximumBandwidth, LowestLatency, BalancedDynamic) and wire into ProxyConfigModel.cs.
- [x] Implement real-time dynamic traffic shaping across connections in BandwidthThrottler.cs:
  - Mode-driven burst buffer sizing (CalculateOptimalBurstSeconds): 150ms-250ms for MaximumBandwidth (TCP congestion window expansion), 20ms for LowestLatency (anti-bufferbloat pacing).
  - Dynamic inverse-latency scoring (1000.0 / PingMs) shifting capacity toward lower-ping interfaces when in LowestLatency mode.
  - Throughput-weighted capacity allocation prioritizing higher-bandwidth lines when in MaximumBandwidth mode.
  - Dynamic cross-connection capacity borrowing: fast connections borrow idle headroom from the global token pool.
  - Dynamic real-time adaptation hook AdaptDynamically(...) called on live telemetry updates.
- [x] Integrate dynamic shaper mode into LoadBalancerEngine.cs for smooth latency-weighted SWRR connection routing.
- [x] Connect MainViewModel.cs to _healthMonitor.HealthUpdated to trigger real-time dynamic shaper adaptation as RTT latency and packet loss fluctuate.
- [x] Add dynamic speed shaper mode selector ComboBox (🚀 Maximum Bandwidth, ⚡ Lowest Latency / Ping, ⚖ Balanced Dynamic) to the Bandwidth Throttling toolbar in MainWindow.xaml.
- [x] Update CustomThrottleDialog.xaml and CustomThrottleDialog.xaml.cs with dedicated DYNAMIC SPEED SHAPER OPTIMIZATION MODE section, mode radio buttons, automatic burst window alignment, and dynamic cross-connection adaptation checkbox.
- [x] Update SettingsWindow.xaml and SettingsWindow.xaml.cs with shaper mode and dynamic adaptation persistence.
- [x] Implement automated verification tests in App.xaml.cs (--verify-throttling step verifying burst expansion, anti-bufferbloat, cross-connection dynamic adaptation, and persistence). Verified 100% pass rate.
- [x] Execute clean build and publish release binaries to publish/ with 0 warnings and 0 errors.
- [x] Create standalone zipped release archive (publish/CombiSpeed-v1.3.6-win-x64.zip).
- [x] Synchronize documentation (ReadMe.md, ReleaseNotes.md, KnownIssues.md, ToDos.md, task_log.json).
- [x] Commit changes to git and create release tag v1.3.6.

## Milestone 13: UI/UX Redesign & Accessibility (WCAG 2.1 AA) [COMPLETED]
- [x] Increment version to 1.4.0 and versionCode: 12 in CombiSpeed.csproj, version.json, MainViewModel.cs, App.xaml.cs, and Install-CombiSpeed.bat.
- [x] Implement Modern Segmented Tabbed Navigation Bar (⚡ Overview & Dashboard, 🖧 Combined Adapters, 🚀 Speed Shaper & QoS, 📜 Connection Audit).
- [x] Implement WCAG 2.1 AA Accessible High Contrast Mode with dynamic theme brush updates (#030712 deep black, #38BDF8 stark cyan borders, #FFFFFF high-luminance text).
- [x] Implement Dynamic UI & Font Scaling (100%, 115%, 130%) using root LayoutTransform scale transforms for zero text clipping on high-DPI displays.
- [x] Implement Reduce Motion mode for vestibular safety, disabling pulsing LED animations and smoothing waveform redraws.
- [x] Implement Screen Reader Optimization with comprehensive AutomationProperties.Name and help texts across all controls.
- [x] Add high-visibility keyboard focus rings (FocusVisualStyle) and global access key bindings (Space, Alt+P, Alt+B, Alt+W, Alt+R, Alt+A, Alt+S, Alt+H, Ctrl+1-4).
- [x] Create dedicated AccessibilityDialog.xaml and AccessibilityDialog.xaml.cs modal window.
- [x] Add Accessibility & Display Preferences section in SettingsWindow.xaml and SettingsWindow.xaml.cs.
- [x] Create custom accessible dark ComboBox and Slider styles replacing default Windows classic controls.
- [x] Add automated accessibility persistence test suite in App.xaml.cs (--verify-persistence) and verify 100% test pass rate.
- [x] Execute clean build and publish release binaries to publish/ with 0 warnings and 0 errors.
- [x] Create standalone zipped release archive (publish/CombiSpeed-v1.4.0-win-x64.zip).
- [x] Synchronize documentation (ReadMe.md, ReleaseNotes.md, KnownIssues.md, ToDos.md, task_log.json).
- [x] Commit changes to git and create release tag v1.4.0.


## Milestone 14: High-Contrast Dropdowns & Text Readability Overhaul [COMPLETED]
- [x] Increment version to 1.4.1 and versionCode: 13 in CombiSpeed.csproj, version.json, MainViewModel.cs, App.xaml.cs, and Install-CombiSpeed.bat.
- [x] Build and integrate a bulletproof custom dark ComboBox ControlTemplate with dark toggle button (#131D33), glowing cyan chevron icon (#00F0FF), dark popup border (#0B1120), and explicit white text (#FFFFFF) resolving white-on-white / black-on-dark rendering issues.
- [x] Register global default styles for TextBlock and Label with default Foreground="#F8FAFC" to prevent system fallback to black text on dark surfaces.
- [x] Overhaul all text label colors across the application (MainWindow.xaml, SettingsWindow.xaml, CustomThrottleDialog.xaml, AccessibilityDialog.xaml, InputDialog.xaml, SpeedTestWindow.xaml) replacing dim #94A3B8 / #334155 with high-luminance colors (#FFFFFF, #38BDF8, #F1F5F9, #CBD5E1) achieving 14:1+ contrast ratios.
- [x] Style DataGrid column headers and cells with dark accessible theme.
- [x] Upgrade SegmentedTabItem and SegmentedTabButton unselected state text to #E2E8F0.
- [x] Execute clean build and publish release binaries to publish/ with 0 warnings and 0 errors.
- [x] Validate automated test suites (--verify-persistence, --verify-throttling, --version) and verify 100% pass rates.
- [x] Create standalone zipped release archive (publish/CombiSpeed-v1.4.1-win-x64.zip).
- [x] Synchronize documentation (ReadMe.md, ReleaseNotes.md, KnownIssues.md, ToDos.md, task_log.json).
- [x] Commit changes to git and create release tag v1.4.1.

## Milestone 15: PAC Export & Multi-OS Separate Architecture (Windows, Linux, macOS) [COMPLETED]
- [x] Increment version to 2.0.0 and versionCode: 14 across all project definitions (CombiSpeed.csproj, CombiSpeed.Linux.csproj, CombiSpeed.macOS.csproj, version.json, MainViewModel.cs, App.xaml.cs, Install-CombiSpeed.bat, and Info.plist).
- [x] Implement PAC (Proxy Auto-Config) file saving and direct exporting in Windows WPF SettingsWindow.xaml ("💾 Export PAC File..." button) and SettingsWindow.xaml.cs using SaveFileDialog (.pac, .js, *.* filters).
- [x] Add CLI argument --export-pac <path> across Windows, Linux, and macOS engines allowing automated terminal and script PAC generation.
- [x] Design and implement dedicated, independent Linux codebase (CombiSpeed-Linux/):
  - Created CombiSpeed.Linux.csproj targeting net8.0.
  - Implemented LinuxNetworkDetector.cs reading /sys/class/net and native interfaces.
  - Implemented LinuxProxyEngine.cs with SO_BINDTODEVICE (socket opt 25) raw interface binding, SOCKS5 TCP/UDP, and HTTP/HTTPS CONNECT.
  - Implemented LinuxLoadBalancer.cs and LinuxBandwidthThrottler.cs with SWRR %, 500 Mbps rate limiting, dynamic latency/bandwidth modes, and cross-connection borrowing.
  - Implemented LinuxProxyManager.cs for GNOME gsettings and shell environment scripts (~/.config/combispeed/proxy.env).
  - Implemented embedded Cyberpunk Glassmorphic Dashboard SPA matching exact colors, tabs, waveforms, and WCAG AA accessibility.
  - Created Linux one-click scripts (start-combispeed.sh, stop-combispeed.sh, install-combispeed.sh, uninstall-combispeed.sh, combispeed.desktop).
- [x] Design and implement dedicated, independent macOS codebase (CombiSpeed-macOS/):
  - Created CombiSpeed.macOS.csproj targeting net8.0.
  - Implemented MacNetworkDetector.cs and MacProxyEngine.cs with IP_BOUND_IF / SO_DONTROUTE socket binding.
  - Implemented MacProxyManager.cs for macOS networksetup CLI proxy automation.
  - Implemented embedded Cyberpunk Glassmorphic Dashboard SPA with exact visual styling.
  - Created macOS one-click scripts (start-combispeed-mac.sh, stop-combispeed-mac.sh, install-combispeed-mac.sh, uninstall-combispeed-mac.sh) and Apple application bundle CombiSpeed.app/Contents/Info.plist.
- [x] Publish and package separate distributions per OS in publish/:
  - Windows: publish/windows/CombiSpeed-v2.0.0-win-x64.zip
  - Linux: publish/linux/CombiSpeed-v2.0.0-linux-x64.tar.gz and .zip
  - macOS: publish/macos/CombiSpeed-v2.0.0-macos-x64.tar.gz and .zip
- [x] Validate automated self-test suites across all platforms (--verify-persistence, --verify-throttling, --version, --export-pac) with 100% pass rates.
- [x] Synchronize documentation (ReadMe.md, ReleaseNotes.md, KnownIssues.md, ToDos.md, task_log.json).
- [x] Commit changes to git and create release tag v2.0.0.

## Milestone 16: Speed Benchmark Overhaul & Virtual Adapter Routing Protection [COMPLETED]
- [x] Increment version to 2.0.1 and versionCode: 15 across all project definitions (CombiSpeed.csproj, CombiSpeed.Linux.csproj, CombiSpeed.macOS.csproj, version.json, MainViewModel.cs, App.xaml.cs, Install-CombiSpeed.bat, Info.plist, Program.cs, and CyberpunkSpa.cs).
- [x] Diagnose and resolve Speed Benchmark freezing on Windows:
  - Added 1500ms pre-flight latency socket probe in SpeedTester.cs; unroutable or virtual host-only adapters (Hyper-V vEthernet, WSL) are immediately assigned 0 Mbps, preventing 21-42 second TCP SYN retransmission hangs.
  - Configured SocketsHttpHandler with UseProxy = false and Proxy = null, resolving 10049 WSAEADDRNOTAVAIL socket errors caused by physical interface sockets attempting to route to local proxy 127.0.0.1:8080.
  - Implemented ResolveHostIPv4Async to prevent IPv6 address family mismatches on IPv4-bound physical sockets.
  - Fixed event handler unsubscribe in SpeedTestWindow.xaml.cs on Closed event, eliminating handler leaks and UI race conditions.
  - Added --verify-benchmark CLI flag and validated multi-adapter throughput (189.7 Mbps Ethernet, 72.6 Mbps Wi-Fi, 169.7 Mbps bonded aggregation).
- [x] Implement native multi-stream speed benchmarking on Linux (LinuxSpeedTester.cs):
  - Async parallel socket throughput measurement with SO_BINDTODEVICE socket binding and pre-flight latency probe.
  - Wired to /api/speedtest/start in EmbeddedDashboardServer.cs and updated CyberpunkSpa.cs with real throughput, latency, boost %, and adapter list.
- [x] Implement native multi-stream speed benchmarking on macOS (MacSpeedTester.cs):
  - Async parallel socket throughput measurement with IP_BOUND_IF / SO_DONTROUTE socket binding and pre-flight routability checks.
  - Wired to /api/speedtest/start in EmbeddedDashboardServer.cs and updated CyberpunkSpa.cs with real throughput, latency, boost %, and adapter list.
- [x] Publish and package release artifacts in publish/:
  - Windows: publish/windows/CombiSpeed-v2.0.1-win-x64.zip
  - Linux: publish/linux/CombiSpeed-v2.0.1-linux-x64.tar.gz and .zip
  - macOS: publish/macos/CombiSpeed-v2.0.1-macos-x64.tar.gz and .zip
- [x] Execute clean builds and validate 100% test pass rate across --verify-benchmark, --verify-persistence, --verify-throttling.
- [x] Synchronize documentation (ReadMe.md, ReleaseNotes.md, KnownIssues.md, ToDos.md, task_log.json).
- [x] Commit changes to git and create release tag v2.0.1.

## Milestone 17: Speed Combining & Unified Bandwidth Pooling [COMPLETED]
- [x] Increment version to 2.0.2 and versionCode: 16 across all project definitions (CombiSpeed.csproj, CombiSpeed.Linux.csproj, CombiSpeed.macOS.csproj, version.json, MainViewModel.cs, App.xaml.cs, Install-CombiSpeed.bat, Info.plist, Program.cs, and CyberpunkSpa.cs).
- [x] Implement Combine Speeds Mode across BandwidthThrottler.cs and ProxyConfigModel.cs:
  - Add CombineSpeedsMode = true and set EnforceProportionalThrottling = false by default.
  - Pool aggregate bandwidth additively ($TotalSpeed = Speed_{NIC1} + Speed_{NIC2} + \dots$) across all active adapters.
  - Eliminate fractional bandwidth slicing where adapters were choked to sub-limits (e.g. 50% or 25%).
  - Ensure every adapter has access to the full combined limit, while global Token Bucket regulates the aggregate cap.
- [x] Implement Multi-NIC Parallel Range Chunk Speed Combiner in ProxyEngine.cs:
  - Added TryCombinedRangeDownloadAsync for HTTP GET downloads ($\ge 512\text{ KB}$ with HTTP Range support).
  - Fetches parallel byte-range chunks concurrently across all active physical adapters simultaneously, combining physical wire speeds for a single file download.
  - Transparent fallback to standard pipe for non-range or dynamic HTTP requests.
- [x] Update UI controls and preset text:
  - Preset updated to "Unlimited (Combined Speed)".
  - Status indicator updated to "Bandwidth: Combined Speed Aggregation (Active)".
  - Switched checkbox in CustomThrottleDialog.xaml and SettingsWindow.xaml to "Combine Speeds Mode (Pool aggregate bandwidth without splitting across connections)".
- [x] Update self-test test suites in App.xaml.cs:
  - Verified Combine Speeds Mode allocation (both adapters receive full combined capacity).
  - Verified live 1.5MB delay enforcement and 500 Mbps pool cap.
  - 100% test pass rate across --verify-throttling, --verify-persistence, --verify-benchmark.
- [x] Publish and package release artifacts in publish/:
  - Windows: publish/windows/CombiSpeed-v2.0.2-win-x64.zip
  - Linux: publish/linux/CombiSpeed-v2.0.2-linux-x64.tar.gz and .zip
  - macOS: publish/macos/CombiSpeed-v2.0.2-macos-x64.tar.gz and .zip
- [x] Synchronize documentation (ReadMe.md, ReleaseNotes.md, KnownIssues.md, ToDos.md, task_log.json).
- [x] Commit changes to git and create release tag v2.0.2.

## Milestone 18: Rotating Proxy Harvester & Multi-NIC Egress Dispatcher [COMPLETED]
- [x] Increment version to 2.1.0 and versionCode: 17 across all project definitions (CombiSpeed.csproj, CombiSpeed.Linux.csproj, CombiSpeed.macOS.csproj, version.json, MainViewModel.cs, App.xaml.cs, Install-CombiSpeed.bat, Info.plist, Program.cs, and CyberpunkSpa.cs).
- [x] Implement Phase 1: Ingestion & Live Multi-Protocol Validator:
  - Created HarvestedProxyModel.cs in Windows, Linux, and macOS supporting ProxyProtocol (HTTP, HTTPS, SOCKS4, SOCKS5), ProxyAnonymity (Transparent, Anonymous, Elite), latency tracking, fail count, and success rate.
  - Implemented ProxyHarvesterService.cs (LinuxProxyHarvester.cs, MacProxyHarvester.cs) with regex parsing for IP:PORT, PROTOCOL://IP:PORT, USER:PASS@IP:PORT, HTML table <td> tags, 10+ open-source proxy feeds, custom URL scraper, and local file import/export.
  - Implemented ProxyValidatorEngine.cs (LinuxProxyValidator.cs, MacProxyValidator.cs) with semaphore-bounded concurrent async probing across HTTP/HTTPS/SOCKS4/SOCKS5, real RTT calculation, anonymity verification, and auto-pruning.
- [x] Implement Phase 2: Rotating Proxy Router & Local Multi-NIC Socket Chaining MOAT:
  - Created RotatingProxyRouter.cs (LinuxRotatingProxyRouter.cs, MacRotatingProxyRouter.cs) supporting 5 dynamic dispatch strategies: RoundRobin, StickyDomain (consistent domain pinning), StickySession (configurable duration), LowestLatency (fastest tested RTT), and EliteOnly (highest anonymity tier).
  - Implemented Multi-NIC Egress Chaining: physical adapter socket binding (Socket.Bind(new IPEndPoint(adapterIp, 0))) chained with upstream rotating proxy servers, providing dual-layer anonymity and load aggregation.
  - Implemented RotatingProxyServer.cs (LinuxRotatingProxyServer.cs, MacRotatingProxyServer.cs) on port 8081 with duplex streaming, HTTP/HTTPS CONNECT tunneling, upstream SOCKS5 handshakes, and 2-attempt circuit-breaker retry.
  - Integrated with PAC script engine (PacRuleModel.cs, PacConfigModel.cs) to route targeted traffic via PacAction.RotatingProxy to 127.0.0.1:8081.
- [x] Implement Phase 3: Cyberpunk Dashboard UI & Multi-OS Parity:
  - Added Tab 4 "🔄 Rotating Proxy & Harvester" to Windows WPF MainWindow.xaml with real-time status indicators, pool stats, rotation strategy selector, quick actions (⚡ Harvest Feeds, 🩺 Validate Pool, ✂ Prune Dead, 🧹 Clear, 📤 Export, 📥 Import), and live DataGrid with protocol and anonymity badges.
  - Added /api/rotating-proxy/status, /api/rotating-proxy/pool, /api/rotating-proxy/harvest, /api/rotating-proxy/validate, /api/rotating-proxy/toggle REST endpoints to EmbeddedDashboardServer.cs on Linux and macOS.
  - Added dedicated Rotating Proxy tab and management controls to CyberpunkSpa.cs on Linux and macOS with live AJAX polling.
- [x] Implement Phase 4: Diagnostic Self-Tests & Multi-OS Verification:
  - Added --verify-rotator CLI self-test flag in App.xaml.cs verifying regex extraction, validator concurrency, Round-Robin rotation, Sticky Domain pinning, and port 8999 end-to-end loopback tunneling with 100% pass rate.
  - Re-validated --verify-throttling, --verify-persistence, and --verify-benchmark across Windows, Linux, and macOS.
- [x] Publish and package release artifacts in publish/:
  - Windows: publish/windows/CombiSpeed-v2.1.0-win-x64.zip
  - Linux: publish/linux/CombiSpeed-v2.1.0-linux-x64.tar.gz and .zip
  - macOS: publish/macos/CombiSpeed-v2.1.0-macos-x64.tar.gz and .zip
- [x] Synchronize documentation (ReadMe.md, ReleaseNotes.md, KnownIssues.md, ToDos.md, task_log.json).
- [x] Commit changes to git and create release tag v2.1.0.

## Milestone 19: Advanced Geo-Targeting, Upstream Auth & Background Scheduler [COMPLETED]
- [x] Increment version to 2.1.1 and versionCode: 18 across all project definitions (CombiSpeed.csproj, CombiSpeed.Linux.csproj, CombiSpeed.macOS.csproj, version.json, MainViewModel.cs, App.xaml.cs, Install-CombiSpeed.bat, Info.plist, Program.cs, and CyberpunkSpa.cs).
- [x] Implement GeoIP Country Code Detection & Geo-Targeted Filtering:
  - Extracted country codes from JSON feeds, HTML tables, and URL queries in ProxyHarvesterService.cs (LinuxProxyHarvester.cs, MacProxyHarvester.cs).
  - Added CountryFilter to RotatingProxyConfigModel and GetHealthyProxies query filtering.
  - Implemented regional selection with graceful fallback in RotatingProxyRouter.cs.
  - Added 1-click Country Filter dropdown (ALL, US, DE, GB, FR, CA, JP, NL, SG, IN) to Windows WPF Tab 4 and Linux/macOS Cyberpunk Web SPAs.
- [x] Implement Autonomous Background Re-Harvest & Health Validation Scheduler:
  - Created ProxySchedulerService.cs (LinuxProxyScheduler.cs, MacProxyScheduler.cs) managing non-blocking background timers.
  - Implemented automated 30-minute background candidate scraping from default and custom URLs.
  - Implemented automated 5-minute background health probing, latency refresh, and dead endpoint pruning.
  - Added UI toggles for Auto-Harvest and Auto-Check with persistent configuration storage.
- [x] Implement Upstream Proxy Authentication Support:
  - Added automatic Proxy-Authorization: Basic <base64> injection for HTTP and HTTPS CONNECT upstream proxy tunnels.
  - Added RFC 1929 Username/Password subnegotiation for SOCKS5 upstream proxies.
  - Added credentials authentication verification in ProxyValidatorEngine.cs.
- [x] Implement Modern JSON API Scraper & DataGrid UI Columns:
  - Added JSON array/object parser in ProxyHarvesterService.cs for modern JSON proxy APIs.
  - Added GEO country code columns to DataGrid in MainWindow.xaml and tables in CyberpunkSpa.cs.
- [x] Comprehensive Self-Test & Verification:
  - Expanded --verify-rotator self-test CLI verifying country filtering, JSON feed parsing, and scheduler lifecycle with 100% pass rate.
  - Re-validated --verify-throttling, --verify-persistence, and --verify-benchmark across all operating systems.
- [x] Publish and package release artifacts in publish/:
  - Windows: publish/windows/CombiSpeed-v2.1.1-win-x64.zip
  - Linux: publish/linux/CombiSpeed-v2.1.1-linux-x64.tar.gz and .zip
  - macOS: publish/macos/CombiSpeed-v2.1.1-macos-x64.tar.gz and .zip
- [x] Synchronize documentation (ReadMe.md, ReleaseNotes.md, KnownIssues.md, ToDos.md, task_log.json).
- [x] Commit changes to git and create release tag v2.1.1.

## Milestone 20: Windows Executable Startup XAML Fix & Crash Resilience [COMPLETED]
- [x] Increment version to 2.1.2 and versionCode: 19 across all project files (CombiSpeed.csproj, CombiSpeed.Linux.csproj, CombiSpeed.macOS.csproj, version.json, Install-CombiSpeed.bat, Info.plist).
- [x] Fix XamlParseException during MainWindow.xaml initialization by defining CyberComboBox and CyberCheckBox styles in App.xaml and chaining implicit styles.
- [x] Validate zero missing StaticResource references across all XAML files via automated regex static analysis.
- [x] Add global AppDomain and Dispatcher unhandled exception handlers with automated logging to %LOCALAPPDATA%\CombiSpeed\crash.log and user alert dialogs.
- [x] Verify live GUI startup, window instantiation, process lifecycle, and clean shutdown with 100% success.
- [x] Rebuild and publish release artifacts in publish/ for Windows, Linux, and macOS (v2.1.2 Build 19).
- [x] Synchronize documentation (ReadMe.md, ReleaseNotes.md, KnownIssues.md, ToDos.md, task_log.json).
- [x] Check in code and tag v2.1.2 in git.

## Milestone 21: Bulk Add & Edit Proxy Repository Sources / URLs [COMPLETED]
- [x] Increment version to 2.1.3 and versionCode: 20 across all project definitions (CombiSpeed.csproj, CombiSpeed.Linux.csproj, CombiSpeed.macOS.csproj, version.json, Install-CombiSpeed.bat, Info.plist).
- [x] Enhance RotatingProxyConfigModel with RepositorySources, GetEffectiveSources(), SetSourcesFromText(), and ResetSourcesToDefault() across Windows, Linux, and macOS.
- [x] Create Windows WPF ProxySourcesDialog.xaml and ProxySourcesDialog.xaml.cs with bulk multi-line text editor, active URL live counter, clipboard paste, and guidelines.
- [x] Add "🌐 Sources..." button to Tab 4 toolbar in MainWindow.xaml and wire event handler in MainWindow.xaml.cs.
- [x] Implement REST API endpoints in Linux and macOS EmbeddedDashboardServer.cs: GET /api/rotating-proxy/sources, POST /api/rotating-proxy/sources, and POST /api/rotating-proxy/sources/reset.
- [x] Integrate interactive Cyberpunk Web modal in CyberpunkSpa.cs for Linux and macOS with live AJAX persistence.
- [x] Wire effective sources into manual harvester and background 30-minute auto-harvest scheduler across all platforms.
- [x] Add [TEST 6/6] to --verify-rotator test suite validating bulk multi-line parsing, comment stripping, URL validation, and reset to defaults (100% pass rate).
- [x] Rebuild and publish standalone release packages in publish/ for Windows, Linux, and macOS (v2.1.3 Build 20).
- [x] Synchronize documentation (ReadMe.md, ReleaseNotes.md, KnownIssues.md, ToDos.md, task_log.json).
- [x] Commit changes to git and create release tag v2.1.3.

## Milestone 22: Multi-Faceted Sorting & Filtering for Proxy URLs [COMPLETED]
- [x] Increment version to 2.1.4 and versionCode: 21 across all project definitions (CombiSpeed.csproj, CombiSpeed.Linux.csproj, CombiSpeed.macOS.csproj, version.json, Install-CombiSpeed.bat, Info.plist).
- [x] Upgrade ProxyValidatorEngine (Windows, Linux, macOS) GetHealthyProxies() with maxLatencyMs, sourceFilter, and protocolFilter parameters.
- [x] Overhaul Windows WPF MainViewModel.cs with ProxySearchText, LatencyFilters, SelectedLatencyFilter, SourceFilters, SelectedSourceFilter, ProtocolFilters, SelectedProtocolFilter, SortOptions, SelectedSortOption, and FilteredCountText.
- [x] Implement real-time filtering, dynamic feed source extraction, and multi-criteria sorting in RefreshProxyCollection().
- [x] Add Cyberpunk filter toolbar to Tab 4 in MainWindow.xaml (search box, latency dropdown, source dropdown, protocol dropdown, sort dropdown, and count badge).
- [x] Enable DataGrid CanUserSortColumns="True" with explicit SortMemberPath attributes on all columns.
- [x] Add interactive Cyberpunk filtering toolbar and clickable table headers with bidirectional sorting to Linux and macOS CyberpunkSpa.cs.
- [x] Implement client-side JavaScript filtering, dynamic source extraction, and sorting in CyberpunkSpa.cs for Linux and macOS.
- [x] Add [TEST 7/7] to --verify-rotator test suite verifying latency filtering (<150ms, <300ms), source filtering, protocol filtering, and LowestLatency sorting (100% pass rate).
- [x] Rebuild and publish standalone release packages in publish/ for Windows, Linux, and macOS (v2.1.4 Build 21).
- [x] Synchronize documentation (ReadMe.md, ReleaseNotes.md, KnownIssues.md, ToDos.md, task_log.json).
- [x] Commit changes to git and create release tag v2.1.4.

## Milestone 23: Custom Throttling Dialog Initialization Fix [COMPLETED]
- [x] Increment version to 2.1.5 and versionCode: 22 across all project definitions (CombiSpeed.csproj, CombiSpeed.Linux.csproj, CombiSpeed.macOS.csproj, version.json, Install-CombiSpeed.bat, Info.plist).
- [x] Identify and resolve NullReferenceException in CustomThrottleDialog.xaml.cs triggered by early TextChanged event dispatch during XAML BAML deserialization.
- [x] Add private _isReady state gate preventing premature execution of UpdateEquivalents() and UI handlers before controls are instantiated.
- [x] Harden all event handlers (DownloadLimit_TextChanged, UploadLimit_TextChanged, DownloadUnit_SelectionChanged, UploadUnit_SelectionChanged, ShaperMode_SelectionChanged, AutoUpload_Checked, QuickCap_Click, ApplyButton_Click) with safe null-conditional guards.
- [x] Add automated STA-thread unit test in --verify-throttling to verify CustomThrottleDialog UI instantiation with zero exceptions.
- [x] Rebuild and publish standalone release packages in publish/ for Windows, Linux, and macOS (v2.1.5 Build 22).
- [x] Synchronize documentation (ReadMe.md, ReleaseNotes.md, KnownIssues.md, ToDos.md, task_log.json).
- [x] Commit changes to git and create release tag v2.1.5.

## Milestone 24: Expanded 255+ Global & Geo-Targeted Proxy Feeds [COMPLETED]
- [x] Increment version to 2.1.6 and versionCode: 23 across all project definitions (CombiSpeed.csproj, CombiSpeed.Linux.csproj, CombiSpeed.macOS.csproj, version.json, Install-CombiSpeed.bat, Info.plist).
- [x] Integrate 255 verified global and country-targeted proxy feeds across HTTPS, HTTP, SOCKS4, and SOCKS5 into HarvestedProxyModel.cs (Windows, Linux, macOS).
- [x] Implement smart legacy upgrade in GetEffectiveSources() ensuring existing installations automatically gain access to all 255 feeds while preserving custom user URLs.
- [x] Upgrade ProxyHarvesterService (Windows), LinuxProxyHarvester (Linux), and MacProxyHarvester (macOS) with SemaphoreSlim(16) bounded parallel concurrency.
- [x] Update --verify-rotator test suite to validate 255-source default reset and bulk ingestion (100% pass rate).
- [x] Rebuild and publish standalone release packages in publish/ for Windows, Linux, and macOS (v2.1.6 Build 23).
- [x] Synchronize documentation (ReadMe.md, ReleaseNotes.md, KnownIssues.md, ToDos.md, task_log.json).
- [x] Commit changes to git and create release tag v2.1.6.

## Milestone 25: Persistent Healthy Proxy Caching & Dynamic Unavailable Eviction [COMPLETED]
- [x] Increment version to 2.1.7 and versionCode: 24 across all project definitions (CombiSpeed.csproj, CombiSpeed.Linux.csproj, CombiSpeed.macOS.csproj, version.json, Install-CombiSpeed.bat, Info.plist).
- [x] Implement persistent disk storage for verified healthy proxies (`healthy_proxies.json`) in `ProxyValidatorEngine` (Windows), `LinuxProxyValidator` (Linux), and `MacProxyValidator` (macOS) ensuring only nodes with `IsHealthy == true && Failures == 0` are persisted.
- [x] Implement cold-startup pre-warming by auto-loading persisted healthy proxies into the active pool on launch in `MainViewModel.cs` (Windows), `CombiSpeed-Linux/Program.cs`, and `CombiSpeed-macOS/Program.cs`.
- [x] Implement dynamic immediate eviction via `MarkUnavailable(endpoint)` across router, server, and validator upon live routing socket connection/tunnel failures or health check validation failures.
- [x] Implement atomic `.tmp` file move and 400ms debounced disk saving to prevent I/O thrashing during parallel bulk validation.
- [x] Add automated test step `[TEST 8/8]` to `--verify-rotator` (Windows) and add persistence & eviction verification to `--verify-persistence` (Linux & macOS) (100% pass rate).
- [x] Rebuild and publish standalone release packages in `publish/` for Windows, Linux, and macOS (v2.1.7 Build 24).
- [x] Synchronize documentation (ReadMe.md, ReleaseNotes.md, KnownIssues.md, ToDos.md, task_log.json).
- [x] Commit changes to git and create release tag v2.1.7.

## Milestone 26: Socket Address Reuse & Intelligent Port Conflict Self-Healing [COMPLETED]
- [x] Increment version to 2.1.8 and versionCode: 25 across all project definitions (CombiSpeed.csproj, CombiSpeed.Linux.csproj, CombiSpeed.macOS.csproj, version.json, Install-CombiSpeed.bat, Info.plist).
- [x] Resolve `SocketException` ("Only one usage of each socket address is normally permitted", error 10048 / 10013) during Virtual Bridge and proxy engine startups.
- [x] Configure `ExclusiveAddressUse = false` and `SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true)` (`SO_REUSEADDR`) across all socket listener services (`VirtualBridgeServer`, `ProxyEngine`, `RotatingProxyServer`, `LinuxProxyEngine`, `MacProxyEngine`, `LinuxRotatingProxyServer`, `MacRotatingProxyServer`) allowing immediate re-binding when ports are in `TIME_WAIT` state.
- [x] Implement intelligent 20-attempt port conflict fallback scanning loops across all socket listeners, automatically binding to alternative open ports with clear audit log notifications if primary ports (8443, 8080, 1080, 8081) are occupied.
- [x] Ensure previous listener instances in `VirtualBridgeManager.StartBridgeAsync` and proxy engines are cleanly stopped and disposed prior to initiating new bindings.
- [x] Shield `MainViewModel.TogglePowerAsync()` and `ToggleVirtualBridgeAsync()` with top-level try-catch exception guards preventing unhandled UI crashes on connection startup.
- [x] Add automated port collision fallback test to `--verify-throttling` (Windows) and verify across Linux and macOS (100% pass rate).
- [x] Rebuild and publish standalone release packages in `publish/` for Windows, Linux, and macOS (v2.1.8 Build 25).
- [x] Synchronize documentation (ReadMe.md, ReleaseNotes.md, KnownIssues.md, ToDos.md, task_log.json).
- [x] Commit changes to git and create release tag v2.1.8.

## Milestone 27: Combined Adapters Rescan & Multi-Adapter Discovery [COMPLETED]
- [x] Increment version to 2.1.9 and versionCode: 26 across all project definitions (CombiSpeed.csproj, CombiSpeed.Linux.csproj, CombiSpeed.macOS.csproj, version.json, Install-CombiSpeed.bat, Info.plist).
- [x] Add prominent `⟳ Rescan Adapters` button directly to the Combined Adapters & Allocation tab header card (`MainWindow.xaml` for Windows WPF, and `CyberpunkSpa.cs` for Linux & macOS).
- [x] Add live combinable adapter count badge (`CombinableAdaptersCountText`, e.g. `4 Detected (3 Combined)`) to the header card toolbar.
- [x] Implement `TriggerImmediateCheck()` in `HealthMonitor.cs` to fire immediate ICMP ping probes for newly scanned adapters without waiting for timer ticks.
- [x] Implement dynamic Cyberpunk empty state banner in Tab 1 when `Adapters.Count == 0`, explaining connection requirements and providing a 1-click rescan button.
- [x] Implement transparent Connection Audit stream logging for adapter scans (`[NIC-SCAN] Rescanned network adapters: X detected (Y combined)`).
- [x] Implement `POST /api/adapters/rescan` REST endpoint in `EmbeddedDashboardServer.cs` for Linux and macOS.
- [x] Enhance Linux and macOS Web SPAs in `CyberpunkSpa.cs` with an interactive "⟳ Rescan Adapters" button, live loading feedback, adapter summary badge, and 0-adapter empty state handling.
- [x] Add automated test step to `--verify-persistence` on Windows, Linux, and macOS verifying adapter scanning and count reporting (100% pass rate).
- [x] Rebuild and publish standalone release packages in `publish/` for Windows, Linux, and macOS (v2.1.9 Build 26).
- [x] Synchronize documentation (ReadMe.md, ReleaseNotes.md, KnownIssues.md, ToDos.md, task_log.json).
- [x] Commit changes to git and create release tag v2.1.9.

## Milestone 28: Two-Stage Multi-Adapter Bonding with Selective Timely Proxy Rotation & Live GeoIP Resolution [COMPLETED]
- [x] Increment version to 2.2.0 and versionCode: 27 across all project definitions (CombiSpeed.csproj, CombiSpeed.Linux.csproj, CombiSpeed.macOS.csproj, version.json, Install-CombiSpeed.bat, Info.plist).
- [x] Implement two-stage decoupled routing pipeline in `ProxyEngine.cs`, `LinuxProxyEngine.cs`, and `MacProxyEngine.cs`: first bind physical sockets across active network adapters for combined throughput, then route outbound traffic through a selected rotating proxy when `RouteBondedTrafficThroughRotator` is active.
- [x] Implement `RotationStrategy.TimeBasedInterval` in `RotatingProxyRouter`, `LinuxRotatingProxyRouter`, and `MacRotatingProxyRouter` with user-configurable intervals (10s, 15s, 30s, 45s, 60s, 120s, 300s), non-blocking live countdown timers, and manual `ForceRotate()` override.
- [x] Implement per-proxy selective pool management (`IsSelected` property) with interactive checkboxes in WPF DataGrid and Linux/macOS Web SPAs, strictly enforcing user selection in `RotatingProxyRouter.GetCandidatePool()`.
- [x] Add 1-click bulk selection commands: `Select All`, `Deselect All`, `Select Fast (≤300ms)`, and `⚡ Rotate Now`.
- [x] Implement Live Intranet & Internet Geo-Location Identity resolution in `GeoIpService`, `LinuxGeoIpService`, and `MacGeoIpService` with dual-provider fast fallback (`http://ip-api.com/json/`, `https://ipwho.is/`, `https://api.ipify.org?format=text`), local intranet aggregation, and algorithmic ISO-3166 Unicode flag emoji generation.
- [x] Add Cyberpunk Live Network Identity & Geo-Location card to Overview tab (Tab 0) and per-adapter location display in Combined Adapters tab (Tab 1).
- [x] Implement cross-platform REST APIs in `EmbeddedDashboardServer.cs` (`/api/geoip`, `/api/rotating-proxy/select-all`, `/api/rotating-proxy/deselect-all`, `/api/rotating-proxy/select-fast`, `/api/rotating-proxy/toggle-select`, `/api/rotating-proxy/rotate-now`) and update `CyberpunkSpa.cs`.
- [x] Overhaul `ReadMe.md` for initial application purpose and application summary reflecting the full architectural lineage, MOATs, and real-world challenges solved.
- [x] Add automated test step `[TEST 9/9]` to `--verify-rotator` verifying selective proxy filtering, timely rotation intervals, force rotation, flag emoji generation, and live GeoIP resolution (100% pass rate).
- [x] Rebuild and publish standalone release packages in `publish/` for Windows, Linux, and macOS (v2.2.0 Build 27).
- [x] Synchronize documentation (ReadMe.md, ReleaseNotes.md, KnownIssues.md, ToDos.md, task_log.json).
- [x] Commit changes to git and create release tag v2.2.0.

## Milestone 29: Idempotent Proxy Harvesting & Complete State Persistence [COMPLETED]
- [x] Increment version to 2.2.1 and versionCode: 28 across all project definitions (CombiSpeed.csproj, CombiSpeed.Linux.csproj, CombiSpeed.macOS.csproj, version.json, Install-CombiSpeed.bat).
- [x] Implement strict Idempotence Mode in `ProxyValidatorEngine.cs`, `LinuxProxyValidator.cs`, and `MacProxyValidator.cs` via `IdempotentAddOrUpdate` and `IdempotentAddCandidates`, eliminating duplicate proxy entries ($f(f(x)) = f(x)$).
- [x] Ensure proxy harvesting strictly preserves user modifications (`IsSelected` checkbox state) and verified benchmark latencies without clobbering or resetting when re-harvesting.
- [x] Implement complete proxy state persistence in `proxy_state.json` via `PersistedProxyStateModel`, automatically saving all harvested candidates immediately upon harvest.
- [x] Persist and restore all active UI filters across restarts: Max Latency, Source Feed Origin, Protocol, Country Code, and Text Search query.
- [x] Persist and restore active multi-criteria sorting order across restarts: Latency (Asc/Desc), Health/Status first, Source (A-Z), Country Code (A-Z), Lowest Failures.
- [x] Wire debounced state auto-saving to filter and sorting setters in `MainViewModel.cs` and web REST APIs in `EmbeddedDashboardServer.cs` and `CyberpunkSpa.cs`.
- [x] Add automated test step `[TEST 10/10]` to `--verify-rotator` testing idempotent deduplication, modification preservation, disk writing, and restart state restoration (100% pass rate).
- [x] Rebuild and publish standalone release packages in `publish/` for Windows, Linux, and macOS (v2.2.1 Build 28).
- [x] Synchronize documentation (ReadMe.md, ReleaseNotes.md, KnownIssues.md, ToDos.md, task_log.json).
- [x] Commit changes to git and create release tag v2.2.1.

## Milestone 30: Live Connection Auto-Rotation Retry, Force Connect & Explanatory Tooltips [COMPLETED]
- [x] Increment version to 2.2.2 and versionCode: 29 across all project definitions (CombiSpeed.csproj, CombiSpeed.Linux.csproj, CombiSpeed.macOS.csproj, version.json, Install-CombiSpeed.bat, Info.plist).
- [x] Implement active socket-level connectivity probing in `RotatingProxyRouter.cs`, `LinuxRotatingProxyRouter.cs`, and `MacRotatingProxyRouter.cs` (`ProbeLiveConnectionAsync`) with 1500ms timeout and deterministic socket handle disposal.
- [x] Implement Live Auto-Rotation Retry loop in `ProxyEngine.cs`, `LinuxProxyEngine.cs`, and `MacProxyEngine.cs` for HTTP CONNECT and SOCKS5 tunnels: automatically retry and advance to the next proxy candidate when an upstream connection fails, evicting dead proxies until a live connection is established.
- [x] Implement `ForceConnectToLiveProxyAsync` in `RotatingProxyRouter.cs`, `LinuxRotatingProxyRouter.cs`, and `MacRotatingProxyRouter.cs` allowing immediate forced connection to either a specific user-selected proxy node or the next available live proxy.
- [x] Add `🎯 Force Connect` button to the Rotating Proxy toolbar in `MainWindow.xaml` and `CyberpunkSpa.cs` (Linux/macOS Web SPAs).
- [x] Add per-row `Connect` button to each proxy node row in the WPF DataGrid and Linux/macOS Web SPAs to force connection directly to that specific proxy.
- [x] Implement `/api/rotating-proxy/force-connect` REST endpoint in `EmbeddedDashboardServer.cs` for Linux and macOS.
- [x] Add comprehensive, accessible, explanatory `ToolTip` attributes across all key buttons, labels, sliders, cards, checkboxes, and toggles in `MainWindow.xaml` and `CyberpunkSpa.cs`.
- [x] Add automated test step `[TEST 11/11]` to `--verify-rotator` verifying live connection auto-rotation retry, dead eviction, and force-connect probing (100% pass rate).
- [x] Rebuild and publish standalone release packages in `publish/` for Windows, Linux, and macOS (v2.2.2 Build 29).
- [x] Synchronize documentation (ReadMe.md, ReleaseNotes.md, KnownIssues.md, ToDos.md, task_log.json).
- [x] Commit changes to git and create release tag v2.2.2.

## Milestone 31: Live Identity Refresh, Protocol-Aware Connections, Light/Dark Themes, Audit Stream & Instant Persistence [COMPLETED]
- [x] Increment version to 2.2.3 and versionCode: 30 across all project definitions (CombiSpeed.csproj, CombiSpeed.Linux.csproj, CombiSpeed.macOS.csproj, version.json, Install-CombiSpeed.bat, Info.plist).
- [x] Implement real-time identity refresh via connected proxy upon rotation in `GeoIpService`, `LinuxGeoIpService`, and `MacGeoIpService` by tunnelling GeoIP diagnostic requests through `SocketsHttpHandler.Proxy`.
- [x] Implement native RFC SOCKS4 & SOCKS4a protocol handshake in `ProxyEngine.cs`, `LinuxProxyEngine.cs`, and `MacProxyEngine.cs`, ensuring protocol-aware upstream connections across HTTP, HTTPS, SOCKS4, and SOCKS5.
- [x] Implement dynamic Success filters (`ALL`, `≥ 1`, `≥ 3`, `≥ 5`, `≥ 10`) and Failure filters (`ALL`, `0 (Perfect)`, `≤ 1`, `≤ 3`, `≤ 5`) in Tab 4 filter bar across Windows WPF and Linux/macOS Web SPAs.
- [x] Resolve PAC checkbox (`Enable PAC for Dynamic Routing (AutoConfig URL)`) non-persistence in `SettingsWindow.xaml.cs` and implement zero-latency disk auto-persistence on all settings changes.
- [x] Implement multi-tiered persistent storage for proxy repository source URLs (`proxy_sources.json`) and harvested proxy server URLs (`proxy_state.json`) with automatic pre-warming on startup.
- [x] Fix white-on-white tooltip contrast in `App.xaml` with custom `ControlTemplate`, dark background, cyan border, and crisp text exceeding WCAG 2.1 AAA standards.
- [x] Implement user-selectable Light and Cyberpunk Dark themes with eye-friendly, soothing palettes and high-contrast ratios across Windows WPF and Linux/macOS Web SPAs.
- [x] Enrich Connection Audit data stream (`AuditLogModel`) with proxy server URL, connection result, latency, and resolved IP, and add an audit logging toggle to disable logging when desired.
- [x] Implement live remaining rotation countdown timer in `RotatingProxyRouter` (`SecondsUntilNextRotation`) and display real-time ticking in the UI.
- [x] Rebuild and publish standalone release packages in `publish/` for Windows, Linux, and macOS (v2.2.3 Build 30).
- [x] Synchronize documentation (ReadMe.md, ReleaseNotes.md, KnownIssues.md, ToDos.md, task_log.json).
- [x] Commit changes to git and create release tag v2.2.3.

## Milestone 32: Extended 2-Hour Proxy Rotation Intervals & Live Connection-Gated Countdown [COMPLETED]
- [x] Increment version to 2.2.4 and versionCode: 31 across all project definitions (CombiSpeed.csproj, CombiSpeed.Linux.csproj, CombiSpeed.macOS.csproj, version.json, Install-CombiSpeed.bat, Info.plist).
- [x] Expand proxy rotation interval configuration up to 2 hours (7200 seconds) in `RotatingProxyConfigModel`, `PersistedProxyStateModel`, and validation clamping across Windows, Linux, and macOS.
- [x] Provide comprehensive human-friendly interval options in UI (`10s`, `15s`, `30s`, `45s`, `1 min`, `1.5 min`, `2 min`, `3 min`, `5 min`, `10 min`, `15 min`, `30 min`, `45 min`, `1 hour`, `1.5 hours`, `2 hours`) with dynamic custom adaptation.
- [x] Implement live connection gating for rotation countdown timer in `RotatingProxyRouter`, `LinuxRotatingProxyRouter`, and `MacRotatingProxyRouter`: countdown remains paused at `-1` in waiting state (`⏳ Waiting for live proxy connection...`) until a proxy server is successfully connected and verified live.
- [x] Integrate `ConfirmLiveConnected` across active probes, force-connect flows, and `ProxyEngine` live data tunnels to initiate countdown upon confirmed connection.
- [x] Implement automatic countdown halting on proxy failure/eviction (`MarkUnavailable`), pausing countdown until the next live proxy connection is established.
- [x] Implement zero-second auto-rotation background check (`CheckAutoRotationAsync`) advancing to the next live proxy upon expiration and restarting countdown on connection.
- [x] Add automated test step to `--verify-rotator` (Windows) and `--verify-persistence` (Linux & macOS) verifying pre-connection pause state, 2-hour interval (7200s), active countdown ticking, and dynamic halting upon proxy eviction (100% pass rate).
- [x] Rebuild and publish standalone release packages in `publish/` for Windows, Linux, and macOS (v2.2.4 Build 31).
- [x] Synchronize documentation (ReadMe.md, ReleaseNotes.md, KnownIssues.md, ToDos.md, task_log.json).
- [x] Commit changes to git and create release tag v2.2.4.

## Milestone 33: Relocation of Installers & Lifecycle Scripts under `publish/` [COMPLETED]
- [x] Move all Windows installer and service/process lifecycle batch scripts (`Install-CombiSpeed.bat`, `Start-CombiSpeed.bat`, `Stop-CombiSpeed.bat`, `Install-Service.bat`, `Uninstall-CombiSpeed.bat`, `Uninstall-Service.bat`) from repository root into `publish/`.
- [x] Update path resolution in `Install-CombiSpeed.bat` to detect local `windows\bin` / `bin` / release directories and root project assets seamlessly.
- [x] Update multi-path search order in `Start-CombiSpeed.bat`, `Stop-CombiSpeed.bat`, and `Install-Service.bat` for robust execution directly under `publish/`.
- [x] Synchronize updated batch scripts to `publish/windows/bin/` and re-package clean release distribution archives.
- [x] Update `ReadMe.md` execution paths to reference `publish\*.bat`.
- [x] Verify clean workspace root and confirm 100% test pass rate across build outputs.

## Milestone 34: 10-Second Proxy Internet Accessibility Verification & Active Rotation [COMPLETED]
- [x] Implement `TestInternetAccessibilityAsync` in `RotatingProxyRouter`, `LinuxRotatingProxyRouter`, and `MacRotatingProxyRouter` with a strict 10-second threshold testing outward internet reachability through the connected proxy server URL.
- [x] Implement `ConnectAndTestInternetAsync` executing a 2-step pipeline: 1) socket connection to proxy server URL; 2) 10-second internet accessibility test with live latency calculation.
- [x] Upgrade `ForceConnectToLiveProxyAsync` across Windows, Linux, and macOS to only rotate to subsequent candidates if internet accessibility test fails, and confirm live connection once internet access is verified.
- [x] Ensure proxy rotation countdown strictly waits for the full stipulated/configured interval time (up to 2 hours) once connected and tested successfully for internet.
- [x] Update status displays and tooltips across Windows WPF and Linux/macOS Web SPAs to reflect 10-second internet verification threshold.
- [x] Add automated test step to `--verify-rotator` (Windows) and `--verify-persistence` (Linux & macOS) verifying 10s internet check, dead candidate rejection, and interval initialization (100% pass rate).
- [x] Increment version to 2.2.6 (Build 33) across all project definitions, documentation, and release archives.
- [x] Build, test, and package standalone v2.2.6 distribution archives in `publish/`.

## Milestone 35: Timely Proxy Rotation, Pause Rotation, Proxy Disconnect, Proxy-Only Mode & Light Theme Contrast [COMPLETED]
- [x] Implement instant persistence for "Enable Connection Audit Logging" in `ProxyEngine`, `SettingsWindow`, and Linux/macOS storage; unchecking instantly saves setting to disk and immediately halts all audit event generation.
- [x] Clear active audit memory queue on disabling audit logging and display visual "Auditing Stopped" indicator badge in connection audit panel.
- [x] Redesign Light Mode Theme across WPF XAML (`App.xaml`, `MainWindow.xaml`, `SettingsWindow.xaml`, `AccessibilityDialog.xaml`) and Linux/macOS `CyberpunkSpa.cs` to eliminate dark text/background mismatches and deliver high-contrast, eye-friendly, soothing palettes meeting WCAG 2.1 AA standards.
- [x] Fix proxy rotation engine in `RotatingProxyRouter.cs`, `LinuxRotatingProxyRouter.cs`, and `MacRotatingProxyRouter.cs` to eliminate mid-stream race conditions in `SelectUpstreamProxy`, ensuring automatic rotation occurs strictly at user-configured intervals.
- [x] Add ability to pause/disable proxy rotation while staying connected to the current proxy server via "⏸ Pause Rotation" / "▶ Resume Rotation" toggle across Windows WPF and Linux/macOS Web SPAs.
- [x] Add explicit "Disconnect" proxy button (`DisconnectProxyCommand` / `/api/rotating-proxy/disconnect`), gracefully terminating the proxy session and falling back to direct Multi-WAN adapter bonding.
- [x] Implement "Combine Adapters with Proxy" toggle (`CombineAdaptersWithProxy`), allowing proxy-only routing without adapter speed combination or multi-adapter bonding without proxy connections.
- [x] Increment semantic version to 2.2.7 and versionCode to 34 across all platforms (`version.json`, `.csproj` files, `Info.plist`, `Install-CombiSpeed.bat`).
- [x] Rebuild Release binaries and package standalone release archives (`CombiSpeed-v2.2.7-win-x64.zip`, `CombiSpeed-v2.2.7-linux-x64.zip`, `CombiSpeed-v2.2.7-macos-x64.zip`) under `publish/`.
- [x] Verify 100% test pass rate across Windows (`--verify-persistence`, `--verify-rotator`), Linux (`--verify-persistence`), and macOS (`--verify-persistence`).
- [x] Synchronize documentation (`ReadMe.md`, `ReleaseNotes.md`, `ToDos.md`, `KnownIssues.md`, `.task_memory/task_log.json`).

## Milestone 36: Light Theme Contrast & Universal Light Background Button Styling [COMPLETED]
- [x] Enforce universal light theme contrast rule: if button font colour is dark, button background must strictly be light.
- [x] Implement dynamic resource button brushes in `App.xaml` and `MainViewModel.cs` (`ButtonBg`, `ButtonFg`, `ButtonBorder`, `ButtonHoverBg`, `ButtonHoverBorder`, `ButtonHoverFg`, `ButtonPressedBg`, `PrimaryButtonBg`, `PrimaryButtonFg`, `PrimaryButtonBorder`, `PrimaryButtonHoverBg`, `PrimaryButtonPressedBg`, `PowerButtonBg`, `PowerButtonBorder`, `PowerButtonIconFg`, `PowerButtonActiveBg`, `PowerButtonActiveBorder`, `PowerButtonActiveFg`).
- [x] Add child `TextBlock` foreground inheritance inside `CyberButton` and `PrimaryCyanButton` in `App.xaml` for compound buttons with icons and multi-line content.
- [x] Add global implicit `<Style TargetType="{x:Type Button}" BasedOn="{StaticResource CyberButton}"/>` ensuring all dialog buttons inherit dynamic theme resources.
- [x] Update Master Power Button in `MainWindow.xaml` to use dynamic theme resources, displaying light `#FFFFFF` in standby and `#E0F2FE` (light sky blue) with `#0284C7` (dark cyan font) when active in Light Theme mode.
- [x] Update Linux and macOS `CyberpunkSpa.cs` CSS rules for `body.light-theme button`, `.btn-cyber`, `.btn-cyber-primary`, `.tab-btn`, and `.power-toggle-btn`.
- [x] Add automated test step in `--verify-persistence` across Windows, Linux, and macOS calculating luminance to verify dark fonts strictly sit on light backgrounds.
- [x] Increment semantic version to 2.2.8 and versionCode to 35 across all platform project definitions and scripts.
- [x] Rebuild Release binaries and package standalone distribution archives (`CombiSpeed-v2.2.8-win-x64.zip`, `CombiSpeed-v2.2.8-linux-x64.zip`, `CombiSpeed-v2.2.8-macos-x64.zip`) under `publish/`.
- [x] Update documentation (`ReadMe.md`, `ReleaseNotes.md`, `ToDos.md`, `KnownIssues.md`, `.task_memory/task_log.json`).

## Milestone 37: Light Theme Contrast & Universal Light Background ToolTip Styling [COMPLETED]
- [x] Enforce universal light theme contrast rule for all tooltips: if tooltip font colour is dark, tooltip background must strictly be light (`#FFFFFF`), exceeding WCAG 2.1 AAA contrast standards.
- [x] Update dynamic resource tooltip brushes in `MainViewModel.cs` (`ApplyTheme` and `ApplyHighContrastTheme`): in Light Theme, set `ToolTipBg` to `#FFFFFF`, `ToolTipFg` to `#0F172A`, and `ToolTipBorder` to `#CBD5E1`.
- [x] Add nested child `TextBlock` foreground inheritance inside universal `ToolTip` style in `App.xaml` to ensure child elements inherit `{DynamicResource ToolTipFg}`.
- [x] Update Linux and macOS `CyberpunkSpa.cs` with `.tooltip`, `[data-tooltip]::before`, `[data-tooltip]::after`, and `.cyber-tooltip` rules under `body.light-theme` with `background: #FFFFFF !important`, `color: #0F172A !important`, and `border: 1px solid #CBD5E1 !important`.
- [x] Add automated test step in `--verify-persistence` across Windows, Linux, and macOS calculating luminance to verify dark fonts strictly sit on light backgrounds for all tooltips.
- [x] Increment semantic version to 2.2.9 and versionCode to 36 across all platform project definitions (`version.json`, `.csproj`, `Info.plist`, `Install-CombiSpeed.bat`).
- [x] Rebuild Release binaries and package standalone distribution archives (`CombiSpeed-v2.2.9-win-x64.zip`, `CombiSpeed-v2.2.9-linux-x64.zip`, `CombiSpeed-v2.2.9-macos-x64.zip`) under `publish/`.
- [x] Verify 100% test pass rate across Windows (`--verify-persistence`, `--verify-rotator`), Linux (`--verify-persistence`), and macOS (`--verify-persistence`).
- [x] Synchronize documentation (`ReadMe.md`, `ReleaseNotes.md`, `ToDos.md`, `KnownIssues.md`, `.task_memory/task_log.json`).

## Milestone 38: Security Hardening, Vulnerability Remediation & Exploit Mitigation [COMPLETED]
- [x] Audit codebase for security vulnerabilities, exploits, and OWASP Top 10 risks across Windows, Linux, and macOS.
- [x] Fix VULN-001 (Open Proxy / LAN Exposure): bind forward proxy and virtual bridge `TcpListener` instances to `IPAddress.Loopback` (`127.0.0.1`).
- [x] Fix VULN-002 (Remote Cross-Origin API Hijacking & DNS Rebinding): remove wildcard CORS `*` in `EmbeddedDashboardServer.cs`, add strict local Origin validation, add Host header validation, and enforce 1 MB request body caps.
- [x] Fix VULN-003 (Out-of-Bounds Memory Read in SOCKS5 UDP Relay): add packet length vs domain length verification (`length >= 5 + domainLen + 2`) in `Socks5UdpRelay.cs` and bind client UDP sockets to `IPAddress.Loopback`.
- [x] Fix VULN-004 (SOCKS5 TCP Client Read Truncation & EOF Crash): guard against `clientStream.ReadByte() == -1` and implement byte reading loop in SOCKS5 handlers.
- [x] Fix VULN-005 (SSRF & Memory Bomb in Proxy Harvester): restrict scraping to `http`/`https` schemes, block loopback, link-local, and private subnets, and cap maximum response sizes to 10 MB.
- [x] Fix VULN-006 (CRLF Injection & Request Smuggling): sanitize host strings across all upstream CONNECT tunneling paths.
- [x] Fix VULN-007 (Command & Argument Injection): sanitize VPN connection names and system proxy arguments, and eliminate `cmd /c start` in browser spawners.
- [x] Fix VULN-008 (Unchecked Integer Parsing): replace `int.Parse` with bounds-checked `int.TryParse` (port bounds `1..65535`) and clamp RFC 1929 username/password lengths to 255.
- [x] Fix VULN-009 (Sensitive Credential Exposure): automatically redact proxy credentials (`username:***@host:port`) in all audit log models.
- [x] Add automated SSRF and security defense verification tests to `--verify-persistence` across all 3 platforms (100% PASS).
- [x] Increment semantic version to 2.2.10 and versionCode to 37 across all platform definitions.
- [x] Rebuild Release binaries and package standalone release archives (`CombiSpeed-v2.2.10-win-x64.zip`, `CombiSpeed-v2.2.10-linux-x64.zip`, `CombiSpeed-v2.2.10-macos-x64.zip`) under `publish/`.
- [x] Synchronize documentation (`ReadMe.md`, `ReleaseNotes.md`, `ToDos.md`, `KnownIssues.md`, `.task_memory/task_log.json`).

## [Milestone 39] - Immediate Forced Rotation & Zero IP Leakage Protection (v2.2.11)
- [x] Implement Zero IP Leakage Guarantee in `ProxyEngine.cs`, `LinuxProxyEngine.cs`, and `MacProxyEngine.cs`: strictly block direct fallback when `RouteBondedTrafficThroughRotator` is enabled, returning HTTP 503 / SOCKS5 0x05 rather than exposing client IP.
- [x] Route plain HTTP requests (`GET`, `POST`, etc.) through upstream rotating proxy tunnel across Windows, Linux, and macOS.
- [x] Enforce atomic hot-swap during auto-rotation in `CheckAutoRotationAsync`, preserving existing proxy routing while probing next candidate for 10s internet accessibility.
- [x] Fix manual rotation in `MainViewModel.cs` (`ForceRotateProxyAsync`) and `CyberpunkSpa.cs` (`/api/rotating-proxy/rotate-now`) to explicitly advance to the next candidate (`forceNext: true`), verify internet access within 10s, lock connection, refresh GeoIP identity, and reset countdown.
- [x] Implement `EnsureLiveConnectedAsync` for fast-path active proxy verification and pre-flight connectivity across Windows, Linux, and macOS.
- [x] Add Test 12 in `App.xaml.cs` `--verify-rotator` self-test suite and update `--verify-persistence` across Linux and macOS (100% PASS).
- [x] Increment semantic version to 2.2.11 and versionCode to 38 across all platform definitions (`version.json`, `.csproj`, `Info.plist`, `Install-CombiSpeed.bat`).
- [x] Rebuild Release binaries and package standalone release archives (`CombiSpeed-v2.2.11-win-x64.zip`, `CombiSpeed-v2.2.11-linux-x64.zip`, `CombiSpeed-v2.2.11-macos-x64.zip`) under `publish/`.
- [x] Synchronize documentation (`ReadMe.md`, `ReleaseNotes.md`, `ToDos.md`, `KnownIssues.md`, `.task_memory/task_log.json`).

## [Milestone 40] - Comprehensive Zero IP Leakage Guard & Connection Enforcement (v2.2.12)
- [x] Eliminate SOCKS5 UDP Associate IP leak vector in `ProxyEngine.cs`: strictly reject `cmd == 0x03` with RFC 1928 `0x07 (Command not supported)` when `RouteBondedTrafficThroughRotator` is active, drain address bytes, and execute clean `Shutdown(SocketShutdown.Send)`.
- [x] Harden `GeoIpService.cs`, `LinuxGeoIpService.cs`, and `MacGeoIpService.cs`: never fall back to direct `_httpClient` physical adapter query when an upstream proxy is specified or active, immediately returning safe proxy metadata.
- [x] Gate in-flight GeoIP resolution in `MainViewModel.cs` and `/api/geoip` in `EmbeddedDashboardServer.cs` to shield original client IP with `"Awaiting Proxy Connection..."` before proxy is verified live.
- [x] Integrate `RotatingRouter` and `CurrentConfig` into `VirtualBridgeServer.cs` and `VirtualBridgeManager.cs`: route virtual bridge traffic through upstream proxy tunnel when rotator is enabled and reject with HTTP 503 / SOCKS5 0x05 on unavailable proxies.
- [x] Gate candidate selection in `RotatingProxyRouter.cs`, `LinuxRotatingProxyRouter.cs`, and `MacRotatingProxyRouter.cs` so unverified candidates are not assigned before completing 10s internet checks.
- [x] Add Test 13 in `App.xaml.cs` `--verify-rotator` self-test suite and update `--verify-persistence` across Windows, Linux, and macOS (100% PASS).
- [x] Increment semantic version to 2.2.12 and versionCode to 39 across all platform definitions (`version.json`, `.csproj`, `Info.plist`, `Install-CombiSpeed.bat`).
- [x] Rebuild Release binaries and package standalone release archives (`CombiSpeed-v2.2.12-win-x64.zip`, `CombiSpeed-v2.2.12-linux-x64.zip`, `CombiSpeed-v2.2.12-macos-x64.zip`) under `publish/`.
- [x] Synchronize documentation (`ReadMe.md`, `ReleaseNotes.md`, `ToDos.md`, `KnownIssues.md`, `.task_memory/task_log.json`).

## [Milestone 41] - Strictly Enforced Dropdown Interval Auto-Rotation (v2.2.13)
- [x] Make `ConfirmLiveConnected` idempotent across `RotatingProxyRouter.cs`, `LinuxRotatingProxyRouter.cs`, and `MacRotatingProxyRouter.cs`: only reset `_lastTimedRotation = DateTime.UtcNow` when `isNewConnection == true`, preventing in-flight traffic from continuously resetting the countdown timer.
- [x] Set default rotation strategy to `RotationStrategy.TimeBasedInterval` and default UI strategy to `"Time-Based Interval (Scheduled)"` in `HarvestedProxyModel.cs` across Windows, Linux, and macOS.
- [x] Add `"Time-Based Interval (Scheduled)"` as default in `MainViewModel.RotationStrategies` and synchronize `SelectedRotationStrategy` and `RotationIntervalSeconds` with `ResetIntervalTimer()`.
- [x] Add `ResetIntervalTimer()` across all platform routers to re-anchor the interval timer under `_timeRotationLock` upon interval selection.
- [x] Update `EmbeddedDashboardServer.cs` in Linux and macOS to set `TimeBasedInterval` and call `ResetIntervalTimer()` on interval selection.
- [x] Harden `ProxyEngine.cs`, `VirtualBridgeServer.cs`, `LinuxProxyEngine.cs`, and `MacProxyEngine.cs` under `TimeBasedInterval` to stick strictly to `activeProxy` without cycling round-robin or evicting candidate upon per-request timeout.
- [x] Expand Test 12 in `App.xaml.cs` `--verify-rotator` self-test suite and update `--verify-persistence` across Windows, Linux, and macOS (100% PASS).
- [x] Increment semantic version to 2.2.13 and versionCode to 40 across all platform definitions (`version.json`, `.csproj`, `Install-CombiSpeed.bat`).
- [x] Rebuild Release binaries and package standalone release archives (`CombiSpeed-v2.2.13-win-x64.zip`, `CombiSpeed-v2.2.13-linux-x64.zip`, `CombiSpeed-v2.2.13-macos-x64.zip`) under `publish/`.
- [x] Synchronize documentation (`ReadMe.md`, `ReleaseNotes.md`, `ToDos.md`, `KnownIssues.md`, `.task_memory/task_log.json`).

## [Milestone 42] - Event-Driven Network Identity & Live Geo-Location Settlement (v2.2.14)
- [x] Eliminate `proxy == null` cache bypass and add strict settlement state (`_isSettled`, `_settledTargetKey`, `IsSettledOn`, `InvalidateSettlement`) across `GeoIpService.cs`, `LinuxGeoIpService.cs`, and `MacGeoIpService.cs`.
- [x] Pre-seed verified proxy identity metadata and perform at most one remote enrichment query before halting all further Network Identity detection until a genuine triggering event occurs.
- [x] Add `.ConfigureAwait(false)` across all awaits in `GeoIpService.cs` to prevent WPF UI Dispatcher deadlocks.
- [x] Gate `MainViewModel.cs` (`OnTimedRotation`, `ForceConnectSelectedOrNextAsync`, `DisconnectCurrentProxy`, `RefreshGeoIpCommand`, `ResolveGeoIpAsync`) with `IsSettledOn` and `InvalidateSettlement`.
- [x] Gate `EmbeddedDashboardServer.cs` and `CyberpunkSpa.cs` (Linux & macOS) with event-driven `lastSettledProxyEndpoint` checks and `/api/geoip?force=true` support.
- [x] Expand `--verify-rotator` (Windows) and `--verify-persistence` (Linux & macOS) tests with settlement and `InvalidateSettlement` assertions (100% PASS).
- [x] Increment semantic version to `2.2.14` and `versionCode` to `41` across all platform definitions (`version.json`, `.csproj`, `Info.plist`, `Install-CombiSpeed.bat`).
- [x] Rebuild Release binaries, create tag `v2.2.14`, publish GitHub Release (without binaries), and update GitHub repository summary.
- [x] Synchronize documentation (`ReadMe.md`, `ReleaseNotes.md`, `ToDos.md`, `KnownIssues.md`, `.task_memory/task_log.json`).

## [Milestone 43] - Binary Footprint & Package Size Optimization (v2.2.15)
- [x] Strip Release `.pdb` debug symbols and disable unused debugger/event-source/metadata-updater/resource-string overhead in `CombiSpeed.csproj`, `CombiSpeed.Linux.csproj`, and `CombiSpeed.macOS.csproj`.
- [x] Enable `<PublishSingleFile>true</PublishSingleFile>` for RID-scoped Release publishes across Windows, Linux, and macOS, consolidating each OS payload to a single executable plus essential scripts.
- [x] Eliminate stale historical zips and duplicate executables from `publish/` staging directories and package with `SmallestSize` compression.
- [x] Increment version to `2.2.15` (`versionCode` `42`) across all platform definitions (`version.json`, `.csproj`, `Info.plist`, `Install-CombiSpeed.bat`).
- [x] Verify clean builds and 100% pass across all multi-OS test suites, create tag `v2.2.15`, publish GitHub Release (without binaries), and push to `main`.
- [x] Synchronize documentation (`ReadMe.md`, `ReleaseNotes.md`, `ToDos.md`, `KnownIssues.md`, `.task_memory/task_log.json`).
