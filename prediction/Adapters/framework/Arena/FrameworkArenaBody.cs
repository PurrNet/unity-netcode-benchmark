using PurrNet.Simulation;

namespace PredictionBench
{
    public class FrameworkArenaBody : SimulatedIdentity
    {
        public int index;
        public int x, z, vx, vz;
        public int tile; // The one it stands on, which those near it are found by; -1 while it is dead

        [On<Events.EarlySpawned>]
        void OnEarlySpawned()
        {
            var born = ArenaRules.Born(index, FrameworkArena.Side);
            x = born.x;
            z = born.z;
            tile = ArenaRules.TileOf(x, z, FrameworkArena.Side);
            var life = GetComponent<FrameworkArenaLife>();
            life.health = born.health;
            life.wait = born.wait;
            GetComponent<FrameworkArenaPilot>().aim = born.aim;
        }
    }
}
