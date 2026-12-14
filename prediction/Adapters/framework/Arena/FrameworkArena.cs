using System.Collections.Generic;
using PurrNet;
using PurrNet.Simulation;
using UnityEngine;

namespace PredictionBench
{
    // The arena's match (prediction/Arena): who is in it, and which tick it is at. Its ticks are in FrameworkArenaTick.cs.
    public partial class FrameworkArena : SimulatedIdentity
    {
        public static int Tick, Actors, Players, Side;
        public static int Until;      // Scripted: the tick to stop at, with the players' buttons from a script. 0: played
        public static bool Running;   // This tick counts: everybody is there, and the players aren't done

        public FrameworkArenaBody actorPrefab;
        public List<PlayerID> ready;

        // Fills the arena once every client said it is here. The server has a place in the match too, and sends
        // nothing, so it plays no actor.
        [Command]
        public void Ready(int clients, int actors, int until, [Sender] PlayerID sender = default)
        {
            if (Actors > 0 || ready.Contains(sender)) return;
            ready.Add(sender);
            if (ready.Count < clients) return;
            Actors = actors;
            Players = clients;
            Until = until;
            Side = ArenaRules.Side(actors);
            for (var i = 0; i < actors; i++)
            {
                var born = ArenaRules.Born(i, Side);
                var actor = Instantiate(actorPrefab, Vector3.zero, Quaternion.identity);
                actor.index = i;
                actor.x = born.x;
                actor.z = born.z;
                actor.tile = ArenaRules.TileOf(born.x, born.z, Side);
                actor.GetComponent<FrameworkArenaLife>().health = born.health;
                actor.GetComponent<FrameworkArenaLife>().wait = born.wait;
                actor.GetComponent<FrameworkArenaPilot>().aim = born.aim;
                if (i < clients) actor.GiveOwnership(ready[i]);
            }
        }
    }
}
