namespace Quantum.Editor {
  using System;
  using System.Collections.Generic;
  using System.IO;
  using System.Text.RegularExpressions;
  using UnityEditor;
  using UnityEditor.Build;
  using UnityEngine;
  using UnityEngine.Serialization;

#if UNITY_6000_5_OR_NEWER
  using Unity.Scripting.LifecycleManagement;
#else
  using NoAutoStaticsCleanupAttribute = Quantum.QuantumNoAutoStaticsCleanupAttribute;
#endif

  [QuantumProjectSettings("Project/Photon Quantum")]
  public partial class QuantumEditorSettings : ScriptableObject, IQuantumProjectSettings {

    public static QuantumEditorSettings Instance => QuantumProjectSettings.GetInstance<QuantumEditorSettings>();

    public static void Save() => QuantumProjectSettings.Save<QuantumEditorSettings>();
    
    /// <summary>
    /// The default path of the global Quantum editor settings asset.
    /// </summary>
    [Obsolete("No longer used")]
    public const string DefaultPath = "Assets/QuantumUser/Editor/QuantumEditorSettings.asset";
    
    /// <summary>
    /// Get the global Quantum editor settings instance and run the provided action and return result of a certain type.
    /// </summary>
    /// <typeparam name="T">Type to return</typeparam>
    /// <param name="check">The func to run on the settings.</param>
    /// <returns>Returns the result of the func or default T</returns>
    [Obsolete("Use Instance instead")]
    public static T? Get<T>(Func<QuantumEditorSettings, T> check) where T : struct {
      return check(Instance);
    }

    /// <summary>
    /// Get the global Quantum editor settings instance and run the provided action and return result of a certain type.
    /// </summary>
    /// <typeparam name="T">Type to return</typeparam>
    /// <param name="check">The func to run on the settings.</param>
    /// <param name="defaultValue">Return this when the settings have not been found.</param>
    /// <returns>Returns the result of the func</returns>
    [Obsolete("Use Instance instead")]
    public static T Get<T>(Func<QuantumEditorSettings, T> check, T defaultValue) {
      return check(Instance);
    }

    /// <summary/>
    [Obsolete("Use Instance instead.")]
    public static bool TryGetGlobal(out QuantumEditorSettings global) {
      global = Instance;
      return true;
    }
    
    /// <summary/>
    [Obsolete("Use Instance instead")]
    public static QuantumEditorSettings Global => Instance;
    
    /// <summary>
    /// Where to create new Quantum assets by default.
    /// </summary>
    [Obsolete("Use " + nameof(NewAssetsLocation))]
    public string DefaultNewAssetsLocation => NewAssetsLocation; 
    
    /// <summary>
    /// Location where Quantum is installed.
    /// </summary>
    [DirectoryPath]
    public string SdkRoot = 
#if QUANTUM_UPM
      "Packages/com.photonengine.quantum";
#else
      "Assets/Photon/Quantum";
#endif

    public static string GetSdkPath(string relative) {
      return $"{Instance.SdkRoot}/{relative}";
    }
    

    /// <summary>
    /// Locations that the QuantumUnityDB discovers Quantum assets.
    /// Changing this requires reimporting all Unity (Quantum) assets manually.
    /// </summary>
    [Header("Assets")]
    [DirectoryPath, InlineHelp]
    public string[] AssetSearchPaths = new[] { "Assets" };
    
    /// <summary>
    /// Where to create new Quantum assets by default.
    /// </summary>
    [InlineHelp, FormerlySerializedAs("DefaultNewAssetsLocation")]
    public string NewAssetsLocation = "Assets/QuantumUser/Resources";
    
#if QUANTUM_ENABLE_QMAP
    /// <summary>
    /// Default location of the bake cache folder.
    /// </summary>
    [InlineHelp, DirectoryPath]
    public string BakeCacheRoot = "Assets/QuantumUser/BakeCache";
#endif
    
    /// <summary>
    /// Automatically trigger bake on saving a scene.
    /// </summary>
    [Header("Baking")]
    [InlineHelp]
    public QuantumMapDataBakeFlags AutoBuildOnSceneSave = QuantumMapDataBakeFlags.BakeMapData;

