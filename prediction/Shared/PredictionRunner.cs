using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Text;
using PurrNet.NetBench;
using UnityEngine;
using UnityEngine.Networking;

namespace PredictionBench
{
    [Serializable]
    public class PredictionReport
    {
        public int schemaVersion = 1;
        public string suite = "prediction", workload;
        public string solution, predictionScope, replayDefinition, unityVersion, peer, role, diagnosticJson, provenanceJson;
        public string workCountersJson, matchWindowJson;
        public bool success, restoresAvailable, serverIsObserver;
        public bool linuxMetricsAvailable, developmentBuild;
        public bool cpuMetricsAvailable;
        public bool detailedDiagnostics;
        public string scriptingBackend;
        public string networkCounterScope = "host-wide loopback aggregate; not per-peer bandwidth; excludes Photon Cloud traffic";
        public string error;
        public string memoryDiagnosticJson;
        public bool memorySnapshotRequested, memorySnapshotSucceeded;
        public string memorySnapshotPath;
        public PredictionConfig config;
        public int actualTickRate, observedObjects, ownedObjects;
        public int requestedFrameCap = 60, actualFrameCap;
        public double rttMs;
        public long forwardCalls, replayCalls, appliedInputs, restoreCalls, restoreDistance;
        public long ownedForwardCalls, ownedReplayCalls;
        public LoadStats load;
        public PawnSnapshot[] finalState;
        public ArenaReport arena;
    }

    [Serializable]
    public class ArenaReport
    {
        public int tick, hash;
        public int expectedHash;        // Scripted: what ArenaWorld alone comes to
        public double ticksPerSecond;   // Over the measured window
        public double settledSeconds;   // From the inputs' stop until this peer had the fight's end as the server has it
        public int alive, flying;
        public long kills, deaths, shots;
    }

    public class PredictionRunner : MonoBehaviour
    {
        [Serializable]
        private struct Distance
        {
            public double apartMs;
            public bool direct;
        }

        [Serializable]
        private struct Ended
        {
            public int tick, hash;
        }

        public PredictionAdapter adapter;
        private PredictionConfig _config;
        private PredictionReport _report;
        private string _results;
        private bool _finished;
        private readonly LoadSampler _sampler = new LoadSampler();
        private string _error;
        private double _settled;

        private void Awake()
        {
            WindowsTimers.Keep();
            Application.targetFrameRate = 60;
            Application.runInBackground = true;
            QualitySettings.vSyncCount = 0;
            _results = Arg("-predictionResults", "prediction.json");
            _config = new PredictionConfig
            {
                role = Arg("-predictionRole", "server"), peer = Arg("-predictionPeer", "server"),
                coordinator = Arg("-predictionCoordinator", "http://127.0.0.1:17999"),
                serverHost = Arg("-serverHost", "127.0.0.1"), session = Arg("-session", "prediction-bench"),
                region = Arg("-region", "eu"), clients = int.Parse(Arg("-count", "1")),
                objects = int.Parse(Arg("-benchObjects", "32")), tickRate = int.Parse(Arg("-tickRate", "60")),
                port = int.Parse(Arg("-port", "17800")), seconds = float.Parse(Arg("-benchSeconds", "10"), System.Globalization.CultureInfo.InvariantCulture),
                warmupSeconds = float.Parse(Arg("-warmupSeconds", "3"), System.Globalization.CultureInfo.InvariantCulture),
                detailedDiagnostics = bool.Parse(Arg("-predictionDiagnostics", Debug.isDebugBuild ? "true" : "false")),
                cloudRttMs = float.Parse(Arg("-cloudRtt", "-1"), System.Globalization.CultureInfo.InvariantCulture),
                cloudLossPercent = float.Parse(Arg("-cloudLoss", "0"), System.Globalization.CultureInfo.InvariantCulture),
                workload = Arg("-workload", PredictionWorkload.HeldInput), arenaUntil = int.Parse(Arg("-arenaUntil", "0"))
            };
            if (!_config.Arena && _config.workload != PredictionWorkload.HeldInput)
                throw new ArgumentException($"-workload {_config.workload}: this player has {PredictionWorkload.HeldInput} and {PredictionWorkload.ArenaGame}");
            PredictionWorkload.Arena = _config.Arena;
            PredictionWorkload.Player = _config.role == "server" ? 0 : int.Parse(_config.peer.Substring(_config.peer.LastIndexOf('-') + 1));
            _report = new PredictionReport { solution = adapter.Solution, workload = _config.workload, predictionScope = adapter.PredictionScope,
                replayDefinition = adapter.ReplayDefinition, restoresAvailable = adapter.RestoresAvailable, serverIsObserver = adapter.ServerIsObserver,
                unityVersion = Application.unityVersion, peer = _config.peer, role = _config.role, config = _config,
                detailedDiagnostics = _config.detailedDiagnostics };
            _report.provenanceJson = Resources.Load<TextAsset>("PredictionProvenance").text;
            _report.linuxMetricsAvailable = File.Exists("/proc/self/stat");
            _report.developmentBuild = Debug.isDebugBuild;
#if ENABLE_IL2CPP
            _report.scriptingBackend = "IL2CPP";
#else
            _report.scriptingBackend = "Mono";
#endif
            Application.logMessageReceived += OnLog;
        }

