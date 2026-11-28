using System;
using Fomoxa.Networking.Sessions;
using Fomoxa.Unity;
using UnityEngine;

namespace StinkySteak.FomoxaBenchmark
{
    public sealed class BenchmarkTickSystem : MonoBehaviour
    {
        public static event Action<float> Tick;

        private NetworkManager _networkManager;

        private void Awake()
        {
            _networkManager = GetComponent<NetworkManager>();
            _networkManager.TimeManager.OnTick += OnNetworkTick;
        }

        private void OnDestroy()
        {
            if (_networkManager != null && _networkManager.TimeManager != null)
            {
                _networkManager.TimeManager.OnTick -= OnNetworkTick;
            }

            Tick = null;
        }

        private void OnNetworkTick()
        {
            if (_networkManager.ServerManager.State == ServerState.Started)
            {
                Tick?.Invoke((float)_networkManager.TimeManager.TickDelta);
            }
        }
    }
}
