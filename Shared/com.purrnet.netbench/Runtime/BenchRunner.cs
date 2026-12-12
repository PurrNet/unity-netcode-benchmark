using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace PurrNet.NetBench
{
    /// <summary>
    /// Headless benchmark orchestrator. Activates only when the player is started with -role; the
    /// scene's GUIGame (an <see cref="IBenchAdapter"/>) is then driven through the same scenario on
    /// every netcode:
    ///
    ///   server: listen -> wait for -count clients -> Idle window -> for each test: spawn objects,
    ///           warm up, measure, slack, despawn, cool down -> write -results JSON -> quit
    ///   client: connect (retrying) -> Idle window -> for each test seen via BenchRegistry:
    ///           warm up, measure (slightly shorter than the server window) -> wait for despawn
    ///           -> write -results JSON -> quit
    ///
    /// Tests (ids for -tests): 1 MoveY, 2 MoveAllAxis, 3 MoveWander, 4 SendRPC, 5 Static,
    /// 6 SpawnChurn, 7 ClientInput, 8 SyncVars, 9 Visibility, 10 VisibilityChurn. Tests 5-10 reuse the MoveY / MoveWander /
    /// SendRPC prefabs with movement disabled, a different BenchRegistry.Mode or per-client visibility,
    /// so no extra assets are needed.
    ///
    /// Arguments:
    ///   -role server|client   -count N (server: expected clients)   -serverHost H  -port P
    ///   -session S -region R -photonAppId ID (relay netcodes)       -tests 1,3,4,5,6,7,8,9,10 (ids or names; 2 = MoveAllAxis is opt-in)
    ///   -benchSeconds S (10)  -warmupSeconds S (3)  -idleSeconds S (5, also the Static window)  -benchObjects N (100)
    ///   -tickRate HZ (0 = the project's configured rate; applied to the netcode before it starts)
    ///   -visibleOneIn N (4; Visibility shows each object to a pseudo-random 1/N of the clients)
    ///   -visibilityChurnSeconds S (10; VisibilityChurn draws every object a new audience once per S)
    ///   -connectTimeout S (120)  -maxRunSeconds S (900)  -fps N (60)  -netIface NAME (auto)
    ///   -results PATH  -loadgen (client is load only, not a measured sample)
    /// </summary>
    public sealed class BenchRunner : MonoBehaviour
    {
        public static readonly string[] TestNames =
        {
            "Idle", "MoveY", "MoveAllAxis", "MoveWander", "SendRPC", "Static", "SpawnChurn", "ClientInput", "SyncVars", "Visibility", "VisibilityChurn"
        };

        private const int TestStatic = 5;
        private const int TestSpawnChurn = 6;
        private const int TestClientInput = 7;
        private const int TestSyncVars = 8;
        private const int TestVisibility = 9;
        private const int TestVisibilityChurn = 10;

        private const float SlackSeconds = 1.5f;
        private const float CooldownSeconds = 2f;
        private const float ClientRetrySeconds = 15f;
        private const float RttSampleInterval = 0.1f;

        private static bool s_started;
        private static int s_visibleOneIn = 4;
        private static float s_visibilityChurnSeconds = 10f;

        private IBenchAdapter _adapter;
        private RunResult _run;

        private bool _isServer;
        private bool _loadgen;
        private int _expectedClients;
        private int _objects;
        private int[] _tests;
        private float _benchSeconds;
        private float _warmupSeconds;
        private float _idleSeconds;
        private float _connectTimeout;
        private float _maxRunSeconds;
        private int _fps;
        private string _iface;
        private string _resultsPath;
        private BenchConnectOptions _opts;

        private float _startTime;
        private bool _finished;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (s_started || !CommandLine.TryGet("-role", out _))
                return;

            s_started = true;
            var go = new GameObject("NetBenchRunner");
            DontDestroyOnLoad(go);
            go.AddComponent<BenchRunner>();
        }

        private void Awake()
        {
            Application.runInBackground = true;
        }

        private void Start()
        {
            StartCoroutine(Run());
        }

        private void Update()
        {
            if (_finished || _run == null)
                return;

            if (Time.realtimeSinceStartup - _startTime > _maxRunSeconds)
            {
                Debug.LogError($"[NetBench] Exceeded -maxRunSeconds ({_maxRunSeconds}s); writing partial results.");
                _run.error = "timeout";
                Finish(2);
            }
        }

        private void LoadArgs()
        {
            var role = CommandLine.Get("-role", "server");
            _isServer = role.Equals("server", StringComparison.OrdinalIgnoreCase);
            _loadgen = CommandLine.Has("-loadgen");
            BenchRegistry.SkipRpcText = Application.isBatchMode && CommandLine.Has("-skipRpcText");
            _expectedClients = CommandLine.GetInt("-count", 1);
            _objects = CommandLine.GetInt("-benchObjects", 100);
            _benchSeconds = CommandLine.GetFloat("-benchSeconds", 10f);
            _warmupSeconds = CommandLine.GetFloat("-warmupSeconds", 3f);
            _idleSeconds = CommandLine.GetFloat("-idleSeconds", 5f);
            _connectTimeout = CommandLine.GetFloat("-connectTimeout", 120f);
            _maxRunSeconds = CommandLine.GetFloat("-maxRunSeconds", 900f);
            _fps = CommandLine.GetInt("-fps", 60);
            _resultsPath = CommandLine.Get("-results");
            _iface = ResolveIface(CommandLine.Get("-netIface"));
            s_visibleOneIn = Mathf.Max(2, CommandLine.GetInt("-visibleOneIn", 4));
            s_visibilityChurnSeconds = Mathf.Max(0.1f, CommandLine.GetFloat("-visibilityChurnSeconds", 10f));

            var tests = new List<int>();
            // MoveAllAxis (2) measures the same as MoveY on every netcode so far; run it with -tests when wanted.
            foreach (var part in CommandLine.Get("-tests", "1,3,4,5,6,7,8,9,10").Split(','))
            {
                if (!int.TryParse(part.Trim(), out var t))
                    t = Array.FindIndex(TestNames, n => n.Equals(part.Trim(), StringComparison.OrdinalIgnoreCase));
                if (t > 0 && t < TestNames.Length && !tests.Contains(t))
                    tests.Add(t);
            }
            // Clients tell tests that share a prefab apart by their order, so the order is fixed.
            tests.Sort();
            _tests = tests.ToArray();

            _opts = new BenchConnectOptions
            {
                host = CommandLine.Get("-serverHost", "127.0.0.1"),
                port = (ushort)CommandLine.GetInt("-port", 25565),
                maxClients = _expectedClients + 4,
                session = CommandLine.Get("-session", "netbench"),
                region = CommandLine.Get("-region", "us"),
                photonAppId = CommandLine.Get("-photonAppId", ""),
                tickRate = CommandLine.GetInt("-tickRate", 0)
            };
            if (_opts.tickRate > 0)
                BenchRegistry.TickRate = _opts.tickRate;
        }

        private static string ResolveIface(string requested)
        {
            var available = LoadSampler.ListIfaces();
            if (!string.IsNullOrEmpty(requested))
            {
                if (!available.Contains(requested))
                    Debug.LogWarning($"[NetBench] -netIface {requested} not found in /proc/net/dev (have: {string.Join(",", available)}); traffic counters will be 0.");
                return requested;
            }

            if (available.Contains("tailscale0"))
                return "tailscale0";

            foreach (var name in available)
            {
                if (name != "lo")
                    return name;
            }

            return "";
        }

        private static IBenchAdapter FindAdapter()
        {
            var behaviours = FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < behaviours.Length; i++)
            {
                if (behaviours[i] is IBenchAdapter adapter)
                    return adapter;
            }

            return null;
        }

        private static void ApplyMode(int test)
        {
            BenchRegistry.WorkloadEnabled = true;
            BenchRegistry.MovementEnabled = test != TestStatic && test != TestSpawnChurn;
            BenchRegistry.Mode = test == TestClientInput ? BenchMode.ClientInput
                : test == TestSyncVars ? BenchMode.SyncVars
                : BenchMode.Broadcast;
            BenchRegistry.VisibleOneIn = IsVisibilityTest(test) ? s_visibleOneIn : 0;
        }

        private static void ResetMode()
        {
            SyncObservation.End();
            BenchRegistry.WorkloadEnabled = true;
            BenchRegistry.MovementEnabled = true;
            BenchRegistry.Mode = BenchMode.Broadcast;
            BenchRegistry.VisibleOneIn = 0;
            BenchRegistry.ResetVisibility();
        }

        private static bool IsVisibilityTest(int test) => test == TestVisibility || test == TestVisibilityChurn;

        private IEnumerator Run()
        {
            _startTime = Time.realtimeSinceStartup;
            LoadArgs();

            // Let the scene's GUIGame run Start()/Initialize() (it instantiates the NetworkManager).
            yield return null;
            yield return null;

            _adapter = FindAdapter();
            if (_adapter == null)
            {
                _run = new RunResult { error = "No IBenchAdapter (GUIGame) found in the scene" };
                Debug.LogError("[NetBench] " + _run.error);
                Finish(1);
                yield break;
            }

            if (!_adapter.SupportsVisibility && Array.Exists(_tests, IsVisibilityTest))
            {
                // Server and clients drop them alike, so no client waits for a test that never runs.
                Debug.Log($"[NetBench] {_adapter.NetcodeName} has no per-client visibility in this setup; skipping the Visibility tests.");
                _tests = Array.FindAll(_tests, t => !IsVisibilityTest(t));
            }

            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = _fps;

            _run = new RunResult
            {
                netcode = _adapter.NetcodeName,
                role = _isServer ? "server" : "client",
                measured = !_loadgen,
                loadgen = _loadgen,
                devBuild = Debug.isDebugBuild,
                unityVersion = Application.unityVersion,
                platform = Application.platform.ToString(),
                cpuModel = SystemInfo.processorType,
                cpuCount = SystemInfo.processorCount,
                targetFps = _fps,
                expectedClients = _expectedClients,
                requestedTickRate = _opts.tickRate,
                benchObjects = _objects,
                skipRpcText = BenchRegistry.SkipRpcText,
                benchSeconds = _benchSeconds,
                warmupSeconds = _warmupSeconds
            };

            Debug.Log($"[NetBench] netcode={_run.netcode} role={_run.role} loadgen={_loadgen} clients={_expectedClients} objects={_objects} " +
                      $"skipRpcText={_run.skipRpcText} window={_benchSeconds}s warmup={_warmupSeconds}s tests={string.Join(",", _tests)} iface={_iface} fps={_fps} tickRate={_opts.tickRate} " +
                      $"host={_opts.host}:{_opts.port} session={_opts.session} region={_opts.region} cpu={_run.cpuModel} x{_run.cpuCount}");

            if (!Try(() => _adapter.Configure(_opts), "Configure"))
                yield break;

            if (_isServer)
                yield return ServerFlow();
            else
                yield return ClientFlow();
        }

        private IEnumerator ServerFlow()
        {
            if (!Try(() => _adapter.StartBenchServer(), "StartBenchServer"))
                yield break;

            float deadline = Time.realtimeSinceStartup + _connectTimeout;
            float nextLog = 0;
            int connected = 0;
            while (Time.realtimeSinceStartup < deadline)
            {
                connected = _adapter.ConnectedClientCount;
                if (connected >= _expectedClients)
                    break;

                if (Time.realtimeSinceStartup >= nextLog)
                {
                    Debug.Log($"[NetBench] Waiting for clients: {connected}/{_expectedClients} (listening={_adapter.IsServerListening})");
                    nextLog = Time.realtimeSinceStartup + 5f;
                }

                yield return new WaitForSecondsRealtime(0.5f);
            }

            connected = _adapter.ConnectedClientCount;
            _run.connectedAtStart = connected;
            if (connected == 0)
            {
                _run.error = "No clients connected before -connectTimeout";
                Debug.LogError("[NetBench] " + _run.error);
                Finish(1);
                yield break;
            }

            if (connected < _expectedClients)
                Debug.LogWarning($"[NetBench] Proceeding with {connected}/{_expectedClients} clients (connect timeout reached).");
            else
                Debug.Log($"[NetBench] All {connected} clients connected.");

            ReadTickRate();

            CollectGarbage();
            yield return Window(0, _idleSeconds);

            for (int i = 0; i < _tests.Length; i++)
            {
                int test = _tests[i];
                int slot = BenchRegistry.SlotOf(test);
                int count = test == TestClientInput ? 1 : _objects;
                int spawned = 0;

                ApplyMode(test);
                if (!Try(() => spawned = _adapter.SpawnTest(slot, count), $"SpawnTest({test})"))
                    yield break;

                Debug.Log($"[NetBench] Test {test} {TestNames[test]}: spawned {spawned} objects (mode={BenchRegistry.Mode}, movement={BenchRegistry.MovementEnabled}, visibleOneIn={BenchRegistry.VisibleOneIn}), warming up {_warmupSeconds}s");
                yield return new WaitForSecondsRealtime(_warmupSeconds);
                yield return Window(test, WindowSeconds(test));

                // Freeze the generated state and allow in-flight updates to settle outside measurement.
                // Clients keep receiving until despawn, including after their final measurement window.
                BenchRegistry.WorkloadEnabled = false;
                BenchRegistry.MovementEnabled = false;
                yield return new WaitForSecondsRealtime(SlackSeconds);
                if (!Try(() => _adapter.DespawnAll(), "DespawnAll"))
                    yield break;
                // Some adapters destroy asynchronously. Preserve Mode until their callbacks capture state.
                while (BenchRegistry.Count(slot) > 0)
                    yield return null;
                CaptureDelivery(test);
                ResetMode();
                CollectGarbage();
                yield return new WaitForSecondsRealtime(CooldownSeconds);
            }

            // Give clients a moment to observe the final despawn and flush their own results.
            yield return new WaitForSecondsRealtime(2f);
            Finish(0);
        }

        private IEnumerator ClientFlow()
        {
            if (!Try(() => _adapter.StartBenchClient(), "StartBenchClient"))
                yield break;

            float deadline = Time.realtimeSinceStartup + _connectTimeout;
            float nextRetry = Time.realtimeSinceStartup + ClientRetrySeconds;
            float nextLog = 0;
            while (!_adapter.IsClientConnected && Time.realtimeSinceStartup < deadline)
            {
                if (Time.realtimeSinceStartup >= nextRetry)
                {
                    Debug.Log("[NetBench] Not connected yet, restarting client connection attempt");
                    Try(() => _adapter.RestartBenchClient(), "RestartBenchClient");
                    nextRetry = Time.realtimeSinceStartup + ClientRetrySeconds;
                }

                if (Time.realtimeSinceStartup >= nextLog)
                {
                    Debug.Log("[NetBench] Connecting...");
                    nextLog = Time.realtimeSinceStartup + 5f;
                }

                yield return new WaitForSecondsRealtime(0.5f);
            }

            if (!_adapter.IsClientConnected)
            {
                _run.error = "Client never connected before -connectTimeout";
                Debug.LogError("[NetBench] " + _run.error);
                Finish(1);
                yield break;
            }

            Debug.Log("[NetBench] Connected.");
            _run.connectedAtStart = 1;
            ReadTickRate();

            if (BenchRegistry.ActiveSlot() == 0)
                yield return Window(0, _idleSeconds);

            var remaining = new List<int>(_tests);

            bool disconnected = false;
            while (remaining.Count > 0)
            {
                if (!_adapter.IsClientConnected)
                {
                    disconnected = true;
                    break;
                }

                // The server runs tests in list order and despawns between them, so the first
                // remaining test that uses the active prefab slot is the one being run.
                int slot = BenchRegistry.ActiveSlot();
                int test = 0;
                if (slot != 0)
                {
                    for (int i = 0; i < remaining.Count; i++)
                    {
                        if (BenchRegistry.SlotOf(remaining[i]) == slot)
                        {
                            test = remaining[i];
                            break;
                        }
                    }
                }

                if (test == 0)
                {
                    yield return null;
                    continue;
                }

                ApplyMode(test);
                Debug.Log($"[NetBench] Test {test} {TestNames[test]} detected ({BenchRegistry.Count(slot)} objects, mode={BenchRegistry.Mode}), warming up {_warmupSeconds}s");
                yield return new WaitForSecondsRealtime(_warmupSeconds);
                // Slightly shorter than the server's window so the client never measures past a despawn.
                yield return Window(test, Mathf.Max(1f, WindowSeconds(test) - 1f));
                remaining.Remove(test);

                // Stay connected even after the last (shorter) client window: the server is still measuring.
                // The existing overall run timeout handles a peer that never signals despawn/disconnect.
                while (BenchRegistry.Count(slot) > 0 && _adapter.IsClientConnected)
                    yield return new WaitForSecondsRealtime(0.1f);

                CaptureDelivery(test);
                ResetMode();
            }

            // The server disconnecting everyone is how a run ends. A client that recorded some tests
            // but not all missed a spawn/despawn transition (a netcode delivery finding, recorded in
            // `error` and visible in the report), not a harness failure; only a client that never
            // measured anything fails the job.
            if (disconnected && remaining.Count > 0)
            {
                var missed = new List<string>();
                for (int i = 0; i < remaining.Count; i++)
                    missed.Add(TestNames[remaining[i]]);
                int recorded = _tests.Length - remaining.Count;
                _run.error = $"missed tests: {string.Join(",", missed)}";
                Debug.LogWarning($"[NetBench] Disconnected with {remaining.Count} test(s) never observed ({string.Join(",", missed)}); recorded {recorded}/{_tests.Length}.");
                Finish(recorded > 0 ? 0 : 1);
                yield break;
            }

            Finish(0);
        }

        private void ReadTickRate()
        {
            if (_run.tickRate > 0)
                return;

            // Adapters may not know the tick rate until the connection has settled; never let that abort a run.
            try
            {
                _run.tickRate = _adapter.TickRate;
                if (_run.tickRate > 0)
                    BenchRegistry.TickRate = _run.tickRate;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[NetBench] TickRate unavailable yet: {e.Message}");
            }
        }

        private void EnforceFrameCap()
        {
            // Several netcodes set their own cap when they start (Mirror: sendRate on headless servers,
            // FishNet: its TimeManager frame rate). Re-assert ours so CPU numbers stay comparable.
            QualitySettings.vSyncCount = 0;
            if (Application.targetFrameRate != _fps)
            {
                Debug.Log($"[NetBench] Frame cap was {Application.targetFrameRate}, re-applying {_fps}");
                Application.targetFrameRate = _fps;
            }
        }

        /// <summary>
        /// Full collection between tests, outside any window, so the collections and heap growth counted
        /// inside a window come from that test's own allocations rather than from where the allocator
        /// happened to be when the window opened.
        /// </summary>
        private static void CollectGarbage()
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
        }

        /// <summary>Static only checks that untouched objects cost nothing, so it gets the short Idle window.</summary>
        private float WindowSeconds(int test) => test == TestStatic ? _idleSeconds : _benchSeconds;

        private void CaptureDelivery(int test)
        {
            if (BenchRegistry.SlotOf(test) != 4 || _run.tests.Count == 0)
                return;
            var result = _run.tests[_run.tests.Count - 1];
            if (result.test != test) return;
            result.rpcsSent = BenchRegistry.RpcsSent;
            result.rpcsReceived = BenchRegistry.RpcsReceived;
            result.syncMutations = BenchRegistry.SyncMutations;
            result.deliveryComplete = BenchRegistry.Count(4) == 0 && !result.truncated;
            result.finalStateObjects = BenchRegistry.FinalStateObjects;
            result.finalStateHash = test == TestSyncVars ? BenchRegistry.FinalStateHash : null;
            WriteResults(quiet: true);
        }

        private IEnumerator Window(int test, float seconds)
        {
            var load = new LoadSampler();
            var markers = new MarkerSampler();
            var rtts = new List<double>();
            int slot = BenchRegistry.SlotOf(test);
            bool churn = _isServer && test == TestSpawnChurn;
            int churnCount = Mathf.Max(1, _objects / 50);
            bool reroll = _isServer && test == TestVisibilityChurn;
            double rerollAcc = 0;
            int rerollCursor = 0;
            long rerolls = 0;

            EnforceFrameCap();
            ReadTickRate();
            // Record the minimum observed population, including losses during the window.
            int connections = _isServer ? _adapter.ConnectedClientCount : 1;
            bool observeSync = !_isServer && test == TestSyncVars;
            if (observeSync) SyncObservation.Begin();
            load.Begin(_iface);
            markers.Begin(_adapter.ProfilerMarkerPrefixes);
            long inputs0 = BenchRegistry.ServerInputsReceived;
            long rpcsSent0 = BenchRegistry.RpcsSent;
            long rpcsReceived0 = BenchRegistry.RpcsReceived;
            long mutations0 = BenchRegistry.SyncMutations;

            double elapsed = 0;
            float nextRtt = 0;
            double churnAcc = 0;
            bool truncated = false;

            while (elapsed < seconds)
            {
                yield return null;
                float dt = Time.unscaledDeltaTime;
                elapsed += dt;

                load.SampleFrame();
                markers.Sample();
                if (_isServer)
                    connections = Math.Min(connections, _adapter.ConnectedClientCount);
                else if (!_adapter.IsClientConnected)
                {
                    connections = 0;
                    truncated = true;
                    break;
                }

                if (!_isServer)
                {
                    nextRtt -= dt;
                    if (nextRtt <= 0)
                    {
                        double rtt = _adapter.ClientRttMs;
                        if (rtt > 0)
                            rtts.Add(rtt);
                        nextRtt = RttSampleInterval;
                    }
                }

                if (churn)
                {
                    int ticks = BenchRegistry.AdvanceTicks(ref churnAcc, dt, BenchRegistry.TickInterval);
                    for (int i = 0; i < ticks; i++)
                    {
                        _adapter.DespawnOldest(churnCount);
                        _adapter.SpawnTest(slot, churnCount);
                    }
                }

                if (reroll)
                {
                    // Round-robin, so every object changes audience once per period and the changes
                    // are spread evenly over the window.
                    int total = BenchRegistry.Count(slot);
                    rerollAcc += dt * total / s_visibilityChurnSeconds;
                    int due = (int)rerollAcc;
                    rerollAcc -= due;
                    for (int i = 0; i < due && total > 0; i++)
                        _adapter.RerollVisibility(rerollCursor++ % total);
                    rerolls += due;
                }

                if (test != 0 && BenchRegistry.Count(slot) == 0)
                {
                    truncated = true;
                    break;
                }

                if (test == 0 && BenchRegistry.ActiveSlot() != 0)
                {
                    truncated = true;
                    break;
                }
            }

            var stats = load.End();
            if (observeSync) SyncObservation.End();
            var cpuMarkers = markers.End();
            long inputs = BenchRegistry.ServerInputsReceived - inputs0;
            double wall = Math.Max(0.001, stats.wallSeconds);

            var result = new TestResult
            {
                test = test,
                name = TestNames[test],
                objects = BenchRegistry.Count(slot),
                visibleOneIn = IsVisibilityTest(test) ? s_visibleOneIn : 0,
                visibilityRerollsPerSec = rerolls / wall,
                windowSeconds = stats.wallSeconds,
                connections = connections,
                truncated = truncated,
                cpuPercent = stats.cpuPercent,
                avgFrameMs = stats.avgFrameMs,
                minFrameMs = stats.minFrameMs,
                maxFrameMs = stats.maxFrameMs,
                p95FrameMs = stats.p95FrameMs,
                p99FrameMs = stats.p99FrameMs,
                avgFps = stats.avgFps,
                frameCount = stats.frameCount,
                gcCollections = stats.gcCollections,
                gcAllocBytes = stats.gcAllocBytes,
                gcAllocBytesPerSec = stats.gcAllocBytes >= 0 ? stats.gcAllocBytes / wall : -1,
                gcAllocEstimated = stats.gcAllocEstimated,
                managedHeapBytes = stats.managedHeapBytes,
                peakRssBytes = stats.peakRssBytes,
                iface = _iface,
                inputsReceived = inputs,
                inputsPerSec = inputs / wall,
                rpcsSentPerSec = (BenchRegistry.RpcsSent - rpcsSent0) / wall,
                rpcsReceivedPerSec = (BenchRegistry.RpcsReceived - rpcsReceived0) / wall,
                syncMutationsPerSec = (BenchRegistry.SyncMutations - mutations0) / wall,
                syncObservationAvailable = observeSync && SyncObservation.Samples > 0,
                syncObservedChanges = observeSync ? SyncObservation.Changes : 0,
                syncObservedChangesPerSec = observeSync ? SyncObservation.Changes / wall : 0,
                syncFieldSamples = observeSync ? SyncObservation.Samples : 0,
                syncSilenceAvgMs = observeSync && SyncObservation.Samples > 0 ? SyncObservation.SilenceSumMs / SyncObservation.Samples : 0,
                syncSilenceMaxMs = observeSync ? SyncObservation.SilenceMaxMs : 0,
                cpuMarkers = cpuMarkers
            };

            if (stats.ifaceDelta.valid)
            {
                result.txBytes = stats.ifaceDelta.txBytes;
                result.rxBytes = stats.ifaceDelta.rxBytes;
                result.txBytesPerSec = stats.ifaceDelta.txBytes / wall;
                result.rxBytesPerSec = stats.ifaceDelta.rxBytes / wall;
                result.txPacketsPerSec = stats.ifaceDelta.txPackets / wall;
                result.rxPacketsPerSec = stats.ifaceDelta.rxPackets / wall;
            }

            if (rtts.Count > 0)
            {
                double sum = 0;
                for (int i = 0; i < rtts.Count; i++)
                    sum += rtts[i];
                rtts.Sort();
                result.rttSamples = rtts.Count;
                result.rttAvgMs = sum / rtts.Count;
                result.rttP50Ms = LoadSampler.Percentile(rtts, 0.50);
                result.rttP95Ms = LoadSampler.Percentile(rtts, 0.95);
                result.rttP99Ms = LoadSampler.Percentile(rtts, 0.99);
            }

            _run.tests.Add(result);
            // Rewrite the file now: a server that crashes in a later test still leaves this one on disk.
            WriteResults(quiet: true);

            Debug.Log($"[NetBench] {result.name}: objects={result.objects} conns={result.connections} window={result.windowSeconds:F1}s " +
                      $"cpu={result.cpuPercent:F1}% frame={result.avgFrameMs:F2}ms p95={result.p95FrameMs:F2}ms " +
                      $"tx={result.txBytesPerSec:F0}B/s rx={result.rxBytesPerSec:F0}B/s rttP50={result.rttP50Ms:F1}ms " +
                      $"inputs/s={result.inputsPerSec:F0} gc={result.gcCollections} alloc={result.gcAllocBytesPerSec / 1024:F0}KB/s rss={result.peakRssBytes / 1048576}MB truncated={truncated}");
        }

        private bool Try(Action action, string what)
        {
            try
            {
                action();
                return true;
            }
            catch (Exception e)
            {
                _run.error = $"{what} failed: {e.Message}";
                Debug.LogException(e);
                Finish(1);
                return false;
            }
        }

        private void WriteResults(bool quiet = false)
        {
            if (string.IsNullOrEmpty(_resultsPath) || _run == null)
                return;

            try
            {
                var dir = Path.GetDirectoryName(Path.GetFullPath(_resultsPath));
                if (!string.IsNullOrEmpty(dir))
                    Directory.CreateDirectory(dir);

                // Keep the last complete snapshot if a resource guard kills us during this write.
                // Both paths are on the same filesystem; replacement is outside the timed window.
                var temporaryPath = _resultsPath + ".tmp";
                File.WriteAllText(temporaryPath, JsonUtility.ToJson(_run, true));
                if (File.Exists(_resultsPath))
                    File.Replace(temporaryPath, _resultsPath, null);
                else
                    File.Move(temporaryPath, _resultsPath);
                if (!quiet)
                    Debug.Log($"[NetBench] Results written to {_resultsPath}");
            }
            catch (Exception e)
            {
                Debug.LogError($"[NetBench] Failed to write results: {e}");
            }
        }

        private void Finish(int exitCode)
        {
            if (_finished)
                return;

            _finished = true;
            ResetMode();
            if (_run != null)
                _run.completed = true;
            WriteResults();

            try
            {
                _adapter?.ShutdownBench();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }

            StartCoroutine(QuitSoon(exitCode));
        }

        private IEnumerator QuitSoon(int exitCode)
        {
            yield return new WaitForSecondsRealtime(1f);
            Debug.Log($"[NetBench] Exiting with code {exitCode}");
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit(exitCode);
#endif
        }
    }
}
