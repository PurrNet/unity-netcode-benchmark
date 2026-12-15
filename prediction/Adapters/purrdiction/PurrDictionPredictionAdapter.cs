using System.Linq;
using PurrNet;
using PurrNet.Prediction;
using PurrNet.Transports;
using UnityEngine;

namespace PredictionBench
{
    public class PurrDictionPredictionAdapter : PredictionAdapter
    {
        public NetworkManager manager;
        public PredictionManager world;
        private readonly PurrDictionWorkCounters _workCounters = new PurrDictionWorkCounters();
        private GameObject[] _prefabs;
        private PurrDictionArena _arena;
#if PREDICTION_OWNED_ONLY
        private const PredictionPolicy PawnPolicy = PredictionPolicy.PredictedIfOwned;
        public override string Solution => "purrdiction-owned";
        public override string PredictionScope => "PredictedIfOwned: owned objects predict and replay; remote objects run verified ServerRelay ticks";
#else
        private const PredictionPolicy PawnPolicy = PredictionPolicy.FullPrediction;
        public override string Solution => "purrdiction";
        public override string PredictionScope => "FullPrediction for every object; world rollback";
#endif
        public override string ReplayDefinition => "PredictionManager.isReplaying (verified + gap + speculative); diagnosticJson separates passes";
        public override bool Connected => (Server ? manager.isServer : manager.isClient) && world.isSpawned;
        public override int ConnectedClients => manager.playerCount;
        public override int ActualTickRate => world.tickRate;
        public override double RttMs => 0; // Use native diagnostics; no invented RTT conversion.
        protected override void Connect()
        {
            manager.tickRate = Config.tickRate;
            manager.mtuExceededBehaviour = MTUExceededBehaviour.Fragment;
            var transport = (UDPTransport)manager.transport;
            transport.address = Config.serverHost;
            transport.serverPort = (ushort)Config.port;
            transport.maxConnections = Config.clients;
            var prefabs = ScriptableObject.CreateInstance<PredictedPrefabs>();
            prefabs.autoGenerate = false;
            prefabs.searchAllIfNoFolder = false;
            _prefabs = new GameObject[Config.Arena ? 0 : Config.objects];
            if (Config.Arena) _arena = new PurrDictionArena(Config, prefabs);
            for (int i = 0; i < _prefabs.Length; i++)
            {
                var pawn = new GameObject("State template " + i);
                pawn.SetActive(false);
                var component = pawn.AddComponent<PurrDictionPredictionPawn>();
                component.Index = i;
                component.SetPredictionPolicyOverride(PawnPolicy);
                _prefabs[i] = pawn;
                prefabs.prefabs.Add(new PredictedPrefab { prefab = pawn, pooled = false });
            }
            world.predictedPrefabs = prefabs;
            if (Server) manager.StartServer(); else manager.StartClient();
        }
        public override void Spawn()
        {
            var players = manager.players.OrderBy(p => p.id.value).ToArray();
            _arena?.Spawn(world, players);
            for (int i = 0; i < _prefabs.Length; i++)
                world.hierarchy.Create(_prefabs[i], Vector3.zero, Quaternion.identity, players[i % players.Length]);
        }
        public override int ArenaTick => _arena?.Tick ?? 0;
        public override void ReadArena(ArenaWorld into) => _arena.Read(into);
        public override int ReadPlayerSequences(int[] sequences) => _arena?.ReadPlayerSequences(sequences) ?? -1;
        public override PawnSnapshot[] Snapshot() => _arena != null ? _arena.Snapshot() : FindObjectsByType<PurrDictionPredictionPawn>(FindObjectsSortMode.None)
            .Where(p => p.predictionManager && p.gameObject.activeInHierarchy)
            .Select(p => new PawnSnapshot { index = p.Index, owned = p.IsOwner(), state = p.currentState.value }).ToArray();
        public override void BeginDiagnostics()
        {
            if (Config.detailedDiagnostics) PredictionPerformanceTelemetry.Begin(world);
        }
        public override string EndDiagnostics() => Config.detailedDiagnostics
            ? JsonUtility.ToJson(PredictionPerformanceTelemetry.End()) : "{}";
        public override void BeginWorkCounters() => _workCounters.Begin(world);
        public override string EndWorkCounters() => _workCounters.End(world);
        public override string MemoryDiagnostics() => JsonUtility.ToJson(PurrDictionMemoryDiagnostics.Capture(world));
    }
}
