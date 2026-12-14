using System.Collections.Generic;
using PurrNet;
using PurrNet.Simulation;
using UnityEngine;

// The match's rate is part of its build: prediction-prepare.py writes --tick-rate here.
[assembly: Settings(title = "PredictionBench", tickRate = 60, maxPlayers = 100)]

namespace PredictionBench
{
    // What this machine's player commands now, written by the adapter's plain C#.
    [Local]
    public struct FrameworkCommand : ISingleton
    {
        public int sequence, x, z;
    }

    // The 12-byte logical command, sampled once a tick on the player's machine.
    public struct FrameworkDriveInput : IInput
    {
        public int sequence, x, z;

        void Sample(in FrameworkCommand command)
        {
            sequence = command.sequence;
            x = command.x;
            z = command.z;
        }
    }

    // PredictionWorkload.Simulate's state and logic, as the simulation's own: every machine runs it for every pawn.
    public class FrameworkPredictionPawn : SimulatedIdentity
    {
        public int index;
        public int x, z, lastSequence, appliedInputs;
        public int hash, heldX, heldZ, movedTicks;

        [Simulate, With(typeof(Owner))]
        void Drive(in FrameworkDriveInput input)
        {
            if (input.sequence > lastSequence)
            {
                heldX = input.x;
                heldZ = input.z;
                lastSequence = input.sequence;
                appliedInputs++;
                hash = hash * 31 + input.sequence * (2 * index + 1);
            }
            if ((heldX | heldZ) == 0) return;
            x += heldX * (1 + index % 31);
            z += heldZ * (1 + index % 37);
            movedTicks++;
        }
    }
}