    /// <summary>
    /// If set MapData will be automatically baked on entering play mode, on saving a scene and on building a player.
    /// </summary>
    [InlineHelp]
    public QuantumMapDataBakeFlags AutoBuildOnPlaymodeChanged = QuantumMapDataBakeFlags.BakeMapData;

    /// <summary>
    /// If set MapData will be automatically baked on building, on saving a scene and on building a player.
    /// </summary>
    [InlineHelp] 
    public QuantumMapDataBakeFlags AutoBuildOnBuild = QuantumMapDataBakeFlags.BakeMapData;
    
    /// <summary>
    /// A list of Quantum assets that enabled GUID Override. This list is tracked automatically.
    /// </summary>
    [Header("Assets That Have Non-Deterministic GUIDs")]
    [SerializeField]
    [DrawInline]
    [InlineHelp]
    private List<SerializableAssetEntry> AssetGuidOverrides = new();
    
    /// <summary>
    /// The post processor enables duplicating Quantum assets and prefabs and make sure a new GUID and correct path are set. This can make especially batched processes slow and can be toggled off here.
    /// </summary>
    [Header("Editor")]
    [InlineHelp]
    [ToggleLeft]
    public bool UseQuantumUnityDBAssetPostprocessor = true;

    /// <summary>
    /// If enabled a scene loading dropdown is displayed next to the play button.
    /// </summary>
    [InlineHelp]
    [ToggleLeft]
    public bool UseQuantumToolbarUtilities = false;

    /// <summary>
    /// Where to display the toolbar. Requires a domain reload after change.
    /// </summary>
    [InlineHelp]
    public QuantumToolbarZone QuantumToolbarZone = QuantumToolbarZone.ToolbarZoneRightAlign;

    /// <summary>
    /// If enabled a local PhotonPrivateAppVersion scriptable object is created to support the demo menu scene.
    /// </summary>
    [InlineHelp]
    [ToggleLeft]
    public bool UsePhotonAppVersionsPostprocessor = true;

    /// <summary>
    /// If enabled entity components are displayed inside of EntityPrototype inspector
    /// </summary>
    [InlineHelp]
    public QuantumEntityComponentInspectorMode EntityComponentInspectorMode = QuantumEntityComponentInspectorMode.InlineInEntityPrototypeAndHideMonoBehaviours;
    
    [NonSerialized]
    private readonly Dictionary<(GUID, long), SerializableAssetEntry> _assetIdToAssetGuidOverride = new();
    
    [Serializable]
    class SerializableAssetEntry {
      [UnityAssetGuid]
      public string UnityGuid;
      public long UnityFileId;
      public AssetGuid Guid;
    }
    
    /// <summary>
    /// Returns the overridden <see cref="AssetGuid"/> of the asset identified by its Unity guid and file id, if any.
    /// </summary>
    public bool TryGetAssetGuidOverride(GUID guid, long fileId, out AssetGuid assetGuid) {
      if (_assetIdToAssetGuidOverride.TryGetValue((guid, fileId), out var entry)) {
        assetGuid = entry.Guid;
        return true;
      } else {
        assetGuid = default;
        return false;
      }
    }
    
    internal bool SetGuidOverride(LazyLoadReference<UnityEngine.Object> asset, AssetGuid assetGuid, out AssetGuid previousGuid) {
      var (unityAssetGuid, unityFileId) = AssetDatabaseUtils.GetGUIDAndLocalFileIdentifierOrThrow(asset);
      
      var key = (unityAssetGuid, unityFileId);
      if (_assetIdToAssetGuidOverride.TryGetValue(key, out var entry)) {
        previousGuid = entry.Guid;
        if (assetGuid.IsValid) {
          entry.Guid = assetGuid.Value;
        } else {
          _assetIdToAssetGuidOverride.Remove(key);
          AssetGuidOverrides.Remove(entry);
        }
      } else {
        previousGuid = default;

        if (assetGuid.IsValid) {
          entry = new SerializableAssetEntry {
            UnityFileId = unityFileId,
            UnityGuid = unityAssetGuid.ToString(),
            Guid  = assetGuid.Value
          };

          _assetIdToAssetGuidOverride.Add(key, entry);
          AssetGuidOverrides.Add(entry);
        }
      }

      return assetGuid != previousGuid;
    }

