using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace PredictionBench.Editor
{
    public static class PredictionBenchBuild
    {
        private const string Scene = "Assets/PredictionBench/Generated/Prediction.unity";
        public static void BuildLinux() => Build(BuildTarget.StandaloneLinux64, ScriptingImplementation.IL2CPP);
        // Mono unless -backend il2cpp: an editor without the Windows IL2CPP module can still build one.
        public static void BuildWindows() => Build(BuildTarget.StandaloneWindows64,
            PredictionRunner.Arg("-backend", "mono") == "il2cpp" ? ScriptingImplementation.IL2CPP : ScriptingImplementation.Mono2x);

        // The scene alone, for a solution whose own build step reads it before the player is built (-reuseScene then).
        public static void PrepareScene()
        {
            try { MakeScene(); EditorApplication.Exit(0); }
            catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
        }

        private static void MakeScene()
        {
            Directory.CreateDirectory("Assets/PredictionBench/Generated");
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var adapter = AdapterScene.Create();
            new GameObject("Prediction benchmark").AddComponent<PredictionRunner>().adapter = adapter;
            if (!EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), Scene))
                throw new InvalidOperationException("Unity did not save " + Scene);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(Scene, true) };
            AssetDatabase.SaveAssets();
        }

        private static void Build(BuildTarget target, ScriptingImplementation backend)
        {
            try
            {
                if (Array.IndexOf(Environment.GetCommandLineArgs(), "-reuseScene") < 0) MakeScene();
                else if (!File.Exists(Scene)) throw new FileNotFoundException("-reuseScene needs PrepareScene run first", Scene);
                PlayerSettings.runInBackground = true;
                // The barriers are plain HTTP, on another machine where the server and the clients are apart.
                PlayerSettings.insecureHttpOption = InsecureHttpOption.AlwaysAllowed;
                PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, backend);
                string output = PredictionRunner.Arg("-customBuildPath",
                    PredictionRunner.Arg("-buildOutput", target == BuildTarget.StandaloneWindows64 ? "build/PredictionBench.exe" : "build/PredictionBench"));
                Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(output)));
                bool development = Array.IndexOf(Environment.GetCommandLineArgs(), "-devBuild") >= 0;
                var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { Scene },
                    locationPathName = output, target = target,
                    options = development ? BuildOptions.Development : BuildOptions.None });
                EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
            }
            catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
        }
    }
}
