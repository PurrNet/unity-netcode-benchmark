using System;
using System.Linq;
using PurrNet;
using PurrNet.Simulation.Unity;
using PurrNet.Transports;
using UnityEngine;

namespace PredictionBench
{
    public class FrameworkPredictionAdapter : PredictionAdapter
    {
        // What the match did over the measured window, read at its ends and once a frame, outside the simulation.
        [Serializable]
        private class MatchWindow
        {
            public int schemaVersion = 1;
            public uint verifiedTicks, predictedTicks, resyncs, worldResends;
            public double meanUnconfirmedTicks;
            public uint maxUnconfirmedTicks, delayTicks, pingMs;
            public ulong sessionSentBytes, sessionReceivedBytes;
        }

        public NetworkManager manager;
        public FrameworkPredictionArena arena;
        public FrameworkArena shooter;
        private PurrRunner _runner;
        private FrameworkPredictionPawn[] _pawns = Array.Empty<FrameworkPredictionPawn>();
        private FrameworkArenaBody[] _actors = Array.Empty<FrameworkArenaBody>();
        private float _askAt;
        private uint _firstTick;
        private DriveInput _command;
        private bool _measuring, _letGo;
        private PurrEmbedStatus _before;
        private long _appliedBefore;
        private double _unconfirmed;
        private uint _mostUnconfirmed;
        private int _frames;

        public override string Solution => "framework";
        public override string PredictionScope => "deterministic world prediction and rollback for every object; inputs on the wire";
        public override string ReplayDefinition => "unavailable: replayed ticks are counted only while the match is profiled; see matchWindow.meanUnconfirmedTicks";
        private bool InMatch => _runner && _runner.Running && _runner.State == PurrSessionState.Connected;
        public override bool Connected => (Server ? manager.isServer : manager.isClient) && InMatch;
        public override int ConnectedClients => manager.playerCount;
        public override int ActualTickRate => _runner.Schema.tickRate;
        public override double RttMs => Server ? 0 : _runner.Status.pingMs;

        protected override void Connect()
        {
            manager.tickRate = Config.tickRate;
            var transport = (UDPTransport)manager.transport;
            transport.address = Config.serverHost;
            transport.serverPort = (ushort)Config.port;
            transport.maxConnections = Config.clients;
            if (Server) manager.StartServer(); else manager.StartClient();
        }

        public override void Spawn() { } // The match spawns its own, once each client's Ready command arrived.

        private void Update()
        {
            if (!_runner) _runner = PurrRunner.Current;
            if (!InMatch) return;
            var status = _runner.Status;
            if (_measuring)
            {
                var unconfirmed = status.predictedTick - status.verifiedTick;
                _unconfirmed += unconfirmed;
                _mostUnconfirmed = Math.Max(_mostUnconfirmed, unconfirmed);
                _frames++;
            }
            if (Server) return;
            if (!(Config.Arena ? FrameworkArena.Actors > 0 : arena.filled) && Time.realtimeSinceStartup >= _askAt)
            {
                _askAt = Time.realtimeSinceStartup + 1;
                if (Config.Arena) shooter.Ready(Config.clients, Config.objects, Config.arenaUntil);
                else arena.Ready(Config.clients, Config.objects);
                _asked++;
            }
            if (!PredictionWorkload.Running)
            {
                int last = _command.sequence;
                if (last == 0 || _letGo) return;
                _letGo = true;
                _command = PredictionWorkload.Next(ref last); // Lets go, and stays.
                _runner.Set(new FrameworkCommand { sequence = _command.sequence, x = _command.x, z = _command.z });
                return;
            }
            if (_firstTick == 0) _firstTick = status.predictedTick;
            // Sample can't count, so the sequence follows the predicted tick: a frame that runs two ticks sends one command.
            int sequence = (int)(status.predictedTick - _firstTick);
            if (sequence + 1 <= _command.sequence) return;
            _command = PredictionWorkload.Next(ref sequence);
            _runner.Set(new FrameworkCommand { sequence = _command.sequence, x = _command.x, z = _command.z });
        }

        public override int ArenaTick => FrameworkArena.Tick;

        private void FindActors()
        {
            if (_actors.Length != Config.objects || _actors.Any(a => !a))
                _actors = FindObjectsByType<FrameworkArenaBody>(FindObjectsSortMode.None);
        }

