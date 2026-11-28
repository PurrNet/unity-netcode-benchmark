using System.Collections.Generic;
using Fomoxa.Unity;
using PurrNet.NetBench;

namespace StinkySteak.FomoxaBenchmark
{
    public sealed class BenchObserverRule : ObserverRule
    {
        private readonly Dictionary<NetworkObject, long> _keys = new Dictionary<NetworkObject, long>();

        public override bool RebuildsPeriodically => false;

        public void SetKey(NetworkObject networkObject, long key) => _keys[networkObject] = key;

        public bool TryGetKey(NetworkObject networkObject, out long key) => _keys.TryGetValue(networkObject, out key);

        public void RemoveKey(NetworkObject networkObject) => _keys.Remove(networkObject);

        public override bool Observes(NetworkObject networkObject, ulong peerId) =>
            !_keys.TryGetValue(networkObject, out long key) || BenchRegistry.IsVisibleTo(key, (long)peerId);
    }
}
