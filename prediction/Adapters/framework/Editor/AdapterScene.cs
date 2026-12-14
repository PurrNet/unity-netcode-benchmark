using System.IO;
using PurrNet;
using UnityEditor;
using UnityEngine;

namespace PredictionBench.Editor
{
    public static class AdapterScene
    {
        private const string PawnPath = "Assets/PredictionBench/Generated/FrameworkPawn.prefab";
        private const string ActorPath = "Assets/PredictionBench/Generated/FrameworkActor.prefab";

        public static PredictionAdapter Create()
        {
            var managerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Benchmark/Prefabs/NetworkManager.prefab");
            if (!managerPrefab) throw new System.InvalidOperationException("PurrNet manager prefab missing");
            var manager = ((GameObject)PrefabUtility.InstantiatePrefab(managerPrefab)).GetComponent<NetworkManager>();
            var settings = new SerializedObject(manager);
            settings.FindProperty("_networkPrefabs").objectReferenceValue = null;
            settings.ApplyModifiedPropertiesWithoutUndo();

            Directory.CreateDirectory(Path.GetDirectoryName(PawnPath));
            var template = new GameObject("FrameworkPawn");
            template.AddComponent<FrameworkPredictionPawn>();
            var pawn = PrefabUtility.SaveAsPrefabAsset(template, PawnPath);
            Object.DestroyImmediate(template);

            var arena = new GameObject("Framework arena").AddComponent<FrameworkPredictionArena>();
            arena.pawnPrefab = pawn.GetComponent<FrameworkPredictionPawn>();
            var actor = new GameObject("FrameworkActor");
            actor.AddComponent<FrameworkArenaBody>();
            actor.AddComponent<FrameworkArenaPilot>();
            actor.AddComponent<FrameworkArenaPush>();
            actor.AddComponent<FrameworkArenaLife>();
            var shooter = new GameObject("Framework shooter").AddComponent<FrameworkArena>();
            shooter.actorPrefab = PrefabUtility.SaveAsPrefabAsset(actor, ActorPath).GetComponent<FrameworkArenaBody>();
            Object.DestroyImmediate(actor);
            var adapter = new GameObject("Framework prediction adapter").AddComponent<FrameworkPredictionAdapter>();
            adapter.manager = manager;
            adapter.arena = arena;
            adapter.shooter = shooter;
            return adapter;
        }
    }
}
