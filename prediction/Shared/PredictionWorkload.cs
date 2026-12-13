using System;

namespace PredictionBench
{
    // Identical game logic and logical payload on every adapter; no Unity physics or allocations.
    [Serializable]
    public struct DriveInput
    {
        public int sequence, x, z;
    }

    [Serializable]
    public struct DriveState
    {
        public int x, z, lastSequence, appliedInputs;
        public int hash, heldX, heldZ, movedTicks;
    }

    public static class PredictionWorkload
    {
        public static bool Running;
        public static bool Sampling;
        public static long ForwardCalls, ReplayCalls, AppliedInputs, Corrections;
        public static long OwnedForwardCalls, OwnedReplayCalls;
        public static long CorrectionDistance;

        public static DriveInput Next(ref int sequence)
        {
            if (Running) sequence++;
            if (sequence == 0) return default;
            // Once input generation stopped, every tick sends the same last command, which lets go.
            if (!Running) return new DriveInput { sequence = sequence + 1 };
            return new DriveInput { sequence = sequence,
                x = (sequence / 12 & 1) == 0 ? 1 : -1,
                z = (sequence / 19 & 1) == 0 ? 1 : -1 };
        }

        public static void Simulate(DriveInput input, ref DriveState state, int index, bool replay, bool owned)
        {
            if (Sampling)
            {
                if (replay) ReplayCalls++; else ForwardCalls++;
                if (owned) { if (replay) OwnedReplayCalls++; else OwnedForwardCalls++; }
            }
            unchecked
            {
                // A command counts once. Held in the state, it goes on moving the pawn on every tick after, so a
                // machine that has no newer command predicts the same motion whatever its netcode does about
                // missing inputs, and predicting another player's pawn changes what is seen.
                if (input.sequence > state.lastSequence)
                {
                    state.heldX = input.x;
                    state.heldZ = input.z;
                    state.lastSequence = input.sequence;
                    state.appliedInputs++;
                    state.hash = state.hash * 31 + input.sequence * (2 * index + 1);
                    if (Sampling) AppliedInputs++;
                }
                if ((state.heldX | state.heldZ) == 0) return;
                // Each pawn has a speed of its own. One player's pawns would be copies of each other without it, which
                // compression sends for nothing and no game has.
                state.x += state.heldX * (1 + index % 31);
                state.z += state.heldZ * (1 + index % 37);
                state.movedTicks++;
            }
        }

        public static void Correction(DriveState before, DriveState after)
        {
            // A restore can rewind time without representing a misprediction. These are
            // restore deltas, deliberately not advertised as visible correction error.
            if (!Sampling) return;
            Corrections++;
            CorrectionDistance += Math.Abs((long)before.x - after.x) + Math.Abs((long)before.z - after.z);
        }

        public static void Begin()
        {
            ForwardCalls = ReplayCalls = AppliedInputs = Corrections = CorrectionDistance = 0;
            OwnedForwardCalls = OwnedReplayCalls = 0;
            Sampling = true;
        }
    }
}
