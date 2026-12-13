namespace Quantum {
  using Photon.Analyzer;
  using UnityEngine;
  using static Quantum.QuantumUnityExtensions;

#if UNITY_6000_5_OR_NEWER
  using Unity.Scripting.LifecycleManagement;
#else
  using AutoStaticsCleanupAttribute = Quantum.QuantumAutoStaticsCleanupAttribute;
#endif

  /// <summary>
  /// A Unity script that helps with loading Quantum maps and scenes.
  /// </summary>
  public partial class QuantumMapLoader : QuantumMonoBehaviour {
    [AutoStaticsCleanup]
    private static QuantumMapLoader _instance;

    [AutoStaticsCleanup]
    private static bool _isApplicationQuitting;

    /// <summary>
    /// Gets or creates a global instance of the QuantumMapLoader.
    /// <para>Will return null when the application is about to quit.</para>
    /// </summary>
    public static QuantumMapLoader Instance {
      get {
        if (_isApplicationQuitting) {
          return null;
        }

        if (_instance == null) {
          _instance = FindAnyObjectByType<QuantumMapLoader>();
        }

        if (_instance == null) {
          _instance = new GameObject("QuantumMapLoader").AddComponent<QuantumMapLoader>();
        }

        return _instance;
      }
    }

    /// <summary>
    /// Unity Awake method. Tag this GameObject as DontDestroyOnLoad.
    /// </summary>
    public void Awake() {
      DontDestroyOnLoad(this);
    }

    /// <summary>
    /// Unity OnApplicationQuit callback, sets the application quitting flag to prevent further instance creation.
    /// </summary>
    public void OnApplicationQuit() {
      _isApplicationQuitting = true;
    }
  }
}