        public override void ReadArena(ArenaWorld into)
        {
            FindActors();
            foreach (var body in _actors)
            {
                var life = body.GetComponent<FrameworkArenaLife>();
                into.actors[body.index] = new ArenaActor { x = body.x, z = body.z, vx = body.vx, vz = body.vz,
                    aim = body.GetComponent<FrameworkArenaPilot>().aim, health = life.health, wait = life.wait,
                    kills = life.kills, deaths = life.deaths, shots = life.shots };
            }
            var flying = 0;
            foreach (var shot in PurrNet.Simulation.Match.FindAll<FrameworkArenaShot>())
                into.shots[flying++] = new ArenaShot { x = shot.x, z = shot.z, aim = shot.aim, life = shot.life, owner = shot.owner };
        }

        public override PawnSnapshot[] Snapshot()
        {
            if (Config.Arena)
            {
                FindActors();
                return _actors.Select(a => new PawnSnapshot { index = a.index, owned = a.isOwner, state = new DriveState {
                    x = a.x, z = a.z, lastSequence = a.GetComponent<FrameworkArenaPilot>().lastSequence } }).ToArray();
            }
            if (_pawns.Length != Config.objects || _pawns.Any(p => !p))
                _pawns = FindObjectsByType<FrameworkPredictionPawn>(FindObjectsSortMode.None);
            return _pawns.Select(p => new PawnSnapshot {
                index = p.index, owned = p.isOwner, state = new DriveState { x = p.x, z = p.z, lastSequence = p.lastSequence,
                    appliedInputs = p.appliedInputs, hash = p.hash, heldX = p.heldX, heldZ = p.heldZ, movedTicks = p.movedTicks } }).ToArray();
        }

        private long Applied()
        {
            long applied = 0;
            foreach (var actor in _actors) applied += actor.GetComponent<FrameworkArenaPilot>().lastSequence;
            foreach (var pawn in _pawns) applied += pawn.appliedInputs;
            return applied;
        }

        public override void BeginWorkCounters()
        {
            _before = _runner.Status;
            _appliedBefore = Applied();
            _unconfirmed = _frames = 0;
            _mostUnconfirmed = 0;
            _measuring = true;
        }

        public override string EndWorkCounters()
        {
            _measuring = false;
            var now = _runner.Status;
            var predicted = now.predictedTick - _before.predictedTick;
            // Native code runs the workload, so its work is read from the match rather than counted call by call.
            PredictionWorkload.ForwardCalls = (long)predicted * Config.objects;
            PredictionWorkload.OwnedForwardCalls = (long)predicted * (_pawns.Count(p => p.isOwner) + _actors.Count(a => a.isOwner));
            PredictionWorkload.AppliedInputs = Applied() - _appliedBefore;
            MatchJson = JsonUtility.ToJson(new MatchWindow {
                verifiedTicks = now.verifiedTick - _before.verifiedTick, predictedTicks = predicted,
                resyncs = now.resyncs - _before.resyncs, worldResends = now.worldResends - _before.worldResends,
                meanUnconfirmedTicks = _frames > 0 ? _unconfirmed / _frames : 0, maxUnconfirmedTicks = _mostUnconfirmed,
                delayTicks = now.delayTicks, pingMs = now.pingMs,
                sessionSentBytes = now.sentBytes - _before.sentBytes, sessionReceivedBytes = now.receivedBytes - _before.receivedBytes });
            return null;
        }

        public override string Describe() => !_runner
            ? "No PurrRunner in the scene"
            : $"State {_runner.State}, running {_runner.Running}, waiting {_runner.Waiting}, message '{_runner.Message}', " +
              $"player {_runner.Status.player}, verified tick {_runner.Status.verifiedTick}, predicted tick {_runner.Status.predictedTick}, " +
              $"arena shows an entity {_runner.EntityOf(arena.gameObject)}, clients ready {arena.ready?.Count ?? -1}, filled {arena.filled}, asked {_asked} times";

        private int _asked;
        private string MatchJson { get; set; }
        public override string EndDiagnostics() => "{}";
        public override string MatchWindowJson() => MatchJson;
    }
}
