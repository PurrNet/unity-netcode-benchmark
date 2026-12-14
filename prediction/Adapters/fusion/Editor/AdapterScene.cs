using Fusion;
using UnityEditor;
using UnityEngine;

namespace PredictionBench.Editor
{
    public static class AdapterScene
    {
        public static PredictionAdapter Create()
        {
            var adapter = new GameObject("Fusion prediction adapter").AddComponent<FusionPredictionAdapter>();
            adapter.prefab = Predicted<FusionPredictionPawn>("Pawn");
            adapter.actorPrefab = Predicted<FusionArenaActor>("Actor");
            adapter.worldPrefab = Predicted<FusionArenaWorld>("Arena");
            return adapter;
        }

        // Fusion's prefab importer registers this asset in the project's prefab table.
        private static T Predicted<T>(string name) where T : Component
        {
            string path = $"Assets/PredictionBench/Generated/{name}.prefab";
            var pawn = new GameObject(name);
            pawn.AddComponent<NetworkObject>();
            pawn.AddComponent<T>();
            new NetworkObjectBaker().Bake(pawn);
            var prefab = PrefabUtility.SaveAsPrefabAsset(pawn, path);
            Object.DestroyImmediate(pawn);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            return prefab.GetComponent<T>();
        }
    }
}
