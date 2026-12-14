using System;
using System.Linq;
using UnityEngine;

namespace PredictionBench
{
    public partial class FrameworkPredictionAdapter
    {
        public override string Solution => "framework-search";

        private FrameworkArenaBody[] _actors = Array.Empty<FrameworkArenaBody>();

        private static int LastSequence(FrameworkArenaBody actor) => actor.GetComponent<FrameworkArenaPilot>().lastSequence;

        private void FindActors()
        {
            if (_actors.Length != Config.objects || _actors.Any(a => !a))
                _actors = FindObjectsByType<FrameworkArenaBody>(FindObjectsSortMode.None);
        }

        public override void ReadArena(ArenaWorld into)
        {
            FindActors();
            foreach (var body in _actors)
            {
                var life = body.GetComponent<FrameworkArenaLife>();
                into.actors[body.index] = new ArenaActor { x = body.x, z = body.z, vx = body.vx, vz = body.vz,
                    aim = body.GetComponent<FrameworkArenaPilot>().aim, health = life.health, wait = life.wait,
                    kills = life.kills, deaths = life.deaths, shots = life.shots };
            }
            var flying = 0;
            foreach (var shot in PurrNet.Simulation.Match.FindAll<FrameworkArenaShot>())
                into.shots[flying++] = new ArenaShot { x = shot.x, z = shot.z, aim = shot.aim, life = shot.life, owner = shot.owner };
        }

        private PawnSnapshot[] ArenaSnapshot()
        {
            FindActors();
            return _actors.Select(a => new PawnSnapshot { index = a.index, owned = a.isOwner, state = new DriveState {
                x = a.x, z = a.z, lastSequence = LastSequence(a) } }).ToArray();
        }

        public static FrameworkArenaBody ActorOf(GameObject prefab) => prefab.GetComponent<FrameworkArenaBody>();

        public static FrameworkArenaBody ActorParts(GameObject actor)
        {
            actor.AddComponent<FrameworkArenaPilot>();
            actor.AddComponent<FrameworkArenaPush>();
            actor.AddComponent<FrameworkArenaLife>();
            return actor.AddComponent<FrameworkArenaBody>();
        }
    }
}
