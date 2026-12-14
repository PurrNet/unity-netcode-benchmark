using PurrNet.Simulation;

namespace PredictionBench
{
    public class FrameworkArenaBody : SimulatedIdentity
    {
        public int index;
        public int x, z, vx, vz;
        public int tile; // The one it stands on, which those near it are found by; -1 while it is dead
    }
}
