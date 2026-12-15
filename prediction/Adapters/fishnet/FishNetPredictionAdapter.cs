using System;
using System.Linq;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Object.Prediction;
using FishNet.Object.Synchronizing;
using FishNet.Transporting;
using FishNet.Transporting.Tugboat;
using FishNet.Utility.Template;
using UnityEngine;

namespace PredictionBench
{
    public class FishNetPredictionAdapter : PredictionAdapter
    {
        public NetworkManager manager;
        public FishNetPredictionPawn prefab;
        public FishNetArenaActor actorPrefab;
        public FishNetArenaWorld worldPrefab;
        private FishNetArenaWorld _world;
#if PREDICTION_OWNED_ONLY
        public override string Solution => "fishnet-owned";
        public override string PredictionScope => "state forwarding disabled: a client predicts its own objects; the others' state arrives every tick in an unreliable ObserversRpc";
#else
        public override string Solution => "fishnet";
        public override string PredictionScope => "state forwarding enabled: a client simulates and replays every object";
#endif
        public override string ReplayDefinition => "ReplicateState.ContainsReplayed";
        public override bool RestoresAvailable => true;
        public override bool Connected => Server ? manager.ServerManager.Started : manager.ClientManager.Started;
        public override int ConnectedClients => manager.ServerManager.Clients.Values.Count(p => p.LoadedStartScenes(true));
        public override int ActualTickRate => manager.TimeManager.TickRate;
        public override double RttMs => manager.TimeManager.RoundTripTime;
        protected override void Connect()
        {
            if (Config.Arena)
            {
                FishNetArenaWorld.Actors = new FishNetArenaActor[Config.objects];
                FishNetArenaWorld.Arena = new ArenaWorld(Config.objects, Config.clients) { until = Config.arenaUntil };
                FishNetArenaWorld.Owned = Server ? 0 : 1;
            }
            manager.TimeManager.SetTickRate((ushort)Config.tickRate);
            manager.ServerManager.SetFrameRate(60);
            manager.ClientManager.SetFrameRate(60);
            var transport = (Tugboat)manager.TransportManager.Transport;
            transport.SetMaximumClients(Config.clients);
            transport.SetClientAddress(Config.serverHost);
            transport.SetServerBindAddress("0.0.0.0", IPAddressType.IPv4);
            transport.SetPort((ushort)Config.port);
            if (Server) manager.ServerManager.StartConnection(); else manager.ClientManager.StartConnection();
        }
        public override void Spawn()
        {
            var players = manager.ServerManager.Clients.OrderBy(p => p.Key).Select(p => p.Value).ToArray();
            if (Config.Arena)
            {
                for (int i = 0; i < Config.objects; i++)
                {
                    var actor = Instantiate(actorPrefab);
                    actor.SetIndex(i);
                    manager.ServerManager.Spawn(actor.gameObject, i < players.Length ? players[i] : null);
                }
                manager.ServerManager.Spawn(Instantiate(worldPrefab).gameObject);
                return;
            }
            for (int i = 0; i < Config.objects; i++)
            {
                var pawn = Instantiate(prefab);
                pawn.SetIndex(i);
                manager.ServerManager.Spawn(pawn.gameObject, players[i % players.Length]);
            }
        }
        private FishNetArenaWorld World => _world ? _world : _world = FindFirstObjectByType<FishNetArenaWorld>();
        public override int ArenaTick => Config.Arena && World ? World.arenaTick : 0;
        public override void ReadArena(ArenaWorld into) => World.Load(into);
        public override int ReadPlayerSequences(int[] sequences)
        {
            if (!Config.Arena || FishNetArenaWorld.Actors == null || FishNetArenaWorld.Actors.Length < sequences.Length) return -1;
            int own = -1;
            for (int i = 0; i < sequences.Length; i++)
            {
                var a = FishNetArenaWorld.Actors[i];
                if (!a || !a.IsSpawned) return -1;
                sequences[i] = a.actor.lastSequence;
                if (a.IsOwner) own = i;
            }
            return own;
        }
        public override PawnSnapshot[] Snapshot() => Config.Arena
            ? FishNetArenaWorld.Actors.Where(a => a && a.IsSpawned).Select(a => new PawnSnapshot { index = a.Index, owned = a.IsOwner,
                state = new DriveState { x = a.actor.x, z = a.actor.z, lastSequence = a.actor.lastSequence } }).ToArray()
            : FindObjectsByType<FishNetPredictionPawn>(FindObjectsSortMode.None)
            .Where(p => p.IsSpawned).Select(p => new PawnSnapshot { index = p.Index, owned = p.IsOwner, state = p.State }).ToArray();
    }
}
