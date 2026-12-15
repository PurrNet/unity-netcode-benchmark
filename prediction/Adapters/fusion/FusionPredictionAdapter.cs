using System;
using System.Collections.Generic;
using System.Linq;
using Fusion;
using Fusion.Photon.Realtime;
using Fusion.Sockets;
using UnityEngine;

namespace PredictionBench
{
    public class FusionPredictionAdapter : PredictionAdapter, INetworkRunnerCallbacks
    {
        public FusionPredictionPawn prefab;
        public FusionArenaActor actorPrefab;
        public FusionArenaWorld worldPrefab;
        private FusionArenaWorld _world;
        private NetworkRunner _runner;
        private int _sequence;
#if PREDICTION_OWNED_ONLY
        public override string Solution => "fusion-owned";
        public override string PredictionScope => "Server mode: a client predicts objects it has input authority over; proxies receive networked state";
#else
        public override string Solution => "fusion";
        public override string PredictionScope => "Server mode with NetworkRunner.SetIsSimulated on every proxy: a client predicts and re-simulates every object";
#endif
        public override string ReplayDefinition => "NetworkRunner.IsResimulation";
        public override bool Connected => _runner && _runner.IsRunning && (Server || _runner.LocalPlayer.IsRealPlayer);
        public override int ConnectedClients => _runner ? _runner.ActivePlayers.Count() : 0;
        public override int ActualTickRate => (int)_runner.TickRate;
        public override double RttMs => Server ? 0 : _runner.GetPlayerRtt(_runner.LocalPlayer) * 1000;
        // Exactly 100 ms is what Fusion says before it has measured any.
        public override double LatestRttMs => Math.Abs(RttMs - 100) < 1e-6 ? 0 : RttMs;
        public override bool ReachesServerDirectly => _runner.CurrentConnectionType == ConnectionType.Direct;
        protected override async void Connect()
        {
            if (Config.Arena)
            {
                FusionArenaWorld.Actors = new FusionArenaActor[Config.objects];
                FusionArenaWorld.Arena = new ArenaWorld(Config.objects, Config.clients) { until = Config.arenaUntil };
                FusionArenaWorld.Owned = Server ? 0 : 1;
            }
            _runner = new GameObject("Fusion runner").AddComponent<NetworkRunner>();
            _runner.ProvideInput = !Server;
            _runner.AddCallbacks(this);
            var selection = NetworkProjectConfig.Global.Simulation.TickRateSelection;
            selection.Client = Config.tickRate;
            selection.ClientSendInterval = selection.ServerTickInterval = selection.ServerSendInterval = 1;
            NetworkProjectConfig.Global.Simulation.TickRateSelection = selection;
            // 128 MiB, the same on the server and every client. The project's own heap fills up with the snapshots of
            // 1,000 objects at 60 Hz ("All buckets are full"), which ends the client's simulation.
            NetworkProjectConfig.Global.Heap.PageShift = (PageSizes)18;
            NetworkProjectConfig.Global.Heap.PageCount = 512;
            var settings = new FusionAppSettings();
            PhotonAppSettings.Global.AppSettings.CopyTo(settings);
            settings.FixedRegion = Config.region;
            var result = await _runner.StartGame(new StartGameArgs {
                GameMode = Server ? GameMode.Server : GameMode.Client, SessionName = Config.session,
                PlayerCount = Config.clients + 1, CustomPhotonAppSettings = settings,
                Scene = SceneRef.FromIndex(0), SceneManager = _runner.gameObject.AddComponent<NetworkSceneManagerDefault>() });
            if (!result.Ok) Debug.LogError("Fusion start failed: " + result.ShutdownReason);
        }
        public override void Spawn()
        {
            var players = _runner.ActivePlayers.OrderBy(p => p.RawEncoded).ToArray();
            if (Config.Arena)
            {
                int side = ArenaRules.Side(Config.objects);
                for (int i = 0; i < Config.objects; i++)
                {
                    int index = i;
                    _runner.Spawn(actorPrefab.GetComponent<NetworkObject>(), inputAuthority: i < players.Length ? players[i] : (PlayerRef?)null,
                        onBeforeSpawned: (runner, obj) =>
                        {
                            var actor = obj.GetComponent<FusionArenaActor>();
                            actor.Index = index;
                            actor.State.actor = FusionActorState.From(ArenaRules.Born(index, side));
                        });
                }
                _runner.Spawn(worldPrefab.GetComponent<NetworkObject>());
                return;
            }
            for (int i = 0; i < Config.objects; i++)
            {
                int index = i;
                _runner.Spawn(prefab.GetComponent<NetworkObject>(), inputAuthority: players[i % players.Length],
                    onBeforeSpawned: (runner, obj) => obj.GetComponent<FusionPredictionPawn>().Index = index);
            }
        }
        private FusionArenaWorld World => _world ? _world : _world = FindFirstObjectByType<FusionArenaWorld>();
        public override int ArenaTick => Config.Arena && World && World.Object && World.Object.IsValid ? World.ArenaTick : 0;
        public override void ReadArena(ArenaWorld into) => World.Load(into);
        public override int ReadPlayerSequences(int[] sequences)
        {
            if (!Config.Arena || FusionArenaWorld.Actors == null || FusionArenaWorld.Actors.Length < sequences.Length) return -1;
            int own = -1;
            for (int i = 0; i < sequences.Length; i++)
            {
                var a = FusionArenaWorld.Actors[i];
                if (!a || !a.Object || !a.Object.IsValid) return -1;
                sequences[i] = a.State.actor.lastSequence;
                if (a.Object.HasInputAuthority) own = i;
            }
            return own;
        }
        public override PawnSnapshot[] Snapshot() => Config.Arena ? FusionArenaWorld.Actors.Where(a => a && a.Object && a.Object.IsValid).Select(Seen).ToArray()
            : FindObjectsByType<FusionPredictionPawn>(FindObjectsSortMode.None)
            .Where(p => p.Object && p.Object.IsValid).Select(p => new PawnSnapshot {
                index = p.Index, owned = p.Object.HasInputAuthority, state = p.State.ToCommon() }).ToArray();
        private static PawnSnapshot Seen(FusionArenaActor actor)
        {
            var at = actor.State.actor;
            return new PawnSnapshot { index = actor.Index, owned = actor.Object.HasInputAuthority, state = new DriveState { x = at.x, z = at.z, lastSequence = at.lastSequence } };
        }
        public void OnInput(NetworkRunner runner, NetworkInput input) => input.Set(FusionDriveInput.From(PredictionWorkload.Next(ref _sequence)));
        public void OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input) { }
        public void OnPlayerJoined(NetworkRunner runner, PlayerRef player) { }
        public void OnPlayerLeft(NetworkRunner runner, PlayerRef player) { }
        public void OnConnectedToServer(NetworkRunner runner) { }
        public void OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason) => Debug.LogError("Fusion disconnected: " + reason);
        public void OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token) { }
        public void OnConnectFailed(NetworkRunner runner, NetAddress address, NetConnectFailedReason reason) => Debug.LogError("Fusion connection failed: " + reason);
        public void OnShutdown(NetworkRunner runner, ShutdownReason reason) { }
        public void OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessions) { }
        public void OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data) { }
        public void OnHostMigration(NetworkRunner runner, HostMigrationToken token) { }
        public void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, ReadOnlySpan<byte> data) { }
        public void OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey key, float progress) { }
        public void OnSceneLoadDone(NetworkRunner runner) { }
        public void OnSceneLoadStart(NetworkRunner runner) { }
        public void OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
        public void OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
    }
}
