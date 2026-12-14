using PurrNet.Prediction;

namespace PredictionBench
{
    // What a player's actor has beside a bot's: its player's input.
    public class PurrDictionArenaPilot : PredictedIdentity<PurrDictionArenaPilot.Input, PurrDictionArenaPilot.State>
    {
        private int _sequence;

        public struct Input : IPredictedData { public DriveInput value; public void Dispose() { } }
        public struct State : IPredictedData<State> { public int lastSequence, buttons; public void Dispose() { } }

        protected override void LateAwake() => PurrDictionArenaWorld.Pilots[GetComponent<PurrDictionArenaActor>().Index] = this;

        protected override void GetFinalInput(ref Input input) => input.value = PredictionWorkload.Next(ref _sequence);

        protected override void Simulate(Input input, ref State state, float delta)
        {
            if (PredictionWorkload.Sampling && input.value.sequence > state.lastSequence) PredictionWorkload.AppliedInputs++;
            ArenaRules.Command(ref state.lastSequence, ref state.buttons, input.value.sequence, input.value.x, input.value.z);
        }
    }
}
