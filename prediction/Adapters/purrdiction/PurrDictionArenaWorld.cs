using PurrNet.Prediction;

namespace PredictionBench
{
    // Plays the arena's tick once every pilot has its command, in one identity, as PurrDiction's documentation has it for
    // what many share and needs an order ("move the shared mutation into a single identity").
    public class PurrDictionArenaWorld : PredictedIdentity<PurrDictionArenaWorld.State>
    {
        public static PurrDictionArenaActor[] Actors;
        public static PurrDictionArenaPilot[] Pilots;
        public static ArenaWorld Arena; // Scratch: every tick starts from the identities' states
        public static int Owned;

        public struct State : IPredictedData<State> { public int tick; public void Dispose() { } }

        protected override void LateSimulate(ref State state, float delta)
        {
            foreach (var actor in Actors) if (!actor) return; // Not everybody is here yet
            Load(Arena, state.tick);
            Arena.Step();
            state.tick = Arena.tick;
            for (var i = 0; i < Arena.count; i++)
            {
                ref var to = ref Actors[i].currentState;
                to.actor = Arena.actors[i];
                to.shot0 = Arena.shots[i * ArenaRules.Slots];
                to.shot1 = Arena.shots[i * ArenaRules.Slots + 1];
                to.shot2 = Arena.shots[i * ArenaRules.Slots + 2];
            }
            PredictionWorkload.CountArena(Arena, Owned, predictionManager.isReplaying);
        }

        public static void Load(ArenaWorld into, int tick)
        {
            into.tick = tick;
            for (var i = 0; i < into.count; i++)
            {
                ref var from = ref Actors[i].currentState;
                into.actors[i] = from.actor;
                into.shots[i * ArenaRules.Slots] = from.shot0;
                into.shots[i * ArenaRules.Slots + 1] = from.shot1;
                into.shots[i * ArenaRules.Slots + 2] = from.shot2;
                if (i >= into.players) continue;
                into.actors[i].buttons = Pilots[i].currentState.buttons;
                into.actors[i].lastSequence = Pilots[i].currentState.lastSequence;
            }
        }
    }
}
