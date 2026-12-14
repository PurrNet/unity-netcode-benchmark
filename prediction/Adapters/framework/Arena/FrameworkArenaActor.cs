using PurrNet.Simulation;

namespace PredictionBench
{
    // One of the arena's actors, with its shots: what FishNet, Fusion and PurrDiction keep of one too.
    public class FrameworkArenaActor : SimulatedIdentity
    {
        public int index;
        public ArenaActor actor;
        public ArenaShot shot0, shot1, shot2; // ArenaRules.Slots

        [On<Events.EarlySpawned>]
        void OnEarlySpawned() => actor = ArenaRules.Born(index, FrameworkArena.Side);
    }
}