    internal AssetGuid RemoveGuidOverride(GUID guid, long fileId) {
      if (_assetIdToAssetGuidOverride.TryGetValue((guid, fileId), out var entry)) {
        var result = entry.Guid;
        _assetIdToAssetGuidOverride.Remove((guid, fileId));
        AssetGuidOverrides.Remove(entry);
        return result;
      } else {
        return default;
      }
    }

    // touches AssetDatabase, so cannot be folded into RebuildOverridesDictionary (which runs from OnAfterDeserialize).
    /// <summary>
    /// Drops <see cref="AssetGuidOverrides"/> entries whose Unity GUID no longer resolves to an asset, then
    /// rebuilds the lookup dictionary. Returns the number of removed entries.
    /// </summary>
    bool RemoveOutdatedGuidOverrides() {
      if (EditorApplication.isUpdating) {
        // assets still being imported may not resolve yet
        return false;
      }

      int removed = 0;
      for (int i = AssetGuidOverrides.Count - 1; i >= 0; i--) {
        var entry = AssetGuidOverrides[i];
        var path = AssetDatabase.GUIDToAssetPath(entry.UnityGuid);
        if (string.IsNullOrEmpty(path)) {
          QuantumEditorLog.WarnImport($"Outdated AssetGuid override for {entry.UnityGuid} ({entry.Guid}), removing");
          AssetGuidOverrides.RemoveAt(i);
          ++removed;
        }
      }

      return removed > 0;
    }

    void IQuantumProjectSettings.LoadInternal(string path) {
      QuantumProjectSettings.LoadDefault(path, this);
      
      _assetIdToAssetGuidOverride.Clear();

      for (int i = AssetGuidOverrides.Count - 1; i >= 0; i--) {
        var entry = AssetGuidOverrides[i];
        
        var key = (new GUID(entry.UnityGuid), entry.UnityFileId);
        if (!_assetIdToAssetGuidOverride.TryAdd(key, entry)) {
          QuantumEditorLog.TraceImport($"Duplicate asset override for {key}");
          AssetGuidOverrides.RemoveAt(i);
        }
      }

      RemoveOutdatedGuidOverrides();
      AssetGuidOverrideDependency.Refresh();
    }
    
    void IQuantumProjectSettings.SaveInternal(string path) {
      QuantumProjectSettings.SaveDefault(path, this);
      RemoveOutdatedGuidOverrides();
      AssetGuidOverrideDependency.Refresh();
    }
    
    // the legacy asset is parsed from its YAML directly, as the migration can run from an asset postprocessor
    // where searching or loading assets is not allowed
    bool IQuantumProjectSettings.Migrate() {
      const string legacyScriptGuid = "3e31f72e4c99a364189783be71ef7a2e";

      var candidates = new List<string>();
      foreach (var path in Directory.GetFiles("Assets", $"{nameof(QuantumEditorSettings)}.asset", SearchOption.AllDirectories)) {
        candidates.Add(path.Replace('\\', '/'));
      }

      if (!EditorApplication.isUpdating) {
        // also finds renamed assets, but is not allowed from within an asset postprocessor
        foreach (var guid in AssetDatabase.FindAssets($"t:{nameof(QuantumEditorSettings)}")) {
          var path = AssetDatabase.GUIDToAssetPath(guid);
          if (!candidates.Contains(path)) {
            candidates.Add(path);
          }
        }
      }

      candidates.Sort(StringComparer.Ordinal);

      var legacyPaths = new List<string>();
      foreach (var candidate in candidates) {
        if (!File.Exists(candidate)) {
          // the AssetDatabase still lists assets deleted on disk until the next refresh
          continue;
        }

        var text = File.ReadAllText(candidate);
        if (!text.StartsWith("%YAML", StringComparison.Ordinal)) {
          QuantumEditorLog.ErrorImport($"{candidate} is not text serialized and can not be migrated. Set Edit > Project Settings > Editor > Asset Serialization Mode to Force Text and restart the editor.");
          continue;
        }

        if (text.Contains($"m_Script: {{fileID: 11500000, guid: {legacyScriptGuid}")) {
          legacyPaths.Add(candidate);
        }
      }

      if (legacyPaths.Count == 0) {
        return false;
      }

      QuantumEditorLog.LogImport($"Migrating to {GetType().FullName} from {legacyPaths[0]}");
      ReadLegacyYaml(File.ReadAllText(legacyPaths[0]));

      foreach (var legacyPath in legacyPaths) {
        QuantumEditorLog.LogImport($"Done migrating, deleting {legacyPath}");
        File.Delete(legacyPath);
        File.Delete(legacyPath + ".meta");
      }

      return true;
    }

