using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Photon.Client;
using Photon.Deterministic;
using Photon.Realtime;
using Quantum;
using UnityEngine;

namespace PredictionBench
{
    public class QuantumPredictionAdapter : PredictionAdapter
    {
        // Read from the environment, as a command line is kept in the results.
        private const string AppIdVariable = "PREDICTION_QUANTUM_APP_ID";

        [Serializable]
        private class MatchWindow
        {
            public int schemaVersion = 1;
            public int verifiedTicks, predictedTicks, replayedTicks, rollbacks;
            public double meanUnconfirmedTicks, naturalRttMs;
            public int maxUnconfirmedTicks, delayTicks;
            // Payloads Photon's client counted, and their datagrams, for adding the headers the links count.
            public long sentBytes, receivedBytes, sentDatagrams, receivedDatagrams;
        }

        private RealtimeClient _client;
        private QuantumRunner _runner;
        private bool _started, _playerAdded;
        private string _step = "connecting to Photon";
        private double _naturalRtt = -1;
        private int _sequence;
        private DriveInput _input;
        private int _inputFrame = -1;

        private bool _measuring;
        private int _highestTick, _forward, _replayed, _verified, _rollbacks;
        private double _unconfirmed;
        private int _updates, _mostUnconfirmed;
        private long _appliedBefore;
        private TrafficStatsSnapshot _traffic;
        private string _window;

        public override string Solution => "quantum";
        public override string PredictionScope => "deterministic world prediction and rollback for every object; inputs on the wire";
        public override string ReplayDefinition => "a simulated tick no newer than one simulated before, verified or predicted";
        public override bool ServerIsObserver => true;
        private bool Running => _runner != null && _runner.Session != null && _runner.Session.IsRunning;
        public override bool Connected => _client != null && _client.InRoom && (_started ? Running && (Server || _playerAdded) : Server);
        public override int ConnectedClients => _client.CurrentRoom.PlayerCount - 1;
        public override int ActualTickRate => _runner.Session.SimulationRate;
        public override double RttMs => _client.RealtimePeer.Stats.RoundtripTime;
        public override double LatestRttMs => _client.RealtimePeer.Stats.LastRoundtripTime;

        protected override async void Connect()
        {
            try { await ConnectToMatch(); }
            catch (Exception error) { Debug.LogError($"Quantum failed while {_step}: {error}"); }
        }

        private async Task ConnectToMatch()
        {
            string appId = Environment.GetEnvironmentVariable(AppIdVariable);
            if (string.IsNullOrEmpty(appId))
                throw new InvalidOperationException($"set {AppIdVariable} to the App ID of a Quantum 3 app from dashboard.photonengine.com");
            var settings = new AppSettings(PhotonServerSettings.Global.AppSettings) {
                AppIdQuantum = appId, FixedRegion = Config.region, AppVersion = "prediction-bench" };
            QuantumCallback.Subscribe(this, (CallbackPollInput callback) => Poll(callback));
            QuantumCallback.Subscribe(this, (CallbackSimulateFinished callback) => Simulated(callback));
            QuantumCallback.Subscribe(this, (CallbackLocalPlayerAddConfirmed _) => _playerAdded = true);
            QuantumCallback.Subscribe(this, (CallbackLocalPlayerAddFailed callback) => Debug.LogError("Quantum refused the player: " + callback.Message));
            QuantumCallback.Subscribe(this, (CallbackPluginDisconnect callback) => Debug.LogError("Quantum's server disconnected this client: " + callback.Reason));
            _client = await MatchmakingExtensions.ConnectToRoomAsync(new MatchmakingArguments {
                PhotonSettings = settings, PluginName = "QuantumPlugin", RoomName = Config.session,
                MaxPlayers = Config.clients + 1, UserId = Config.session + Config.peer, CanOnlyJoin = !Server });

            _step = "setting the round trip";
            await SetRoundTrip();
            // Everyone starts the same match from its first tick, so that nobody needs a snapshot of it.
            _step = "waiting for the other peers";
            while (_client.CurrentRoom.PlayerCount < Config.clients + 1) await Task.Yield();

            _step = "starting the session";
            var session = QuantumDeterministicSessionConfigAsset.DefaultConfig;
            session.UpdateFPS = Config.tickRate;
            session.ChecksumInterval = 0; // What Quantum's manual has a release build use.
            var arguments = new SessionRunner.Arguments();
            arguments.InitForMultiplayer(new RuntimeConfig {
                Clients = Config.clients, Objects = Config.objects, Arena = Config.Arena, ArenaUntil = Config.arenaUntil,
                SimulationConfig = QuantumDefaultConfigs.Global.SimulationConfig, SystemsConfig = QuantumDefaultConfigs.Global.SystemsConfig,
            }, _client, _client.UserId);
            arguments.SessionConfig = session;
            _runner = (QuantumRunner)await SessionRunner.StartAsync(arguments);
            _started = true;
            if (!Server) _runner.Game.AddPlayer(new RuntimePlayer());
            _step = "playing";
        }

