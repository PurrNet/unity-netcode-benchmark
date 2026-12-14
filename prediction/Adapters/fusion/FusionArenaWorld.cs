using Fusion;
using UnityEngine;

namespace PredictionBench
{
    // Plays the arena's tick once every actor has its command: Fusion runs FixedUpdateNetwork in Unity's script order.
    [DefaultExecutionOrder(1000)]
    public class FusionArenaWorld : NetworkBehaviour
    {
        public static FusionArenaActor[] Actors;
        public static ArenaWorld Arena; // Scratch: every tick starts from the actors' states
        public static int Owned;

        [Networked] public int ArenaTick { get; set; }

        public override void Spawned()
        {
            if (Object.IsProxy) Runner.SetIsSimulated(Object, true);
        }

        public override void FixedUpdateNetwork()
        {
            foreach (var actor in Actors) if (!actor) return; // Not everybody is here yet
            Load(Arena);
            Arena.Step();
            ArenaTick = Arena.tick;
            for (var i = 0; i < Arena.count; i++)
            {
                ref var to = ref Actors[i].State;
                to.actor = FusionActorState.From(Arena.actors[i]);
                to.shot0 = FusionShotState.From(Arena.shots[i * ArenaRules.Slots]);
                to.shot1 = FusionShotState.From(Arena.shots[i * ArenaRules.Slots + 1]);
                to.shot2 = FusionShotState.From(Arena.shots[i * ArenaRules.Slots + 2]);
            }
            PredictionWorkload.CountArena(Arena, Owned, Runner.IsResimulation);
        }

        public void Load(ArenaWorld into)
        {
            into.tick = ArenaTick;
            for (var i = 0; i < into.count; i++)
            {
                ref var from = ref Actors[i].State;
                into.actors[i] = from.actor.ToCommon();
                into.shots[i * ArenaRules.Slots] = from.shot0.ToCommon();
                into.shots[i * ArenaRules.Slots + 1] = from.shot1.ToCommon();
                into.shots[i * ArenaRules.Slots + 2] = from.shot2.ToCommon();
            }
        }
    }
}
