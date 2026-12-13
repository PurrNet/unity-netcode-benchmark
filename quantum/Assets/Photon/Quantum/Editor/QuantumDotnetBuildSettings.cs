namespace Quantum.Editor {
  using System;
  using System.IO;
  using System.IO.Compression;
  using System.Linq;
  using UnityEditor;
  using UnityEngine;

  /// <summary>
  /// A configuration asset to generate and build the non-Unity Quantum simulation dll.
  /// </summary>
  [Serializable]
  [CreateAssetMenu(menuName = "Quantum/Configurations/Dotnet Build Settings", order = EditorDefines.AssetMenuPriorityConfigurations + 60)]
  [QuantumGlobalScriptableObject(DefaultPath)]
  public class QuantumDotnetBuildSettings : QuantumGlobalScriptableObject<QuantumDotnetBuildSettings> {
    /// <summary>
    /// Default path of the global asset.
    /// </summary>
    public const string DefaultPath = "Assets/QuantumUser/Editor/QuantumDotnetBuildSettings.asset";

    /// <summary>
    /// The platform to build for.
    /// </summary>
    public enum DotnetPlatform {
      /// <summary>
      /// Windows platform
      /// </summary>
      Windows,
      /// <summary>
      /// Linux platform
      /// </summary>
      Linux
    }

    /// <summary>
    /// The configuration to build the dll.
    /// </summary>
    public enum DotnetConfiguration {
      /// <summary>
      /// Release mode
      /// </summary>
      Release,
      /// <summary>
      /// Debug mode
      /// </summary>
      Debug
    }

    /// <summary>
    /// The project settings to use for the generated csproj.
    /// </summary>
    public QuantumDotnetProjectSettings ProjectSettings;

    /// <summary>
    /// The project template to use for the generated simulation csproj.
    /// </summary>
    public TextAsset SimulationProjectTemplate;

    /// <summary>
    /// The project template to use for the generated runner csproj.
    /// </summary>
    public TextAsset RunnerProjectTemplate;

    /// <summary>
    /// The project template to use for the generated unit test csproj. It compiles the tests in <c>Assets/Photon/Quantum/Tests</c>.
    /// </summary>
    public TextAsset TestsProjectTemplate;

    /// <summary>
    /// The path to the base folder of the dotnet project structure relative to the Unity project folder.
    /// </summary>
    public string ProjectBasePath = "Quantum.Dotnet";

    /// <summary>
    /// Where to output the compiled DLL. Relative to the project folder.
    /// </summary>
    public string BinOutputPath = "bin";

    /// <summary>
    /// Optionally set a dotnet command path.
    /// </summary>
    public string DotnetCommandPath;

    /// <summary>
    /// The path to the Photon Server SDK.
    /// </summary>
    public string PluginSdkPath = "";

    /// <summary>
    /// The path to the Photon Server plugin solution file.
    /// </summary>
    public string PluginSolutionPath = "";

    /// <summary>
    /// The path to the plugin project that is built before launching the Photon Server, relative to the Unity project folder.
    /// If empty, the Server Simulation sample project of the solution is used.
    /// </summary>
    public string PluginProjectPath = "";

    /// <summary>
    /// The folder the Quantum DB is exported to by the Plugin SDK sync, relative to the Plugin SDK folder.
    /// </summary>
    public string PluginSdkAssetPath = "Photon.Server/Plugins/QuantumPlugin3.1/bin/assets";

    /// <summary>
    /// The target platform to build for.
    /// </summary>
    public DotnetPlatform TargetPlatform;

    /// <summary>
    /// The target configuration to build for. e.g. Debug or Release.
    /// </summary>
    public DotnetConfiguration TargetConfiguration;

    internal const string PhotonServerPath = "Photon.Server/bin";
    const string PluginSdkLibPath = "Lib";
    const string DefaultPluginProjectName = "ServerSimulation";
    static string SimulationProjectAssetDefaultPath => QuantumEditorSettings.GetSdkPath("Editor/Dotnet/Quantum.Simulation.Dotnet.csproj.txt");
    static string RunnerProjectAssetDefaultPath => QuantumEditorSettings.GetSdkPath("Editor/Dotnet/Quantum.Runner.Dotnet.csproj.txt");
    static string TestsProjectAssetDefaultPath => QuantumEditorSettings.GetSdkPath("Editor/Dotnet/Quantum.Simulation.Dotnet.Tests.csproj.txt");
    static string DependencyArchivePath => QuantumEditorSettings.GetSdkPath("Editor/Dotnet/Quantum.Dotnet.{0}.zip");

    /// <summary>
    /// A quick check if the plugin sdk was found and its path saved.
    /// </summary>
    public bool HasCustomPluginSdk => string.IsNullOrEmpty(PluginSdkPath) == false && Directory.Exists(PluginSdkPath);

    private static string GetUnityProjectRoot {
      get {
        var currentPath = Application.dataPath;
        Debug.Assert(currentPath.EndsWith("/Assets"));
        return currentPath.Substring(0, currentPath.Length - "Assets".Length);
      }
    }

    /// <summary>
    /// Try to initialize ProjectSettings and ProjectTemplate when the scriptable object was created.
    /// </summary>
    private void Awake() {
      if (ProjectSettings == null) {
        QuantumDotnetProjectSettings.TryGetGlobal(out ProjectSettings);
        EditorUtility.SetDirty(this);
      }

      if (SimulationProjectTemplate == null) {
        SimulationProjectTemplate = AssetDatabase.LoadAssetAtPath<TextAsset>(SimulationProjectAssetDefaultPath);
        EditorUtility.SetDirty(this);
      }

      if (RunnerProjectTemplate == null) {
        RunnerProjectTemplate = AssetDatabase.LoadAssetAtPath<TextAsset>(RunnerProjectAssetDefaultPath);
        EditorUtility.SetDirty(this);
      }

      if (TestsProjectTemplate == null) {
        TestsProjectTemplate = AssetDatabase.LoadAssetAtPath<TextAsset>(TestsProjectAssetDefaultPath);
        EditorUtility.SetDirty(this);
      }
    }

    /// <summary>
    /// Automatically search for the Photon Server SDK folder.
    /// </summary>
    public void DetectPluginSdk() {
      if (TryFindPluginSdkFolderWithPopup(ref PluginSdkPath) == false) {
        QuantumEditorLog.Warn("Plugin Sdk not found.");
      } else {
        var pluginSdkFullPath = Path.GetFullPath($"{GetUnityProjectRoot}/{PluginSdkPath}");
        QuantumEditorLog.Log("Plugin Sdk found at: " + pluginSdkFullPath);
        var solutionPath = new[] { "*.sln", "*.slnx" }.SelectMany(pattern => Directory.GetFiles(pluginSdkFullPath, pattern)).FirstOrDefault();
        if (string.IsNullOrEmpty(solutionPath) == false) {
          PluginSolutionPath = PathUtils.Normalize(Path.GetRelativePath(GetUnityProjectRoot, solutionPath));
        }
        EditorUtility.SetDirty(this);
      }
    }

    /// <summary>
    /// Synchronize the Quantum Plugin SDK with the Unity project by exporting the Quantum DB and building the project.
    /// </summary>
    /// <param name="settings"></param>
    public static void SynchronizePluginSdk(QuantumDotnetBuildSettings settings) {
      ExportPluginSdkData(settings);
      GenerateProject(settings);
      BuildProject(settings, Path.GetFullPath($"{settings.PluginSdkPath}/{PluginSdkLibPath}"));
    }

    /// <summary>
    /// Export the Quantum DB to the Quantum Plugin SDK.
    /// </summary>
    /// <param name="settings"></param>
    public static void ExportPluginSdkData(QuantumDotnetBuildSettings settings) {
      ExportQuantumDb(Path.GetFullPath($"{settings.PluginSdkPath}/{settings.PluginSdkAssetPath}/db.json"));
    }

    /// <summary>
    /// Generate a csproj file from the ProjectSettings and ProjectTemplate.
    /// </summary>
    /// <param name="settings">Settings instance</param>
    /// <param name="showPopup">Show a folder popups.</param>
    public static void GenerateProject(QuantumDotnetBuildSettings settings, bool showPopup = false) {
      if (RunDotnetCommand("--version", settings.DotnetCommandPath) == false) {
        QuantumEditorLog.Error("Dotnet installation not found");
        return;
      }

      Assert.Always(settings.ProjectSettings != null, "No project settings found");
      Assert.Always(settings.SimulationProjectTemplate != null, "No project template found");
      Assert.Always(settings.RunnerProjectTemplate != null, "No runner template found");

      // settings assets created before the tests project existed don't have the template assigned
      var testsProjectTemplate = settings.TestsProjectTemplate != null ? settings.TestsProjectTemplate : AssetDatabase.LoadAssetAtPath<TextAsset>(TestsProjectAssetDefaultPath);
      Assert.Always(testsProjectTemplate != null, "No tests template found");

      // Create directories
      Directory.CreateDirectory($"{settings.ProjectBasePath}/Quantum.Simulation.Dotnet");
      Directory.CreateDirectory($"{settings.ProjectBasePath}/Quantum.Runner.Dotnet");
      Directory.CreateDirectory($"{settings.ProjectBasePath}/Quantum.Simulation.Dotnet.Tests");

      // Export the actual file list
      settings.ProjectSettings.Export($"{settings.ProjectBasePath}/Quantum.Simulation.Dotnet/Quantum.Simulation.Dotnet.csproj.include");

      // Export the csproj templates
      var absoluteQuantumSdkPath = QuantumEditorSettings.GetSdkPath("");
      var simulationProjectText = settings.SimulationProjectTemplate.text;
      simulationProjectText = simulationProjectText.Replace("[UnityProjectPath]", Path.GetRelativePath(Path.GetFullPath($"{settings.ProjectBasePath}/Quantum.Simulation.Dotnet"), absoluteQuantumSdkPath));
      File.WriteAllText($"{settings.ProjectBasePath}/Quantum.Simulation.Dotnet/Quantum.Simulation.Dotnet.csproj", simulationProjectText);

      var runnerProjectText = settings.RunnerProjectTemplate.text;
      runnerProjectText = runnerProjectText.Replace("[UnityProjectPath]", Path.GetRelativePath(Path.GetFullPath($"{settings.ProjectBasePath}/Quantum.Runner.Dotnet"), absoluteQuantumSdkPath));
      File.WriteAllText($"{settings.ProjectBasePath}/Quantum.Runner.Dotnet/Quantum.Runner.Dotnet.csproj", runnerProjectText);

      var testsProjectText = testsProjectTemplate.text;
      testsProjectText = testsProjectText.Replace("[UnityProjectPath]", Path.GetRelativePath(Path.GetFullPath($"{settings.ProjectBasePath}/Quantum.Simulation.Dotnet.Tests"), absoluteQuantumSdkPath));
      File.WriteAllText($"{settings.ProjectBasePath}/Quantum.Simulation.Dotnet.Tests/Quantum.Simulation.Dotnet.Tests.csproj", testsProjectText);

      // Extract zip folders
      ZipFile.ExtractToDirectory(string.Format(DependencyArchivePath, "Debug"), $"{settings.ProjectBasePath}/Lib/Debug", true);
      ZipFile.ExtractToDirectory(string.Format(DependencyArchivePath, "Release"), $"{settings.ProjectBasePath}/Lib/Release", true);

      // Create the solution file
      if (new[] { "sln", "slnx" }.Any(ext => File.Exists($"{settings.ProjectBasePath}/{settings.ProjectBasePath}.{ext}")) == false) { 
        RunDotnetCommand($" new sln --output \"{settings.ProjectBasePath}\"", settings.DotnetCommandPath);
        RunDotnetCommand($" sln \"{settings.ProjectBasePath}\" add \"{settings.ProjectBasePath}/Quantum.Simulation.Dotnet\"", settings.DotnetCommandPath);
        RunDotnetCommand($" sln \"{settings.ProjectBasePath}\" add \"{settings.ProjectBasePath}/Quantum.Runner.Dotnet\"", settings.DotnetCommandPath);
      }

      // added separately, solutions generated before the tests project existed don't contain it
      var solutionPath = new[] { "sln", "slnx" }.Select(ext => $"{settings.ProjectBasePath}/{settings.ProjectBasePath}.{ext}").FirstOrDefault(File.Exists);
      if (solutionPath != null && File.ReadAllText(solutionPath).Contains("Quantum.Simulation.Dotnet.Tests") == false) {
        RunDotnetCommand($" sln \"{solutionPath}\" add \"{settings.ProjectBasePath}/Quantum.Simulation.Dotnet.Tests\"", settings.DotnetCommandPath);
      }

      if (showPopup) {
        OpenDotnetSolution(settings);
      }
    }

    /// <summary>
    /// Run dotnet build on the generated csproj.
    /// </summary>
    /// <param name="settings">Settings instance</param>
    /// <param name="copyOutputDir">Copy result to output dir</param>
    /// <param name="showPopup">Show file explorer popup</param>
    public static void BuildProject(QuantumDotnetBuildSettings settings, string copyOutputDir = null, bool showPopup = false) {
      if (RunDotnetCommand("--version", settings.DotnetCommandPath) == false) {
        QuantumEditorLog.Error("Dotnet installation not found");
        return;
      }

      var arguments = $" build \"{Path.GetFullPath(settings.ProjectBasePath)}/Quantum.Simulation.Dotnet/Quantum.Simulation.Dotnet.csproj\"";
      arguments += $" --configuration {settings.TargetConfiguration}";
      arguments += $" --property:TargetPlatform={settings.TargetPlatform}";
      arguments += $" --property:OutputPath=\"{settings.BinOutputPath}/\"";

      if (string.IsNullOrEmpty(copyOutputDir) == false) {
        arguments += $" --property:CopyOutput=true";
        arguments += $" --property:CopyOutputDir=\"{copyOutputDir}\"";
      }

      if (RunDotnetCommand(arguments, settings.DotnetCommandPath)) {
        if (showPopup) {
          OpenDotnetLibrary(settings);
        }
      }
    }

    /// <summary>
    /// Attempts to run a Dotnet command.
    /// </summary>
    /// <param name="arguments">Arguments to the command</param>
    /// <param name="dotnetCommandPath">Optionally set a dotnet command path.</param>
    /// <returns>True when succeeded.</returns>
    public static bool RunDotnetCommand(string arguments, string dotnetCommandPath = null) {
      return RunDotnetCommand(arguments, out _, dotnetCommandPath);
    }

    private static bool RunDotnetCommand(string arguments, out string output, string dotnetCommandPath = null) {
      dotnetCommandPath = string.IsNullOrEmpty(dotnetCommandPath) ? "dotnet" : dotnetCommandPath;

      try {
#if UNITY_EDITOR_WIN
        var fileName = dotnetCommandPath;
        var fullArguments = arguments;
#else
        // search paths are minimal without a login shell on Mac
        // likely the same for Linux
        var fileName = "sh";
        var fullArguments = $" --login -c '\"{dotnetCommandPath}\" {arguments}'";
#endif

        var startInfo = new System.Diagnostics.ProcessStartInfo() {
          FileName = fileName,
          Arguments = fullArguments,
          UseShellExecute = false,
          RedirectStandardError = true,
          RedirectStandardInput = true,
          RedirectStandardOutput = true,
          CreateNoWindow = true
        };
        var p = new System.Diagnostics.Process { StartInfo = startInfo };
        p.Start();
        var errorTask = p.StandardError.ReadToEndAsync();
        output = p.StandardOutput.ReadToEnd();
        p.WaitForExit();
        var error = errorTask.Result;

        if (p.ExitCode != 0) {
          QuantumEditorLog.Error($"ExitCode: {p.ExitCode}, Output: {output}{(string.IsNullOrEmpty(error) ? string.Empty : $", Error: {error}")}");
        }
        return p.ExitCode == 0;
      }
      catch (Exception e) {
          output = string.Empty;
          QuantumEditorLog.Exception(e);
      }

      return false;
    }

    /// <summary>
    /// Attempts to find the Photon Server SDK folder. If not found, opens a folder selection dialog.
    /// </summary>
    /// <param name="result">Plugin SDK path</param>
    /// <returns>True when the directory has been found.</returns>
    public static bool TryFindPluginSdkFolderWithPopup(ref string result) {
      if (string.IsNullOrEmpty(result) && TryFindPluginSdkFolder(out result) == false) {
        result = EditorUtility.OpenFolderPanel("Search Quantum Plugin Sdk Directory", Application.dataPath,
          "Photon.Server");
      }

      if (string.IsNullOrEmpty(result)) {
        result = null;
        return false;
      } else {
        result = PathUtils.Normalize(Path.GetRelativePath(GetUnityProjectRoot, result));
        return true;
      }
    }

    /// <summary>
    /// Searching for a folder with the subfolder called Photon.Server inside the unity project and max one above.
    /// </summary>
    /// <param name="result">Plugin SDK path</param>
    /// <returns>True when the Photon.Server directory marked folder can be found automatically.</returns>
    public static bool TryFindPluginSdkFolder(out string result) {
      var currentDirectoryPath = Path.GetFullPath($"{Application.dataPath}");
      var maxDepth = 2;

      for (var i = 0; i < maxDepth; i++) {
        currentDirectoryPath = Path.GetFullPath($"{currentDirectoryPath}/..");
        foreach (var d1 in Directory.GetDirectories(currentDirectoryPath)) {
          foreach (var d2 in Directory.GetDirectories(d1)) {
            if (d2.EndsWith("Photon.Server")) {
              result = d1;
              return true;
            }
          }
        }
      }

      result = null;
      return false;
    }

    /// <summary>
    /// Export the LUT files to the destination path.
    /// </summary>
    /// <param name="destinationPath">The path to export the files.</param>
    [Obsolete("No longer used")]
    public static void ExportLutFiles(string destinationPath) {
    }

    /// <summary>
    /// Export the Quantum DB to the destination path.
    /// </summary>
    /// <param name="destinationPath">The path to export the files.</param>
    public static void ExportQuantumDb(string destinationPath) {
      Directory.CreateDirectory(Path.GetDirectoryName(destinationPath));
      QuantumUnityDBUtilities.ExportAsJson(destinationPath);
    }

    /// <summary>
    /// The full path of the generated dotnet solution (.sln or .slnx).
    /// </summary>
    /// <returns>The solution path or null if the project was not generated yet.</returns>
    public string FindDotnetSolution() {
      return new[] { "sln", "slnx" }
        .Select(ext => $"{Path.GetFullPath(ProjectBasePath)}/Quantum.Dotnet.{ext}")
        .FirstOrDefault(File.Exists);
    }

    /// <summary>
    /// Open the project folder in the file explorer.
    /// </summary>
    public static void OpenDotnetSolution(QuantumDotnetBuildSettings settings, bool openAsUrl = false) {
      var path = settings.FindDotnetSolution();
      if (path != null) {
        if (openAsUrl) {
          Application.OpenURL(new Uri(path).AbsoluteUri);
        } else {
          EditorUtility.RevealInFinder(path);
        }
      } else {
        QuantumEditorLog.Warn($"Solution file not found in {Path.GetFullPath(settings.ProjectBasePath)}. Generate it first.");
      }
    }

    /// <summary>
    /// Open the library folder in the file explorer.
    /// </summary>
    public static void OpenDotnetLibrary(QuantumDotnetBuildSettings settings) {
      var path = $"{Path.GetFullPath(settings.ProjectBasePath)}/Quantum.Simulation.Dotnet/bin/Quantum.Simulation.dll";
      if (File.Exists(path)) {
        EditorUtility.RevealInFinder(path);
      } else {
        QuantumEditorLog.Warn($"Library {path} not found. Build it first.");
      }
    }

    /// <summary>
    /// Open the library folder in the file explorer.
    /// </summary>
    public static void OpenPluginSDKSolution(QuantumDotnetBuildSettings settings, bool openAsUrl = false) {
      var path = $"{Path.GetFullPath(settings.PluginSolutionPath)}";
      if (File.Exists(path)) {
        if (openAsUrl) {
          Application.OpenURL(new Uri(path).AbsoluteUri);
        } else {
          EditorUtility.RevealInFinder(path);
        }
      } else {
        QuantumEditorLog.Warn($"SDK {path} not found.");
      }
    }

    /// <summary>
    /// List the projects of the plugin solution using <c>dotnet sln list</c>.
    /// </summary>
    /// <returns>Project paths relative to the Unity project folder, empty if the solution was not found.</returns>
    public string[] FindPluginProjects() {
      if (File.Exists(PluginSolutionPath) == false) {
        return Array.Empty<string>();
      }

      if (RunDotnetCommand($"sln \"{PluginSolutionPath}\" list", out var output, DotnetCommandPath) == false) {
        return Array.Empty<string>();
      }

      // the output starts with a header ("Project(s)" and a dashed line), followed by one project path per line, relative to the solution
      var solutionDirectory = Path.GetDirectoryName(Path.GetFullPath(PluginSolutionPath));
      return output
        .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
        .Select(line => line.Trim())
        .Where(line => line.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase))
        .Select(line => PathUtils.Normalize(Path.GetRelativePath(GetUnityProjectRoot, Path.Combine(solutionDirectory, line))))
        .OrderBy(path => path)
        .ToArray();
    }

    /// <summary>
    /// The plugin project to build before launching the Photon Server: <see cref="PluginProjectPath"/> or, if not set,
    /// the Server Simulation sample out of <paramref name="projects"/>.
    /// </summary>
    /// <param name="projects">The projects of the plugin solution, see <see cref="FindPluginProjects"/>.</param>
    /// <returns>The project path or null if none could be selected.</returns>
    public string GetPluginProject(string[] projects) {
      if (string.IsNullOrEmpty(PluginProjectPath) == false) {
        return PluginProjectPath;
      }

      return projects.FirstOrDefault(p => Path.GetFileNameWithoutExtension(p).EndsWith(DefaultPluginProjectName, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Launches PhotonServer.exe from the Plugin SDK folder.
    /// The selected plugin project (see <see cref="GetPluginProject"/>) is compiled first, which deploys it to the server.
    /// Falls back to compiling <see cref="PluginSolutionPath"/> if no project is selected.
    /// </summary>
    public void LaunchPhotonServer(bool tryCompilePluginSolution = true) {
      if (HasCustomPluginSdk == false) {
        QuantumEditorLog.Error("No custom Plugin SDK found.");
        return;
      }

      if (tryCompilePluginSolution) {
        var project = string.IsNullOrEmpty(PluginProjectPath) ? GetPluginProject(FindPluginProjects()) : PluginProjectPath;
        var buildTarget = File.Exists(project) ? project : PluginSolutionPath;
        if (File.Exists(buildTarget)) {
          QuantumEditorLog.Log($"Building plugin {buildTarget} ({TargetConfiguration})");
          if (RunDotnetCommand($"build \"{buildTarget}\" -c {TargetConfiguration}", DotnetCommandPath) == false) {
            return;
          }
        }
      }

      var arguments = "--run LoadBalancing --config PhotonServer.config";
      var path = Path.Combine(PluginSdkPath, PhotonServerPath);
      var photonServer = Path.Combine(path, "PhotonServer.exe");
      QuantumEditorLog.Log($"Launching Photon Server at: {photonServer} {arguments}");

      var startInfo = new System.Diagnostics.ProcessStartInfo() {
        FileName = "PhotonServer.exe",
        Arguments = arguments,
        WorkingDirectory = path
      };

      var p = new System.Diagnostics.Process { StartInfo = startInfo };

      p.Start();
    }

    /// <summary>
    /// Create a launchSettings.json file pointing to the selected replay file.
    /// </summary>
    public static void CreateConsoleRunnerLaunchSettingsFromReplay(QuantumDotnetBuildSettings settings, TextAsset replayFilePath) {
      if (replayFilePath == null) {
        QuantumEditorLog.Error("QuantumDotnetBuildSettings: No replay file selected.");
        return;
      }

      if (Directory.Exists(settings.ProjectBasePath) == false) {
        QuantumEditorLog.Error("QuantumDotnetBuildSettings: Dotnet project not found.");
        return;
      }

      var launchSettingsTemplate =
        "{{" + Environment.NewLine +
        "  \"profiles\": {{" + Environment.NewLine +
        "    \"Quantum.Runner.Dotnet\": {{" + Environment.NewLine +
        "      \"commandName\": \"Project\"," + Environment.NewLine +
        "      \"commandLineArgs\": \" --replay-path \\\"{0}\\\"\"" + Environment.NewLine +
        "    }}" + Environment.NewLine +
        "  }}" + Environment.NewLine +
        "}}";

      var launchSettingsContent = string.Format(launchSettingsTemplate,
        PathUtils.Normalize(Path.GetFullPath(AssetDatabase.GetAssetPath(replayFilePath))));

      var propertiesFolderPath = Path.Combine(settings.ProjectBasePath, "Quantum.Runner.Dotnet", "Properties");
      Directory.CreateDirectory(propertiesFolderPath);
      File.WriteAllText(Path.Combine(propertiesFolderPath, "launchSettings.json"), launchSettingsContent);
    }

    /// <summary>
    /// Compile the console runner and launch it with the selected replay file.
    /// </summary>
    public static void CompileAndRunConsoleRunnerWithReplay(QuantumDotnetBuildSettings settings, TextAsset replayFilePath) {
      if (replayFilePath == null) {
        QuantumEditorLog.Error("QuantumDotnetBuildSettings: No replay file selected.");
        return;
      }

      if (Directory.Exists(settings.ProjectBasePath) == false) {
        QuantumEditorLog.Error("QuantumDotnetBuildSettings: Dotnet project not found.");
        return;
      }

      var runnerAppProjectPath = Path.Combine(settings.ProjectBasePath, "Quantum.Runner.Dotnet", "Quantum.Runner.Dotnet.csproj");

      RunDotnetCommand($"build \"{runnerAppProjectPath}\" -c {settings.TargetConfiguration}", settings.DotnetCommandPath);

      var runnerAppExecutablePath = Path.Combine(settings.ProjectBasePath, "Quantum.Runner.Dotnet", "bin", settings.TargetConfiguration.ToString(), "Quantum.Runner.exe");
      var arguments = $"--replay-path \"{PathUtils.Normalize(Path.GetFullPath(AssetDatabase.GetAssetPath(replayFilePath)))}\"";

      RunDotnetCommand(arguments, runnerAppExecutablePath);
    }

    #region Menu

    [MenuItem("Tools/Quantum/Export/Dotnet Quantum.Simulation - Generate Project", true, (int)QuantumEditorMenuPriority.Export + 22)]
    public static bool GenerateDefaultProjectCheck() => TryGetGlobal(out var settings);

    [MenuItem("Tools/Quantum/Export/Dotnet Quantum.Simulation - Generate Project", false, (int)QuantumEditorMenuPriority.Export + 22)]
    public static void GenerateDefaultProject() {
      if (TryGetGlobal(out var settings)) {
        GenerateProject(settings);
      }
    }

    [MenuItem("Tools/Quantum/Export/Dotnet Quantum.Simulation - Build", true, (int)QuantumEditorMenuPriority.Export + 22)]
    public static bool BuildDefaultProjectCheck() => TryGetGlobal(out var settings);

    [MenuItem("Tools/Quantum/Export/Dotnet Quantum.Simulation - Build", false, (int)QuantumEditorMenuPriority.Export + 22)]
    public static void BuildDefaultProject() {
      if (TryGetGlobal(out var settings)) {
        GenerateProject(settings);
        BuildProject(settings);
      }
    }

    [MenuItem("Tools/Quantum/Export/Plugin SDK - Sync Server Simulation", true, (int)QuantumEditorMenuPriority.Export + 33)]
    public static bool SynchronizePluginSdkCheck() => TryGetGlobal(out var settings) && settings.HasCustomPluginSdk;

    [MenuItem("Tools/Quantum/Export/Plugin SDK - Sync Server Simulation", false, (int)QuantumEditorMenuPriority.Export + 33)]
    public static void SynchronizePluginSdk() {
      if (TryGetGlobal(out var settings)) {
        SynchronizePluginSdk(settings);
      }
    }

    [MenuItem("Tools/Quantum/Export/Plugin SDK - Sync Assets Only", true, (int)QuantumEditorMenuPriority.Export + 33)]
    public static bool ExportPluginSdkDataCheck() => TryGetGlobal(out var settings) && settings.HasCustomPluginSdk;

    [MenuItem("Tools/Quantum/Export/Plugin SDK - Sync Assets Only", false, (int)QuantumEditorMenuPriority.Export + 33)]
    public static void ExportPluginSdkData() {
      if (TryGetGlobal(out var settings)) {
        ExportPluginSdkData(settings);
      }
    }

    #endregion
  }
}