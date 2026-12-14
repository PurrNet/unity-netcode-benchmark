using PurrNet.Simulation;

namespace PredictionBench
{
    public class FrameworkArenaPilot : SimulatedIdentity
    {
        public int buttons; // Held since the last command or thought
        public int aim;     // The way it last went, as buttons
        public int lastSequence;
    }
}
