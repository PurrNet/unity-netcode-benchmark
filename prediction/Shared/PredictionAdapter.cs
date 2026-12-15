using System;
using UnityEngine;

namespace PredictionBench
{
    [Serializable]
    public class PredictionConfig
    {
        public string role, peer, coordinator, serverHost, session, region;
        public int clients, objects, tickRate, port;
        public float seconds, warmupSeconds;
        public bool detailedDiagnostics;
        // For a solution whose players meet in a cloud, where the harness can't put a link of its own.
        public float cloudRttMs = -1, cloudLossPercent;
        public string workload;
        public int arenaUntil; // The arena's tick to stop at, its players on a script that every solution plays alike. 0: played
        public bool Arena => workload == PredictionWorkload.ArenaGame;
    }

    [Serializable]
    public struct PawnSnapshot
    {
        public int index;
        public bool owned;
        public DriveState state;
    }

    public abstract class PredictionAdapter : MonoBehaviour
    {
        public PredictionConfig Config { get; private set; }
        public abstract string Solution { get; }
        public abstract string PredictionScope { get; }
        public abstract string ReplayDefinition { get; }
        public virtual bool RestoresAvailable => false;
        // No server of the solution runs the game, so the harness's server peer only watches the match for reference.
        public virtual bool ServerIsObserver => false;
        public abstract bool Connected { get; }
        public abstract int ConnectedClients { get; }
        public abstract int ActualTickRate { get; }
        public abstract double RttMs { get; }
        // The newest single round trip, for measuring how far away the players meet.
        public virtual double LatestRttMs => RttMs;
        // Whether its players reach the server themselves, though a cloud brought them together.
        public virtual bool ReachesServerDirectly => false;
        public virtual string[] Markers => Array.Empty<string>();
        public bool Server => Config.role == "server";
        public void Initialize(PredictionConfig config) { Config = config; Connect(); }
        protected abstract void Connect();
        public abstract void Spawn();
        public abstract PawnSnapshot[] Snapshot();
        // The arena as this peer has it: its tick, and all of it put in `into`.
        public virtual int ArenaTick => 0;
        public virtual void ReadArena(ArenaWorld into) => throw new NotSupportedException(Solution + " doesn't play the arena");
        // Zero-allocation read of each player actor's visible lastSequence (indices 0..clients-1); returns this peer's own index or -1.
        public virtual int ReadPlayerSequences(int[] sequences) => -1;
        public virtual void BeginWorkCounters() { }
        public virtual string EndWorkCounters() => null;
        public virtual void BeginDiagnostics() { }
        public virtual string EndDiagnostics() => "{}";
        public virtual string MemoryDiagnostics() => null;
        public virtual string MatchWindowJson() => null;
        // What a start that timed out was waiting on, for its error.
        public virtual string Describe() => "";
    }
}