    /// <summary>
    /// Reads the settings from the YAML of a legacy <see cref="QuantumEditorSettings"/> asset.
    /// Fields missing in the YAML keep their current values.
    /// </summary>
    public void ReadLegacyYaml(string yaml) {
      // old names first, the current name wins when both exist
      ReadAsStringArray(nameof(AssetSearchPaths), ref AssetSearchPaths);
      ReadAsString("DefaultNewAssetsLocation", ref NewAssetsLocation);
      ReadAsString(nameof(NewAssetsLocation), ref NewAssetsLocation);
      ReadAsEnum(nameof(AutoBuildOnSceneSave), ref AutoBuildOnSceneSave);
      ReadAsEnum(nameof(AutoBuildOnPlaymodeChanged), ref AutoBuildOnPlaymodeChanged);
      ReadAsEnum(nameof(AutoBuildOnBuild), ref AutoBuildOnBuild);
      ReadAsBool("UseAssetBasePostprocessor", ref UseQuantumUnityDBAssetPostprocessor);
      ReadAsBool(nameof(UseQuantumUnityDBAssetPostprocessor), ref UseQuantumUnityDBAssetPostprocessor);
      ReadAsBool(nameof(UseQuantumToolbarUtilities), ref UseQuantumToolbarUtilities);
      ReadAsEnum(nameof(QuantumToolbarZone), ref QuantumToolbarZone);
      ReadAsBool(nameof(UsePhotonAppVersionsPostprocessor), ref UsePhotonAppVersionsPostprocessor);
      ReadAsEnum("UseInlineEntityComponents", ref EntityComponentInspectorMode);
      ReadAsEnum(nameof(EntityComponentInspectorMode), ref EntityComponentInspectorMode);

      var overrides = Regex.Matches(yaml, @"- Asset: \{fileID: (-?\d+), guid: ([0-9a-f]{32}),\s*type: \d+\}\s*Guid:\s*Value: (-?\d+)");
      foreach (Match match in overrides) {
        var entry = new SerializableAssetEntry {
          UnityFileId = long.Parse(match.Groups[1].Value),
          UnityGuid = match.Groups[2].Value,
          Guid = long.Parse(match.Groups[3].Value),
        };

        var key = (new GUID(entry.UnityGuid), entry.UnityFileId);
        if (_assetIdToAssetGuidOverride.TryAdd(key, entry)) {
          AssetGuidOverrides.Add(entry);
        }
      }
      

      void ReadAsString(string key, ref string result) {
        var match = Regex.Match(yaml, $@"^  {key}: (.*?)\r?$", RegexOptions.Multiline);
        if (match.Success) {
          result = match.Groups[1].Value;
        }
      }

      void ReadAsStringArray(string key, ref string[] result) {
        var match = Regex.Match(yaml, $@"^  {key}:.*((\r?\n  - .*)*)", RegexOptions.Multiline);
        if (!match.Success) {
          return;
        }

        var items = new List<string>();
        foreach (Capture capture in match.Groups[2].Captures) {
          var item = capture.Value.Trim().Substring(2).Trim();
          items.Add(item.Trim('\'', '"'));
        }

        result = items.ToArray();
      }

      void ReadAsBool(string key, ref bool result) {
        string value = null;
        ReadAsString(key, ref value);
        if (value != null) {
          result = value == "1";
        }
      }

      void ReadAsEnum<T>(string key, ref T result) where T : struct, System.Enum {
        string value = null;
        ReadAsString(key, ref value);
        if (value != null && int.TryParse(value, out var number)) {
          result = (T)(object)number;
        }
      }
    }


    [NonSerialized] LogSettingsDrawer _logSettingsDrawer;
    
