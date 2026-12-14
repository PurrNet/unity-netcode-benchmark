using FishNet.Object.Prediction;
using FishNet.Transporting;
using FishNet.Utility.Template;

namespace PredictionBench
{
    // Plays the arena's tick once every actor ran its replicate, where FishNet simulates physics: after a tick, and after
    // each tick it replays. Everybody reconciles once the tick is played.
    public class FishNetArenaWorld : TickNetworkBehaviour
    {
        public static FishNetArenaActor[] Actors;
        public static ArenaWorld Arena; // Scratch: every tick starts from the actors' states
        public static int Owned;

        public struct InputData : IReplicateData
        {
            public bool playing; // Always, as an actor's
            private uint _tick;
            public void Dispose() { }
            public uint GetTick() => _tick;
            public void SetTick(uint tick) => _tick = tick;
        }

        public struct StateData : IReconcileData
        {
            public int arenaTick;
            private uint _tick;
            public void Dispose() { }
            public uint GetTick() => _tick;
            public void SetTick(uint tick) => _tick = tick;
        }

        public int arenaTick;

        public override void OnStartNetwork()
        {
            base.OnStartNetwork();
            PredictionManager.OnPostReplicateReplay += Replayed;
        }

        public override void OnStopNetwork()
        {
            base.OnStopNetwork();
            PredictionManager.OnPostReplicateReplay -= Replayed;
        }

        protected override void TimeManager_OnTick() => Run(new InputData { playing = true });

        protected override void TimeManager_OnPostTick()
        {
            Step(false);
            foreach (var actor in Actors) if (actor) actor.CreateReconcile();
            CreateReconcile();
        }

        private void Replayed(uint clientTick, uint serverTick) => Step(true);

        private void Step(bool replay)
        {
            foreach (var actor in Actors) if (!actor) return; // Not everybody is here yet
            Load(Arena);
            Arena.Step();
            arenaTick = Arena.tick;
            for (var i = 0; i < Arena.count; i++)
            {
                var to = Actors[i];
                to.actor = Arena.actors[i];
                to.shot0 = Arena.shots[i * ArenaRules.Slots];
                to.shot1 = Arena.shots[i * ArenaRules.Slots + 1];
                to.shot2 = Arena.shots[i * ArenaRules.Slots + 2];
            }
            PredictionWorkload.CountArena(Arena, Owned, replay);
        }

        public void Load(ArenaWorld into)
        {
            into.tick = arenaTick;
            for (var i = 0; i < into.count; i++)
            {
                var from = Actors[i];
                into.actors[i] = from.actor;
                into.shots[i * ArenaRules.Slots] = from.shot0;
                into.shots[i * ArenaRules.Slots + 1] = from.shot1;
                into.shots[i * ArenaRules.Slots + 2] = from.shot2;
            }
        }

        public override void CreateReconcile() => Restore(new StateData { arenaTick = arenaTick });

        [Replicate]
        private void Run(InputData input, ReplicateState state = ReplicateState.Invalid, Channel channel = Channel.Unreliable) { }

        [Reconcile]
        private void Restore(StateData state, Channel channel = Channel.Unreliable) => arenaTick = state.arenaTick;
    }
}
