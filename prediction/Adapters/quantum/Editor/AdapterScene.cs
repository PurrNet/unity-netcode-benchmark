using Quantum;
using UnityEngine;

namespace PredictionBench.Editor
{
    public static class AdapterScene
    {
        public static PredictionAdapter Create()
        {
            var adapter = new GameObject("Quantum prediction adapter").AddComponent<QuantumPredictionAdapter>();
            // Quantum's own pacing of rollbacks, at its default, as its StartUI prefab has it.
            adapter.gameObject.AddComponent<QuantumRunnerRollbackPolicy>();
            return adapter;
        }
    }
}