    void IQuantumProjectSettings.OnSettingsGUI(SerializedObject serializedObject) {
      EditorGUILayout.Space();
      EditorGUILayout.LabelField("Build Features", EditorStyles.boldLabel);
      DrawScriptingDefineToggle(
        "Enable DebugDraw in Development Builds (current platform only)",
        "Toggles QUANTUM_DRAW_SHAPES scripting define for the current platform to enable/disable debug draw in development builds.",
        "QUANTUM_DRAW_SHAPES", allPlatforms: false);

      EditorGUI.BeginChangeCheck();
      DrawScriptingDefineToggle(
        "Enable Remote Task Profiler (current platform only)",
        "Toggles QUANTUM_ENABLE_REMOTE_PROFILER scripting define for the current platform.",
        "QUANTUM_ENABLE_REMOTE_PROFILER", allPlatforms: false);
      if (EditorGUI.EndChangeCheck()) {
        // remove legacy define
        AssetDatabaseExt.UpdateScriptingDefineSymbol("QUANTUM_REMOTE_PROFILER", false);
      }

      DrawScriptingDefineToggle(
        "Enable Quantum Graph Profiler (all platforms)",
        "Toggles QUANTUM_DISABLE_GRAPHPROFILER scripting define to enable/disable Quantum graph profiler code.",
        "QUANTUM_DISABLE_GRAPHPROFILER", allPlatforms: true, invertDefine: true);

      EditorGUILayout.Space();
      EditorGUILayout.LabelField("Quantum 2D", EditorStyles.boldLabel);
      DrawScriptingDefineToggle(
        "Enable Quantum XY (all platforms)",
        "Toggles QUANTUM_XY scripting define to enable/disable Quantum XY.",
        "QUANTUM_XY", allPlatforms: true);

      EditorGUILayout.Space();
      EditorGUILayout.LabelField("Log", EditorStyles.boldLabel);
      _logSettingsDrawer.DrawLayout(this, inlineHelp: true);
    }

    static void DrawScriptingDefineToggle(string label, string tooltip, string define, bool allPlatforms = false, bool invertDefine = false) {
      NamedBuildTarget buildTarget = default;
      bool? hasDefine;
      if (allPlatforms) {
        hasDefine = AssetDatabaseExt.HasScriptingDefineSymbol(define);
      } else {
        buildTarget = NamedBuildTarget.FromBuildTargetGroup(BuildPipeline.GetBuildTargetGroup(EditorUserBuildSettings.activeBuildTarget));
        hasDefine   = AssetDatabaseExt.HasScriptingDefineSymbol(buildTarget, define);
      }

      var value = hasDefine ?? false;
      if (invertDefine) value = !value;

      EditorGUI.BeginChangeCheck();
      value = EditorGUI.ToggleLeft(EditorGUILayout.GetControlRect(), new GUIContent(label, tooltip), value);
      if (invertDefine) value = !value;

      if (EditorGUI.EndChangeCheck()) {
        if (allPlatforms) {
          AssetDatabaseExt.UpdateScriptingDefineSymbol(define, value);
        } else {
          AssetDatabaseExt.UpdateScriptingDefineSymbol(buildTarget, define, value);
        }
      }
    }

    [NoAutoStaticsCleanup]
    public static readonly QuantumCustomDependency AssetGuidOverrideDependency = new ("QuantumUnityDBUtilitiesAssetGuidOverrideDependency", () => {
      Hash128 hash = new Hash128();
      foreach (var entry in Instance.AssetGuidOverrides) {
        hash.Append(entry.UnityGuid);
        hash.Append(entry.UnityFileId);
        hash.Append(entry.Guid);
      }
      return hash;
    });

  }
  
  
  
  /// <summary>
  /// The toolbar zone to display the Quantum toolbar.
  /// </summary>
  [Serializable]
  public enum QuantumToolbarZone {
    /// <summary>
    /// Show toolbar on the right side of the play button.
    /// </summary>
    ToolbarZoneRightAlign,
    /// <summary>
    /// Show the toolbar on the left side of the play button.
    /// </summary>
    ToolbarZoneLeftAlign
  }

  /// <summary>
  /// Entity component inspector mode.
  /// </summary>
  public enum QuantumEntityComponentInspectorMode {
    /// <summary>
    /// Show the mono behaviours.
    /// </summary>
    ShowMonoBehaviours,
    /// <summary>
    /// Inline entity prototype and show mono behaviours as stubs.
    /// </summary>
    InlineInEntityPrototypeAndShowMonoBehavioursStubs,
    /// <summary>
    /// Inline entity prototype and hide mono behaviours.
    /// </summary>
    InlineInEntityPrototypeAndHideMonoBehaviours,
  }
}