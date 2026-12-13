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
    public class FishNetPredictionPawn : TickNetworkBehaviour
    {
        public struct InputData : IReplicateData
        {
            public DriveInput input;
            private uint _tick;
            public void Dispose() { }
            public uint GetTick() => _tick;
            public void SetTick(uint tick) => _tick = tick;
        }
        public struct StateData : IReconcileData
        {
            public DriveState state;
            private uint _tick;
            public void Dispose() { }
            public uint GetTick() => _tick;
            public void SetTick(uint tick) => _tick = tick;
        }
        private readonly SyncVar<int> _index = new SyncVar<int>();
        private DriveState _state;
        private int _sequence;
        public int Index => _index.Value;
#if PREDICTION_OWNED_ONLY
        // Without state forwarding nothing is sent of a pawn to those who don't own it, so they get its state here.
        // Not a SyncVar: FishNet 4 writes each change reliably even where the SyncVar is unreliable (SyncBase.ResetDirty), and
        // at 1,000 objects with a round trip a reliable channel's window falls seconds behind the match.
        private DriveState _received;
        public DriveState State => IsServerStarted || IsOwner ? _state : _received;
        [ObserversRpc(ExcludeOwner = true)]
        private void SendToOthers(DriveState state, Channel channel = Channel.Unreliable)
        {
            // Datagrams can arrive out of order, and neither count ever goes back.
            if (state.lastSequence < _received.lastSequence || state.movedTicks < _received.movedTicks) return;
            _received = state;
        }
#else
        public DriveState State => _state;
#endif
        public void SetIndex(int index) => _index.Value = index;
        protected override void TimeManager_OnTick()
        {
            var input = IsOwner ? PredictionWorkload.Next(ref _sequence) : default;
            RunInput(new InputData { input = input });
        }
        protected override void TimeManager_OnPostTick()
        {
            CreateReconcile();
#if PREDICTION_OWNED_ONLY
            if (IsServerStarted) SendToOthers(_state);
#endif
        }
        public override void CreateReconcile() => Restore(new StateData { state = _state });
        [Replicate]
        private void RunInput(InputData input, ReplicateState state = ReplicateState.Invalid, Channel channel = Channel.Unreliable)
            => PredictionWorkload.Simulate(input.input, ref _state, Index, state.ContainsReplayed(), IsOwner);
        [Reconcile]
        private void Restore(StateData state, Channel channel = Channel.Unreliable)
        {
            PredictionWorkload.Correction(_state, state.state);
            _state = state.state;
        }
    }
}
