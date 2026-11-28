using System.IO;
using Fomoxa.Networking;
using Fomoxa.Unity;
using Fomoxa.Unity.Editor;
using UnityEditor;
using UnityEngine;

namespace StinkySteak.FomoxaBenchmark.Editor
{
    public static class FomoxaBenchSetup
    {
        private const string Root = "Assets/_Benchmark";
        private const string NetworkFolder = Root + "/Network";
        private const string ModelsFolder = NetworkFolder + "/Models";
        private const string GeneratedFolder = NetworkFolder + "/Generated";
        private const int TickRate = 20;

        private static readonly string[] MovingPrefabs = { "SphereMoveY", "SphereMoveAllAxis", "SphereMoveWander" };

        [MenuItem("Benchmark/Fomoxa/Set Up Prefabs")]
        public static void Run()
        {
            Directory.CreateDirectory(ModelsFolder);
            Directory.CreateDirectory(GeneratedFolder);
            AssetDatabase.Refresh();
            CreateSettings();

            var prefabs = new NetworkObject[MovingPrefabs.Length + 1];
            for (int i = 0; i < MovingPrefabs.Length; i++)
            {
                prefabs[i] = ReplaceComponents(MovingPrefabs[i], true);
            }

            prefabs[MovingPrefabs.Length] = ReplaceComponents("SendRPCs", false);
            NetworkManager manager = ReplaceNetworkManager(prefabs);
            AssignManager(manager);
            AssetDatabase.SaveAssets();
            Debug.Log("[FomoxaBenchSetup] prefabs set up");
        }

        public static void CollectLists()
        {
            FomoxaPrefabStep.RunAndLog();
            FomoxaSceneStep.RunAndLog();
            string path = PrefabPath("NetworkManager");
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            var serialized = new SerializedObject(root.GetComponent<NetworkManager>());
            serialized.FindProperty("collectedPrefabs").objectReferenceValue = AssetDatabase.LoadAssetAtPath<NetworkPrefabList>(GeneratedFolder + "/" + FomoxaPrefabStep.ListFileName);
            serialized.FindProperty("collectedScenes").objectReferenceValue = AssetDatabase.LoadAssetAtPath<NetworkSceneList>(GeneratedFolder + "/" + FomoxaSceneStep.ListFileName);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
            AssetDatabase.SaveAssets();
            Debug.Log("[FomoxaBenchSetup] prefab and scene lists collected");
        }

        private static void CreateSettings()
        {
            string path = NetworkFolder + "/FomoxaSettings.asset";
            if (AssetDatabase.LoadAssetAtPath<FomoxaSettings>(path) != null)
            {
                return;
            }

            var settings = ScriptableObject.CreateInstance<FomoxaSettings>();
            var serialized = new SerializedObject(settings);
            serialized.FindProperty("modelsFolder").stringValue = ModelsFolder;
            serialized.FindProperty("generatedFolder").stringValue = GeneratedFolder;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.CreateAsset(settings, path);
        }

        private static NetworkObject ReplaceComponents(string name, bool withTransform)
        {
            string path = PrefabPath(name);
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            GameObjectUtility.RemoveMonoBehavioursWithMissingScript(root);
            if (root.GetComponent<NetworkObject>() == null)
            {
                root.AddComponent<NetworkObject>();
            }

            if (withTransform && root.GetComponent<NetworkTransform>() == null)
            {
                root.AddComponent<NetworkTransform>();
            }

            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
            return AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponent<NetworkObject>();
        }

        private static NetworkManager ReplaceNetworkManager(NetworkObject[] prefabs)
        {
            string path = PrefabPath("NetworkManager");
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            GameObjectUtility.RemoveMonoBehavioursWithMissingScript(root);
            UdpNetworkTransport transport = root.GetComponent<UdpNetworkTransport>();
            if (transport == null)
            {
                transport = root.AddComponent<UdpNetworkTransport>();
            }

            NetworkManager manager = root.GetComponent<NetworkManager>();
            if (manager == null)
            {
                manager = root.AddComponent<NetworkManager>();
            }
            var serialized = new SerializedObject(manager);
            serialized.FindProperty("transport").objectReferenceValue = transport;
            serialized.FindProperty("tickRate").intValue = TickRate;
            serialized.FindProperty("timingMode").enumValueIndex = (int)TimingMode.Tick;
            SerializedProperty list = serialized.FindProperty("prefabs");
            list.arraySize = prefabs.Length;
            for (int i = 0; i < prefabs.Length; i++)
            {
                list.GetArrayElementAtIndex(i).objectReferenceValue = prefabs[i];
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
            return AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponent<NetworkManager>();
        }

        private static void AssignManager(NetworkManager manager)
        {
            string path = PrefabPath("GUIGame");
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            var serialized = new SerializedObject(root.GetComponent<GUIGame>());
            serialized.FindProperty("_networkManagerPrefab").objectReferenceValue = manager;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
        }

        private static string PrefabPath(string name) => Root + "/Prefabs/" + name + ".prefab";
    }
}
