namespace Quantum
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public static partial class DeterministicSystemSetup
    {
        static partial void AddSystemsUser(ICollection<SystemBase> systems, RuntimeConfig gameConfig, SimulationConfig simulationConfig, SystemsConfig systemsConfig)
        {
            // Nothing in the benchmark's workload collides, navigates or has a transform, so it runs none of the systems for them.
            foreach (var unused in systems.Where(s => s is Core.CullingSystem2D || s is Core.CullingSystem3D ||
                s is Core.PhysicsSystem2D || s is Core.PhysicsSystem3D || s is Core.NavigationSystem).ToArray())
                systems.Remove(unused);
            systems.Add(new PredictionPopulationSystem());
            if (gameConfig.Arena) systems.Add(new ArenaSystem());
            else systems.Add(new PredictionPawnSystem());
        }
    }
}
