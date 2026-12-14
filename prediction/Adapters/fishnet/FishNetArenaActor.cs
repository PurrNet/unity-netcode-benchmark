using FishNet.Object.Prediction;
using FishNet.Object.Synchronizing;
using FishNet.Transporting;
using FishNet.Utility.Template;

namespace PredictionBench
{
    // One actor of the arena and the shots it has in flight. FishNetArenaWorld plays the tick, and reconciles after it.
    public class FishNetArenaActor : TickNetworkBehaviour
    {
        public struct InputData : IReplicateData
        {
            public DriveInput input;
            public bool playing; // Always: FishNet stops sending the state of who has no input, and a bot has none
            private uint _tick;
            public void Dispose() { }
            public uint GetTick() => _tick;
            public void SetTick(uint tick) => _tick = tick;
        }

        public struct StateData : IReconcileData
        {
            public ArenaActor actor;
            public ArenaShot shot0, shot1, shot2; // ArenaRules.Slots
            private uint _tick;
            public void Dispose() { }
            public uint GetTick() => _tick;
            public void SetTick(uint tick) => _tick = tick;
        }

        public ArenaActor actor;
        public ArenaShot shot0, shot1, shot2;
        private readonly SyncVar<int> _index = new SyncVar<int>();
        private int _sequence;
        public int Index => _index.Value;
        public void SetIndex(int index) => _index.Value = index;

        public override void OnStartNetwork()
        {
            base.OnStartNetwork();
            actor = ArenaRules.Born(Index, FishNetArenaWorld.Arena.side);
            FishNetArenaWorld.Actors[Index] = this;
        }

        public override void OnStopNetwork()
        {
            base.OnStopNetwork();
            if (FishNetArenaWorld.Actors[Index] == this) FishNetArenaWorld.Actors[Index] = null;
        }

        protected override void TimeManager_OnTick()
            => RunInput(new InputData { playing = true, input = IsOwner ? PredictionWorkload.Next(ref _sequence) : default });

        public override void CreateReconcile() => Restore(new StateData { actor = actor, shot0 = shot0, shot1 = shot1, shot2 = shot2 });

        [Replicate]
        private void RunInput(InputData data, ReplicateState state = ReplicateState.Invalid, Channel channel = Channel.Unreliable)
        {
            if (PredictionWorkload.Sampling && data.input.sequence > actor.lastSequence) PredictionWorkload.AppliedInputs++;
            ArenaRules.Command(ref actor.lastSequence, ref actor.buttons, data.input.sequence, data.input.x, data.input.z);
        }

        [Reconcile]
        private void Restore(StateData state, Channel channel = Channel.Unreliable)
        {
            actor = state.actor;
            shot0 = state.shot0;
            shot1 = state.shot1;
            shot2 = state.shot2;
        }
    }
}
