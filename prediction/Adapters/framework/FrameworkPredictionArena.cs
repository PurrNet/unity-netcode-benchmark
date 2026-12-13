using System.Collections.Generic;
using PurrNet;
using PurrNet.Simulation;
using UnityEngine;

namespace PredictionBench
{
    // Spawns the population once every client said it is here. The server has a place in the match too, and sends
    // nothing, so it owns no pawn.
    public class FrameworkPredictionArena : SimulatedIdentity
    {
        public FrameworkPredictionPawn pawnPrefab;
        public List<PlayerID> ready;
        public bool filled;

        [Command]
        public void Ready(int clients, int objects, [Sender] PlayerID sender = default)
        {
            if (filled || ready.Contains(sender)) return;
            ready.Add(sender);
            if (ready.Count < clients) return;
            filled = true;
            for (var i = 0; i < objects; i++)
            {
                var pawn = Instantiate(pawnPrefab, Vector3.zero, Quaternion.identity);
                pawn.index = i;
                pawn.GiveOwnership(ready[i % ready.Count]);
            }
        }
    }
}