        // Photon's servers are some way off already. Its own network simulation adds what is missing of the case's round trip.
        private async Task SetRoundTrip()
        {
            var peer = _client.RealtimePeer;
            peer.PingInterval = 50;
            double until = Time.realtimeSinceStartupAsDouble + 2, lowest = double.MaxValue;
            while (Time.realtimeSinceStartupAsDouble < until)
            {
                await Task.Yield();
                if (peer.Stats.LastRoundtripTime > 0) lowest = Math.Min(lowest, peer.Stats.LastRoundtripTime);
            }
            _naturalRtt = lowest;
            if (Config.cloudRttMs <= 0 && Config.cloudLossPercent <= 0) return;
            double missing = Config.cloudRttMs - _naturalRtt;
            if (Config.cloudRttMs > 0 && missing < 0)
                throw new InvalidOperationException($"Photon's region '{Config.region}' is {_naturalRtt} ms away, more than the {Config.cloudRttMs} ms asked for: use a nearer region or a longer round trip");
            var simulation = peer.NetworkSimulationSettings;
            simulation.OutgoingLag = (int)Math.Round(Math.Max(0, missing) / 2);
            simulation.IncomingLag = (int)Math.Round(Math.Max(0, missing)) - simulation.OutgoingLag;
            simulation.OutgoingJitter = simulation.IncomingJitter = 0;
            simulation.OutgoingLossPercentage = simulation.IncomingLossPercentage = (int)Math.Round(Config.cloudLossPercent);
            peer.IsSimulationEnabled = true;
        }

        public override void Spawn() { } // The match spawns its own, once every player was added.

        private void Update()
        {
            if (!_started && _client != null) _client.Service(); // The session does it once there is one.
            if (!_measuring) return;
            int unconfirmed = _runner.Game.Frames.Predicted.Number - _runner.Game.Frames.Verified.Number;
            _unconfirmed += unconfirmed;
            _mostUnconfirmed = Math.Max(_mostUnconfirmed, unconfirmed);
            _updates++;
        }

        private void Poll(CallbackPollInput callback)
        {
            if (callback.Frame > _inputFrame)
            {
                _inputFrame = callback.Frame;
                _input = PredictionWorkload.Next(ref _sequence);
            }
            callback.SetInput(new Quantum.Input { Sequence = _input.sequence, X = _input.x, Z = _input.z }, DeterministicInputFlags.Repeatable);
        }

        private void Simulated(CallbackSimulateFinished callback)
        {
            int tick = callback.Frame.Number;
            if (_measuring)
            {
                if (tick > _highestTick) _forward++; else _replayed++;
                if (callback.Frame.IsVerified) _verified++;
                else if (callback.SimulatorContext.TicksPredicted <= 1 && callback.SimulatorContext.HasRolledBackPrediction) _rollbacks++;
            }
            _highestTick = Math.Max(_highestTick, tick);
        }

        private IEnumerable<PredictionPawn> Pawns()
        {
            if (!Running || _runner.Game.Frames.Predicted == null) yield break;
            foreach (var pair in _runner.Game.Frames.Predicted.GetComponentIterator<PredictionPawn>()) yield return pair.Component;
        }

        private IEnumerable<ArenaPawn> Actors()
        {
            if (!Running || _runner.Game.Frames.Predicted == null) yield break;
            foreach (var pair in _runner.Game.Frames.Predicted.GetComponentIterator<ArenaPawn>()) yield return pair.Component;
        }

