using Fomoxa.Unity;
using PurrNet.NetBench;
using StinkySteak.NetcodeBenchmark;
using UnityEngine;

namespace StinkySteak.FomoxaBenchmark
{
    public sealed partial class SineMoveYBehaviour : NetworkBehaviour
    {
        [SerializeField] private BehaviourConfig _config;
        private SinMoveYWrapper _wrapper;

        public override void OnStartServer()
        {
            BenchRegistry.Spawned(1);
            _config.ApplyConfig(ref _wrapper);
            _wrapper.NetworkStart(transform);
            BenchmarkTickSystem.Tick += OnTick;
        }

        public override void OnStopServer()
        {
            BenchmarkTickSystem.Tick -= OnTick;
            BenchRegistry.Despawned(1);
        }

        public override void OnStartClient() => BenchRegistry.Spawned(1);

        public override void OnStopClient() => BenchRegistry.Despawned(1);

        private void OnTick(float delta)
        {
            if (!BenchRegistry.MovementEnabled)
            {
                return;
            }

            _wrapper.NetworkUpdate(transform, delta);
        }
    }
}