        private void Start() => StartCoroutine(Run());

        private IEnumerator Run()
        {
            adapter.Initialize(_config);
            float deadline = Time.realtimeSinceStartup + 120;
            while (!adapter.Connected)
            {
                if (_error != null || Time.realtimeSinceStartup > deadline) { Finish(false, _error ?? "Connection timeout. " + adapter.Describe()); yield break; }
                yield return null;
            }
            if (adapter.Server) Debug.Log("[PredictionBench] Server listening");
            while (adapter.Server && adapter.ConnectedClients != _config.clients)
            {
                if (_error != null || Time.realtimeSinceStartup > deadline) { Finish(false, _error ?? "Client population timeout"); yield break; }
                yield return null;
            }
            if (adapter.Server) adapter.Spawn();
            while (adapter.Snapshot().Length != _config.objects)
            {
                if (_error != null || Time.realtimeSinceStartup > deadline) { Finish(false, _error ?? $"Spawn timeout: {adapter.Snapshot().Length} of {_config.objects} objects. {adapter.Describe()}"); yield break; }
                yield return new WaitForSecondsRealtime(0.1f);
            }
            var observed = adapter.Snapshot();
            _report.observedObjects = observed.Length;
            _report.ownedObjects = observed.Count(p => p.owned);
            _report.actualTickRate = adapter.ActualTickRate;
            if (_report.actualTickRate != _config.tickRate || (!adapter.Server && _report.ownedObjects == 0))
            { Finish(false, "Wrong tick rate or no locally owned predicted objects"); yield break; }

            // The harness adds what the distance leaves of the case's round trip, on the machine's network
            // and not in the player, and answers before anybody is measured.
            string distance = Arg("-distance", "");
            if (distance != "")
            {
                double lowest = double.MaxValue, until = Time.realtimeSinceStartupAsDouble + 2;
                while (Time.realtimeSinceStartupAsDouble < until || (lowest == double.MaxValue && Time.realtimeSinceStartup < deadline))
                {
                    if (_error != null) { Finish(false, _error); yield break; }
                    if (adapter.LatestRttMs > 0) lowest = Math.Min(lowest, adapter.LatestRttMs);
                    yield return null;
                }
                if (lowest == double.MaxValue) { Finish(false, "No round trip was measured to add to"); yield break; }
                File.WriteAllText(distance + ".new", JsonUtility.ToJson(new Distance { apartMs = lowest, direct = adapter.ReachesServerDirectly }));
                File.Move(distance + ".new", distance);
                while (!File.Exists(distance + ".set"))
                {
                    if (_error != null || Time.realtimeSinceStartup > deadline) { Finish(false, _error ?? "The harness never set the round trip"); yield break; }
                    yield return null;
                }
            }

            // Control traffic is outside the timed window. The coordinator releases every
            // peer only after all have received their full object population.
            using (var request = UnityWebRequest.Post(_config.coordinator + "/ready/" + _config.peer, "{}", "application/json"))
            {
                request.timeout = 120;
                yield return request.SendWebRequest();
                if (request.result != UnityWebRequest.Result.Success) { Finish(false, "Ready barrier: " + request.error); yield break; }
            }
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;
            PredictionWorkload.Running = true;
            double warmupEnd = LoadSampler.MonotonicSeconds() + _config.warmupSeconds;
            while (LoadSampler.MonotonicSeconds() < warmupEnd) yield return null;
            GC.Collect();
            Application.targetFrameRate = 60;
            _report.actualFrameCap = Application.targetFrameRate;
            GC.WaitForPendingFinalizers();
            GC.Collect();
            _report.rttMs = adapter.RttMs;
            adapter.BeginWorkCounters();
            adapter.BeginDiagnostics();
            PredictionWorkload.Begin();
            _sampler.Begin(Arg("-iface", "lo"));
            int arenaTick = adapter.ArenaTick;
            double started = LoadSampler.MonotonicSeconds();
            double end = started + _config.seconds;
            yield return null; // Exclude the frame that established the measurement window.
            while (LoadSampler.MonotonicSeconds() < end && _error == null)
            {
                if (!adapter.Connected || Application.targetFrameRate != 60)
                { _error = "Connection or frame-cap changed during measurement"; break; }
                _sampler.SampleFrame();
                yield return null;
            }
            _report.load = _sampler.End();
            double ticksPerSecond = (adapter.ArenaTick - arenaTick) / (LoadSampler.MonotonicSeconds() - started);
            _report.cpuMetricsAvailable = _report.load.cpuPercent >= 0;
            PredictionWorkload.Sampling = false;
            _report.diagnosticJson = adapter.EndDiagnostics();
            _report.workCountersJson = adapter.EndWorkCounters();
            _report.matchWindowJson = adapter.MatchWindowJson();
            _report.memoryDiagnosticJson = adapter.MemoryDiagnostics();
            _report.forwardCalls = PredictionWorkload.ForwardCalls;
            _report.replayCalls = PredictionWorkload.ReplayCalls;
            _report.ownedForwardCalls = PredictionWorkload.OwnedForwardCalls;
            _report.ownedReplayCalls = PredictionWorkload.OwnedReplayCalls;
            _report.appliedInputs = PredictionWorkload.AppliedInputs;
            _report.restoreCalls = PredictionWorkload.Corrections;
            _report.restoreDistance = PredictionWorkload.CorrectionDistance;
            PredictionWorkload.Running = false;
            // Every peer has stopped input generation before final snapshots are requested.
            // Final commands continue being supplied to the native input path while settling.
            using (var request = UnityWebRequest.Post(_config.coordinator + "/stopped/" + _config.peer, "{}", "application/json"))
            {
                request.timeout = 120;
                yield return request.SendWebRequest();
                if (request.result != UnityWebRequest.Result.Success) { Finish(false, "Stop barrier: " + request.error); yield break; }
            }
            yield return new WaitForSecondsRealtime(5);
            if (_config.arenaUntil > 0)
            {
                deadline = Time.realtimeSinceStartup + 120;
                while (adapter.ArenaTick < _config.arenaUntil && _error == null && Time.realtimeSinceStartup < deadline) yield return null;
                yield return new WaitForSecondsRealtime(3); // The last of it was predicted.
            }
            if (_config.Arena)
            {
                // A client that fell behind is still on its way to the fight's end, and until then its last ticks are
                // predicted. The server says what it ended as; a client has until then, or a minute, to come to the same.
                // Another end is left as it is, for the harness to refuse.
                double stopped = LoadSampler.MonotonicSeconds() - 5;
                if (adapter.Server)
                {
                    int tick = adapter.ArenaTick;
                    double since = LoadSampler.MonotonicSeconds();
                    while (LoadSampler.MonotonicSeconds() - since < 3 && LoadSampler.MonotonicSeconds() - stopped < 60)
                    {
                        yield return null;
                        if (adapter.ArenaTick == tick) continue;
                        tick = adapter.ArenaTick;
                        since = LoadSampler.MonotonicSeconds();
                    }
                    var mine = ReadWorld();
                    _settled = LoadSampler.MonotonicSeconds() - stopped;
                    using (var request = UnityWebRequest.Post(_config.coordinator + "/ended",
                        JsonUtility.ToJson(new Ended { tick = mine.tick, hash = mine.Hash() }), "application/json"))
                    {
                        request.timeout = 60;
                        yield return request.SendWebRequest();
                        if (request.result != UnityWebRequest.Result.Success) { Finish(false, "The fight's end: " + request.error); yield break; }
                    }
                }
                else
                {
                    Ended ended;
                    using (var request = UnityWebRequest.Get(_config.coordinator + "/ended"))
                    {
                        request.timeout = 90;
                        yield return request.SendWebRequest();
                        if (request.result != UnityWebRequest.Result.Success) { Finish(false, "The fight's end: " + request.error); yield break; }
                        ended = JsonUtility.FromJson<Ended>(request.downloadHandler.text);
                    }
                    double until = LoadSampler.MonotonicSeconds() + 60;
                    while (_error == null && LoadSampler.MonotonicSeconds() < until)
                    {
                        if (adapter.ArenaTick == ended.tick && ReadWorld().Hash() == ended.hash) break;
                        yield return new WaitForSecondsRealtime(0.25f);
                    }
                    _settled = LoadSampler.MonotonicSeconds() - stopped;
                }
            }
            _report.finalState = adapter.Snapshot().OrderBy(p => p.index).ToArray();
            if (_config.Arena) _report.arena = ReadArena(ticksPerSecond);
            // Optional retained-heap diagnostic, after timing, input shutdown and final state capture.
            string snapshotPath = Arg("-predictionMemorySnapshot", "");
            if (!string.IsNullOrEmpty(snapshotPath))
            {
                _report.memorySnapshotRequested = true;
                _report.memorySnapshotPath = Path.GetFullPath(snapshotPath);
                bool completed = false;
                if (File.Exists(_report.memorySnapshotPath))
                    _error = "Refusing to replace memory snapshot: " + _report.memorySnapshotPath;
                else
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(_report.memorySnapshotPath));
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    GC.Collect();
                    Unity.Profiling.Memory.MemoryProfiler.TakeSnapshot(_report.memorySnapshotPath,
                        (_, success) => { _report.memorySnapshotSucceeded = success; completed = true; },
                        Unity.Profiling.Memory.CaptureFlags.ManagedObjects | Unity.Profiling.Memory.CaptureFlags.NativeObjects);
                    double snapshotDeadline = Time.realtimeSinceStartupAsDouble + 30;
                    while (!completed && Time.realtimeSinceStartupAsDouble < snapshotDeadline) yield return null;
                    if (!completed || !_report.memorySnapshotSucceeded)
                        _error = "Memory snapshot capture failed or timed out";
                }
            }
            bool active = _report.forwardCalls + _report.replayCalls > 0 &&
                _report.finalState.Length == _config.objects && _report.finalState.All(p => _config.Arena ? p.index >= _config.clients || p.state.lastSequence > 0 : p.state.appliedInputs > 0);
            Finish(active && _error == null, _error ?? (active ? null : "Inactive or incomplete predicted workload"), quit: false);
            // Hold native networking alive until every peer captured its final state.
            using (var request = UnityWebRequest.Post(_config.coordinator + "/done/" + _config.peer, "{}", "application/json"))
            {
                request.timeout = 120;
                yield return request.SendWebRequest();
                if (request.result != UnityWebRequest.Result.Success)
                { _report.success = false; _report.error = "Final barrier: " + request.error; WriteReport(); }
            }
            Application.Quit(_report.success ? 0 : 1);
        }

        private ArenaWorld ReadWorld()
        {
            var world = new ArenaWorld(_config.objects, _config.clients);
            Array.Clear(world.shots, 0, world.shots.Length);
            adapter.ReadArena(world);
            world.tick = adapter.ArenaTick;
            return world;
        }

        private ArenaReport ReadArena(double ticksPerSecond)
        {
            var world = ReadWorld();
            var result = new ArenaReport { tick = world.tick, hash = world.Hash(), ticksPerSecond = ticksPerSecond, settledSeconds = _settled,
                alive = world.actors.Count(a => a.health > 0), flying = world.shots.Count(s => s.life > 0),
                kills = world.actors.Sum(a => (long)a.kills), deaths = world.actors.Sum(a => (long)a.deaths), shots = world.actors.Sum(a => (long)a.shots) };
            if (_config.arenaUntil == 0) return result;
            var alone = new ArenaWorld(_config.objects, _config.clients) { until = _config.arenaUntil };
            for (int i = 0; i < _config.arenaUntil; i++) alone.Step();
            result.expectedHash = alone.Hash();
            return result;
        }

        private void OnLog(string message, string stack, LogType type)
        {
            if (type == LogType.Exception || type == LogType.Error || type == LogType.Assert)
                _error = message;
        }

        private void Finish(bool success, string error, bool quit = true)
        {
            _finished = true;
            _report.success = success;
            _report.error = error;
            WriteReport();
            if (quit) Application.Quit(success ? 0 : 1);
        }

        private void WriteReport()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(_results)));
            File.WriteAllText(_results, JsonUtility.ToJson(_report, true), Encoding.UTF8);
        }

        private void OnDestroy()
        {
            Application.logMessageReceived -= OnLog;
            if (!_finished && _report != null) Finish(false, "Runner destroyed before completion", quit: false);
        }

        public static string Arg(string name, string fallback)
        {
            var args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, name);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : fallback;
        }
    }
}
