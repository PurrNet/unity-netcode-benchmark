using System;
using System.Diagnostics;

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
        // The arena (prediction/Arena) is played with the same command: `x` has the way pressed, `z` the trigger.
        public const string HeldInput = "held-input-v3", ArenaGame = "arena-v1";
        public static bool Arena;
        public static int Player; // Whose script of the arena this machine presses
        public static long ForwardCalls, ReplayCalls, AppliedInputs, Corrections;
        public static long OwnedForwardCalls, OwnedReplayCalls;
        public static long CorrectionDistance;
        private const int InputRingSize = 2048;
        private const int InputRingMask = InputRingSize - 1;
        private static readonly int[] InputSubmittedSeq = new int[InputRingSize];
        private static readonly long[] InputSubmittedTick = new long[InputRingSize];

        public static bool TryGetInputTimestamp(int sequence, out long timestamp)
        {
            int slot = sequence & InputRingMask;
            if (InputSubmittedSeq[slot] == sequence)
            {
                timestamp = InputSubmittedTick[slot];
                return timestamp > 0;
            }
            timestamp = 0;
            return false;
        }

        public static DriveInput Next(ref int sequence)
        {
            if (Running) sequence++;
            if (sequence == 0) return default;
            if (Sampling && Running)
            {
                int slot = sequence & InputRingMask;
                InputSubmittedSeq[slot] = sequence;
                InputSubmittedTick[slot] = Stopwatch.GetTimestamp();
            }
            // Once input generation stopped, every tick sends the same last command, which lets go.
            if (!Running) return new DriveInput { sequence = sequence + 1, z = Arena ? ArenaRules.Stop >> 4 : 0 };
            if (Arena)
            {
                int buttons = ArenaRules.Scripted(Player, sequence);
                return new DriveInput { sequence = sequence, x = buttons & 15, z = buttons >> 4 };
            }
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

        // A tick of the whole arena, for the solutions that run it in one go.
        public static void CountArena(ArenaWorld world, int owned, bool replay)
        {
            if (!Sampling) return;
            if (replay) { ReplayCalls += world.count; OwnedReplayCalls += owned; }
            else { ForwardCalls += world.count; OwnedForwardCalls += owned; }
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
            Array.Clear(InputSubmittedSeq, 0, InputSubmittedSeq.Length);
            Array.Clear(InputSubmittedTick, 0, InputSubmittedTick.Length);
            Sampling = true;
        }
    }
}
