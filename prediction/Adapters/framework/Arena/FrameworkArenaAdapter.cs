using System;
using System.Linq;
using UnityEngine;

namespace PredictionBench
{
    public partial class FrameworkPredictionAdapter
    {
        public override string Solution => "framework";

        private FrameworkArenaActor[] _actors = Array.Empty<FrameworkArenaActor>();

        private static int LastSequence(FrameworkArenaActor actor) => actor.actor.lastSequence;

        private void FindActors()
        {
            if (_actors.Length != Config.objects || _actors.Any(a => !a))
                _actors = FindObjectsByType<FrameworkArenaActor>(FindObjectsSortMode.None);
        }

        public override void ReadArena(ArenaWorld into)
        {
            FindActors();
            foreach (var actor in _actors)
            {
                into.actors[actor.index] = actor.actor;
                into.shots[actor.index * ArenaRules.Slots] = actor.shot0;
                into.shots[actor.index * ArenaRules.Slots + 1] = actor.shot1;
                into.shots[actor.index * ArenaRules.Slots + 2] = actor.shot2;
            }
        }

        private PawnSnapshot[] ArenaSnapshot()
        {
            FindActors();
            return _actors.Select(a => new PawnSnapshot { index = a.index, owned = a.isOwner, state = new DriveState {
                x = a.actor.x, z = a.actor.z, lastSequence = LastSequence(a) } }).ToArray();
        }

        public static FrameworkArenaActor ActorOf(GameObject prefab) => prefab.GetComponent<FrameworkArenaActor>();

        public static FrameworkArenaActor ActorParts(GameObject actor) => actor.AddComponent<FrameworkArenaActor>();
    }
}
