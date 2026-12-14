using PurrNet.Prediction;

namespace PredictionBench
{
    // One actor of the arena and the shots it has in flight. PurrDictionArenaWorld plays the tick.
    public class PurrDictionArenaActor : PredictedIdentity<PurrDictionArenaActor.State>
    {
        public int Index, Actors;

        public struct State : IPredictedData<State>
        {
            public ArenaActor actor;
            public ArenaShot shot0, shot1, shot2; // ArenaRules.Slots
            public void Dispose() { }
        }

        protected override State GetInitialState() => new State { actor = ArenaRules.Born(Index, ArenaRules.Side(Actors)) };
        protected override void LateAwake() => PurrDictionArenaWorld.Actors[Index] = this;
        protected override void Destroyed()
        {
            if (PurrDictionArenaWorld.Actors[Index] == this) PurrDictionArenaWorld.Actors[Index] = null;
        }
    }
}
