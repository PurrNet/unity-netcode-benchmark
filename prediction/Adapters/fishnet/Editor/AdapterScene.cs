using FishNet.Managing;
using FishNet.Managing.Object;
using FishNet.Object;
using UnityEditor;
using UnityEngine;

namespace PredictionBench.Editor
{
    public static class AdapterScene
    {
        public static PredictionAdapter Create()
        {
            var managerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Benchmark/Prefab/NetworkManager.prefab");
            if (!managerPrefab) throw new System.InvalidOperationException("FishNet manager prefab missing");
            var manager = ((GameObject)PrefabUtility.InstantiatePrefab(managerPrefab)).GetComponent<NetworkManager>();
            var prefab = Predicted<FishNetPredictionPawn>("Pawn");
            var actor = Predicted<FishNetArenaActor>("Actor");
            var world = Predicted<FishNetArenaWorld>("Arena");
            var prefabs = ScriptableObject.CreateInstance<SinglePrefabObjects>();
            foreach (var each in new Component[] { prefab, actor, world }) prefabs.AddObject(each.GetComponent<NetworkObject>());
            AssetDatabase.CreateAsset(prefabs, "Assets/PredictionBench/Generated/Prefabs.asset");
            manager.SpawnablePrefabs = prefabs;
            var adapter = new GameObject("FishNet prediction adapter").AddComponent<FishNetPredictionAdapter>();
            adapter.manager = manager;
            adapter.prefab = prefab;
            adapter.actorPrefab = actor;
            adapter.worldPrefab = world;
            return adapter;
        }

        private static T Predicted<T>(string name) where T : Component
        {
            var pawn = new GameObject(name);
            var networkObject = pawn.AddComponent<NetworkObject>();
            pawn.AddComponent<T>();
            var properties = new SerializedObject(networkObject);
            properties.FindProperty("_enablePrediction").boolValue = true;
#if PREDICTION_OWNED_ONLY
            properties.FindProperty("_enableStateForwarding").boolValue = false;
#else
            properties.FindProperty("_enableStateForwarding").boolValue = true;
#endif
            properties.ApplyModifiedPropertiesWithoutUndo();
            var prefab = PrefabUtility.SaveAsPrefabAsset(pawn, $"Assets/PredictionBench/Generated/{name}.prefab");
            Object.DestroyImmediate(pawn);
            return prefab.GetComponent<T>();
        }
    }
}
