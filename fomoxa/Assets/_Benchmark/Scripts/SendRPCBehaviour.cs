using Fomoxa.Networking;
using Fomoxa.Unity;
using PurrNet.NetBench;
using StinkySteak.FomoxaBenchmark;
using TMPro;
using UnityEngine;

public sealed partial class SendRPCBehaviour : NetworkBehaviour
{
    [SerializeField] private TMP_Text _text;

    [NetworkState] private float _syncA;
    [NetworkState] private float _syncB;
    [NetworkState] private float _syncC;
    [NetworkState] private Vector3 _syncD;

    private int _seq;
    private double _inputAcc;
    private bool _onServer;
    private bool _onClient;
    private SyncStateObserver _syncObserver;

    private bool IsClientOnly => _onClient && !_onServer;

    public override void OnStartServer()
    {
        _onServer = true;
        BenchRegistry.Spawned(4);
        _seq = Random.Range(0, 4);
        BenchmarkTickSystem.Tick += OnTick;
    }

    public override void OnStopServer()
    {
        BenchmarkTickSystem.Tick -= OnTick;
        BenchRegistry.RecordFinalState(_syncA, _syncB, _syncC, _syncD);
        BenchRegistry.Despawned(4);
        _onServer = false;
    }

    public override void OnStartClient()
    {
        _onClient = true;
        _syncObserver = default;
        BenchRegistry.Spawned(4);
    }

    public override void OnStopClient()
    {
        BenchRegistry.RecordFinalState(_syncA, _syncB, _syncC, _syncD);
        BenchRegistry.Despawned(4);
        _onClient = false;
    }

    private void LateUpdate()
    {
        if (!IsClientOnly || BenchRegistry.Mode != BenchMode.SyncVars)
        {
            return;
        }

        _syncObserver.Observe(_syncA, _syncB, _syncC, _syncD, Time.unscaledTimeAsDouble);
    }

    private void Update()
    {
        if (!IsClientOnly || BenchRegistry.Mode != BenchMode.ClientInput)
        {
            return;
        }

        for (int ticks = BenchRegistry.AdvanceTicks(ref _inputAcc, Time.unscaledDeltaTime, BenchRegistry.TickInterval); ticks > 0; ticks--)
        {
            SendServerInputServerRpc(Random.insideUnitSphere, Time.time);
        }
    }

    private void OnTick(float delta)
    {
        if (!BenchRegistry.WorkloadEnabled)
        {
            return;
        }

        switch (BenchRegistry.Mode)
        {
            case BenchMode.Broadcast:
                BenchRegistry.RpcsSent++;
                float value = Random.Range(-10000f, 10000f);
                SendSomeDataObserversRpc(value);
                _text.SetText(value.ToString());
                break;
            case BenchMode.SyncVars:
                MutateSyncVar();
                break;
        }
    }

    private void MutateSyncVar()
    {
        BenchRegistry.SyncMutations++;
        switch (_seq++ & 3)
        {
            case 0: _syncA = Random.Range(-10000f, 10000f); break;
            case 1: _syncB = Random.Range(0f, 100f); break;
            case 2: _syncC = Random.value; break;
            default: _syncD = Random.insideUnitSphere * 100f; break;
        }
    }

    [ClientRpc]
    private void SomeData(float data)
    {
        if (!_onServer)
        {
            BenchRegistry.RpcsReceived++;
        }

        _text.SetText(data.ToString());
    }

    [ServerRpc(RequireOwnership = false)]
    private void ServerInput(Vector3 direction, float clientTime)
    {
        BenchRegistry.ServerInputsReceived++;
    }
}
