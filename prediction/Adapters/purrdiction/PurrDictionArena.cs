using System.Linq;
using PurrNet;
using PurrNet.Prediction;
using UnityEngine;

namespace PredictionBench
{
    // The arena's population (prediction/Arena) for PurrDiction: an actor each, a pilot beside it for the players, and the
    // world that plays them.
    public class PurrDictionArena
    {
        private readonly PredictionConfig _config;
        private readonly GameObject[] _templates;

        public PurrDictionArena(PredictionConfig config, PredictedPrefabs prefabs)
        {
            _config = config;
            _templates = new GameObject[config.objects + 1];
            PurrDictionArenaWorld.Actors = new PurrDictionArenaActor[config.objects];
            PurrDictionArenaWorld.Pilots = new PurrDictionArenaPilot[config.clients];
            PurrDictionArenaWorld.Arena = new ArenaWorld(config.objects, config.clients) { until = config.arenaUntil };
            PurrDictionArenaWorld.Owned = config.role == "server" ? 0 : 1;
            for (var i = 0; i < _templates.Length; i++)
            {
                var template = new GameObject("Arena template " + i);
                template.SetActive(false);
                if (i == config.objects) Predicted<PurrDictionArenaWorld>(template);
                else
                {
                    var actor = Predicted<PurrDictionArenaActor>(template);
                    actor.Index = i;
                    actor.Actors = config.objects;
                    if (i < config.clients) Predicted<PurrDictionArenaPilot>(template);
                }
                _templates[i] = template;
                prefabs.prefabs.Add(new PredictedPrefab { prefab = template, pooled = false });
            }
        }

        private static T Predicted<T>(GameObject template) where T : PredictedIdentity
        {
            var identity = template.AddComponent<T>();
            identity.SetPredictionPolicyOverride(PredictionPolicy.FullPrediction);
            return identity;
        }

        public void Spawn(PredictionManager world, PlayerID[] players)
        {
            for (var i = 0; i < _templates.Length; i++)
                world.hierarchy.Create(_templates[i], Vector3.zero, Quaternion.identity, i < players.Length ? players[i] : (PlayerID?)null);
        }

        private PurrDictionArenaWorld _world;
        private PurrDictionArenaWorld World => _world ? _world : _world = Object.FindFirstObjectByType<PurrDictionArenaWorld>();
        public int Tick => World ? World.currentState.tick : 0;
        public void Read(ArenaWorld into) => PurrDictionArenaWorld.Load(into, Tick);

        public int ReadPlayerSequences(int[] sequences)
        {
            if (PurrDictionArenaWorld.Actors == null || PurrDictionArenaWorld.Actors.Length < sequences.Length) return -1;
            int own = -1;
            for (int i = 0; i < sequences.Length; i++)
            {
                var a = PurrDictionArenaWorld.Actors[i];
                if (!a || !a.predictionManager) return -1;
                sequences[i] = a.currentState.actor.lastSequence;
                if (a.IsOwner()) own = i;
            }
            return own;
        }

        public PawnSnapshot[] Snapshot() => PurrDictionArenaWorld.Actors.Where(a => a && a.predictionManager).Select(a => new PawnSnapshot {
            index = a.Index, owned = a.IsOwner(), state = new DriveState { x = a.currentState.actor.x, z = a.currentState.actor.z,
                lastSequence = a.currentState.actor.lastSequence } }).ToArray();
    }
}
