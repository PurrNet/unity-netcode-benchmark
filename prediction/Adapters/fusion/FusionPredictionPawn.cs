using System;
using System.Collections.Generic;
using System.Linq;
using Fusion;
using Fusion.Photon.Realtime;
using Fusion.Sockets;
using UnityEngine;

namespace PredictionBench
{
    public struct FusionDriveInput : INetworkInput
    {
        public int sequence, x, z;
        public DriveInput ToCommon() => new DriveInput { sequence = sequence, x = x, z = z };
        public static FusionDriveInput From(DriveInput input) => new FusionDriveInput { sequence = input.sequence, x = input.x, z = input.z };
    }
    public struct FusionDriveState : INetworkStruct
    {
        public int x, z, lastSequence, appliedInputs, hash, heldX, heldZ, movedTicks;
        public DriveState ToCommon() => new DriveState { x = x, z = z, lastSequence = lastSequence,
            appliedInputs = appliedInputs, hash = hash, heldX = heldX, heldZ = heldZ, movedTicks = movedTicks };
        public static FusionDriveState From(DriveState state) => new FusionDriveState { x = state.x, z = state.z,
            lastSequence = state.lastSequence, appliedInputs = state.appliedInputs,
            hash = state.hash, heldX = state.heldX, heldZ = state.heldZ, movedTicks = state.movedTicks };
    }
    public class FusionPredictionPawn : NetworkBehaviour
    {
        [Networked] public int Index { get; set; }
        [Networked] public FusionDriveState State { get; set; }
#if !PREDICTION_OWNED_ONLY
        // A client simulates what it has input authority over. This has it predict everyone else's pawns too.
        public override void Spawned()
        {
            if (Object.IsProxy) Runner.SetIsSimulated(Object, true);
        }
#endif
        public override void FixedUpdateNetwork()
        {
            var state = State.ToCommon();
            var input = GetInput(out FusionDriveInput value) ? value.ToCommon() : default;
            PredictionWorkload.Simulate(input, ref state, Index, Runner.IsResimulation, Object.HasInputAuthority);
            State = FusionDriveState.From(state);
        }
    }
}