        public override int ArenaTick => Running && _runner.Game.Frames.Predicted != null ? ArenaSystem.Tick(_runner.Game.Frames.Predicted) : 0;

        public override void ReadArena(ArenaWorld into)
        {
            foreach (var a in Actors())
                into.actors[a.Index] = new ArenaActor { x = a.X, z = a.Z, vx = a.VX, vz = a.VZ, aim = a.Aim, health = a.Health,
                    wait = a.Wait, kills = a.Kills, deaths = a.Deaths, shots = a.Shots };
            int flying = 0;
            foreach (var pair in _runner.Game.Frames.Predicted.GetComponentIterator<ArenaBullet>())
                into.shots[flying++] = new ArenaShot { x = pair.Component.X, z = pair.Component.Z, aim = pair.Component.Aim,
                    life = pair.Component.Life, owner = pair.Component.Owner };
        }

        public override int ReadPlayerSequences(int[] sequences)
        {
            if (!Config.Arena || !Running || _runner.Game.Frames.Predicted == null) return -1;
            int own = -1, n = sequences.Length;
            foreach (var pair in _runner.Game.Frames.Predicted.GetComponentIterator<ArenaPawn>())
            {
                var a = pair.Component;
                if (a.Index < 0 || a.Index >= n) continue;
                sequences[a.Index] = a.LastSequence;
                if (_runner.Session.IsLocalPlayer(a.Player)) own = a.Index;
            }
            return own;
        }

        public override PawnSnapshot[] Snapshot() => Config.Arena ? Actors().Select(a => new PawnSnapshot { index = a.Index,
            owned = _runner.Session.IsLocalPlayer(a.Player), state = new DriveState { x = a.X, z = a.Z, lastSequence = a.LastSequence } }).ToArray() : Pawns().Select(p => new PawnSnapshot {
            index = p.Index, owned = _runner.Session.IsLocalPlayer(p.Player), state = new DriveState { x = p.X, z = p.Z, lastSequence = p.LastSequence,
                appliedInputs = p.AppliedInputs, hash = p.Hash, heldX = p.HeldX, heldZ = p.HeldZ, movedTicks = p.MovedTicks } }).ToArray();

        private long Applied() => Pawns().Sum(p => (long)p.AppliedInputs) + Actors().Sum(a => (long)a.LastSequence);

        public override void BeginWorkCounters()
        {
            _appliedBefore = Applied();
            _forward = _replayed = _verified = _rollbacks = _updates = _mostUnconfirmed = 0;
            _unconfirmed = 0;
            _traffic = _client.RealtimePeer.Stats.ToSnapshot();
            _measuring = true;
        }

        public override string EndWorkCounters()
        {
            _measuring = false;
            var traffic = _client.RealtimePeer.Stats.ToDelta(_traffic);
            int owned = Snapshot().Count(p => p.owned);
            // Counted a tick at a time, as the simulation runs every pawn on each.
            PredictionWorkload.ForwardCalls = (long)_forward * Config.objects;
            PredictionWorkload.ReplayCalls = (long)_replayed * Config.objects;
            PredictionWorkload.OwnedForwardCalls = (long)_forward * owned;
            PredictionWorkload.OwnedReplayCalls = (long)_replayed * owned;
            PredictionWorkload.AppliedInputs = Applied() - _appliedBefore;
            _window = JsonUtility.ToJson(new MatchWindow {
                verifiedTicks = _verified, predictedTicks = _forward, replayedTicks = _replayed, rollbacks = _rollbacks,
                meanUnconfirmedTicks = _updates > 0 ? _unconfirmed / _updates : 0, maxUnconfirmedTicks = _mostUnconfirmed,
                naturalRttMs = _naturalRtt, delayTicks = _runner.Session.LocalInputOffset,
                sentBytes = traffic.BytesOut, receivedBytes = traffic.BytesIn,
                sentDatagrams = traffic.PackagesOut, receivedDatagrams = traffic.PackagesIn });
            return null;
        }

        public override string MatchWindowJson() => _window;
        public override string Describe() => $"Was {_step}; client {_client?.State}, players in the room {_client?.CurrentRoom?.PlayerCount}, own player added {_playerAdded}";
    }
}
