using System.Collections.Generic;
using Fomoxa.Networking.Sessions;
using Fomoxa.Unity;
using PurrNet.NetBench;
using StinkySteak.NetcodeBenchmark;
using UnityEngine;

namespace StinkySteak.FomoxaBenchmark
{
    public sealed class GUIGame : BaseGUIGame, IBenchAdapter
    {
        [SerializeField] private NetworkManager _networkManagerPrefab;

        private readonly List<NetworkObject> _spawned = new List<NetworkObject>();
        private GameObject _pendingParent;
        private NetworkManager _networkManager;
        private BenchObserverRule _visibilityRule;
        private long _nextKey;
        private string _host = "127.0.0.1";
        private ushort _port = 7777;

        protected override void Initialize()
        {
            base.Initialize();
            _visibilityRule = ScriptableObject.CreateInstance<BenchObserverRule>();
            _pendingParent = new GameObject("Fomoxa NetworkManager (inactive until configured)");
            _pendingParent.SetActive(false);
            _networkManager = Instantiate(_networkManagerPrefab, _pendingParent.transform);
        }

        protected override void StartClient()
        {
            Activate();
            _networkManager.ClientManager.StartConnection(_host, _port);
        }

        protected override void StartServer()
        {
            Activate();
            _networkManager.ServerManager.StartConnection(_port);
        }

        protected override void StressTest(StressTestEssential stressTest)
        {
            for (int i = 0; i < stressTest.SpawnCount; i++)
            {
                Spawn(stressTest.Prefab);
            }
        }

        protected override void UpdateNetworkStats()
        {
            if (_networkManager == null || _pendingParent != null)
            {
                return;
            }

            if (IsServerListening)
            {
                _textLatency.SetText("Latency: 0ms (Server)");
                return;
            }

            _textLatency.SetText("Latency: {0}ms", (float)ClientRttMs);
        }

        public string NetcodeName => "fomoxa";

        public int TickRate => _networkManager != null && _networkManager.TimeManager != null ? _networkManager.TimeManager.TickRate : 0;

        public string[] ProfilerMarkerPrefixes => new[] { "Fomoxa" };

        public void Configure(BenchConnectOptions options)
        {
            if (options.tickRate > 0 && _pendingParent != null)
            {
                JsonUtility.FromJsonOverwrite("{\"tickRate\":" + options.tickRate + "}", _networkManager);
            }

            _host = options.host;
            _port = options.port;
            Activate();
        }

        public void StartBenchServer() => StartServer();

        public void StartBenchClient() => StartClient();

        public void RestartBenchClient()
        {
            _networkManager.ClientManager.StopConnection();
            _networkManager.ClientManager.StartConnection(_host, _port);
        }

        public bool IsServerListening => _networkManager != null && _networkManager.ServerManager != null && _networkManager.ServerManager.State == ServerState.Started;

        public bool IsClientConnected => _networkManager != null && _networkManager.ClientManager != null && _networkManager.ClientManager.State == ConnectionState.Started;

        public int ConnectedClientCount => _networkManager != null && _networkManager.ServerManager != null ? _networkManager.ServerManager.StartedPeers.Count : 0;

        public double ClientRttMs => _networkManager != null && _networkManager.ClientManager != null ? _networkManager.ClientManager.Rtt.TotalMilliseconds : 0;

        public bool SupportsVisibility => true;

        public int SpawnTest(int test, int count)
        {
            GameObject prefab = GetTestPrefab(test);
            if (prefab == null)
            {
                return 0;
            }

            if (BenchRegistry.VisibleOneIn > 1)
            {
                _networkManager.ServerManager.ObserverRule = _visibilityRule;
            }

            for (int i = 0; i < count; i++)
            {
                Spawn(prefab);
            }

            return count;
        }

        public void RerollVisibility(int index)
        {
            if ((uint)index >= (uint)_spawned.Count || _spawned[index] == null)
            {
                return;
            }

            NetworkObject spawned = _spawned[index];
            if (_visibilityRule.TryGetKey(spawned, out long key))
            {
                BenchRegistry.RerollVisibility(key);
                _networkManager.ServerManager.RebuildObservers(spawned);
            }
        }

        public void DespawnOldest(int count)
        {
            int despawned = Mathf.Min(count, _spawned.Count);
            for (int i = 0; i < despawned; i++)
            {
                Despawn(_spawned[i]);
            }

            _spawned.RemoveRange(0, despawned);
        }

        public void DespawnAll()
        {
            for (int i = 0; i < _spawned.Count; i++)
            {
                Despawn(_spawned[i]);
            }

            _spawned.Clear();
            if (ReferenceEquals(_networkManager.ServerManager.ObserverRule, _visibilityRule))
            {
                _networkManager.ServerManager.ObserverRule = null;
            }
        }

        public void ShutdownBench()
        {
            if (_networkManager == null || _pendingParent != null)
            {
                return;
            }

            _networkManager.ClientManager.StopConnection();
            _networkManager.ServerManager.StopConnection();
        }

        private void Activate()
        {
            if (_pendingParent == null)
            {
                return;
            }

            _networkManager.transform.SetParent(null, false);
            Destroy(_pendingParent);
            _pendingParent = null;
            _networkManager.gameObject.AddComponent<BenchmarkTickSystem>();
        }

        private void Spawn(GameObject prefab)
        {
            NetworkObject instance = Instantiate(prefab, Random.insideUnitSphere * 10, Quaternion.identity).GetComponent<NetworkObject>();
            _visibilityRule.SetKey(instance, ++_nextKey);
            _networkManager.ServerManager.Spawn(instance);
            _spawned.Add(instance);
        }

        private void Despawn(NetworkObject spawned)
        {
            if (spawned != null)
            {
                _visibilityRule.RemoveKey(spawned);
                _networkManager.ServerManager.Despawn(spawned);
            }
        }

        private GameObject GetTestPrefab(int test)
        {
            switch (test)
            {
                case 1: return _test_1.Prefab;
                case 2: return _test_2.Prefab;
                case 3: return _test_3.Prefab;
                case 4: return _test_4.Prefab;
                default: return null;
            }
        }
    }
}
