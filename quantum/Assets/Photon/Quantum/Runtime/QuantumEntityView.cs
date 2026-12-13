#if QUANTUM_ENABLE_MIGRATION
using Quantum;
#endif
#pragma warning disable IDE0065 // Misplaced using directive
using Photon.Deterministic;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

#pragma warning restore IDE0065 // Misplaced using directive

namespace Quantum {
  /// <summary>
  /// The Quantum entity view component is the representation of the entity inside Unity.
  /// Instances will be created by the <see cref="EntityViewUpdater"/>.
  /// Quantum entity with the <see cref="View"/> component will references a Quantum <see cref="EntityView"/> asset which will in turn be instantiated as 
  /// <see cref="EntityView.Prefab"/> and the resulting game object includes this script.
  /// </summary>
  [DisallowMultipleComponent]
  [ScriptHelp(BackColor = ScriptHeaderBackColor.Orange)]
  public unsafe class QuantumEntityView
#if QUANTUM_ENABLE_MIGRATION
#pragma warning disable CS0618
    : global::EntityView { }
#pragma warning restore CS0618
} // namespace Quantum
  [Obsolete("Use QuantumEntityView instead")]
  [LastSupportedVersion("3.0")]
  public unsafe abstract class EntityView
#endif
    : QuantumMonoBehaviour {
    /// <summary>
    /// Wrapping UnityEvent(QuantumGame) into a class. Is used by the QuantumEntityView to make create and destroy publish Unity events.
    /// </summary>
    [Serializable]
    public class EntityUnityEvent : UnityEvent<QuantumGame> {
    }

    /// <summary>
    /// Will set to the <see cref="AssetObject.Guid"/> that the underlying <see cref="EntityView"/> asset has.
    /// Or receives a new Guid when binding this view script to a scene entity.
    /// </summary>
    [NonSerialized] public AssetGuid AssetGuid;

    /// <summary>
    /// References the Quantum entity that this view script is liked to.
    /// </summary>
    [NonSerialized] public EntityRef EntityRef;

    /// <summary>
    /// Set the entity view bind behaviour. If set to <see cref="QuantumEntityViewBindBehaviour.NonVerified"/> then the view is created during a predicted frame.
    /// Entity views created at that time can be subject to changes and even be destroyed because of misprediction.
    /// Entity views created during <see cref="QuantumEntityViewBindBehaviour.Verified"/> will be more stable but are always created at a later time, when the input has been confirmed by the server.
    /// </summary>
    [FormerlySerializedAs("CreateBehaviour")]
    [InlineHelp]
    public QuantumEntityViewBindBehaviour BindBehaviour;

    /// <summary>
    /// If enabled the QuantumEntityViewUpdater will not destroy (or disable, in case of map entities) this instance.
    /// The responsibility to destroy the game object is on the user.
    /// The <see cref="OnEntityDestroyed"/> callback will still be called.
    /// </summary>
    [FormerlySerializedAs("ManualDestroy")]
    [FormerlySerializedAs("ManualDiposal")]
    [InlineHelp]
    public bool ManualDisposal;

    /// <summary>
    /// Obsolete property, use ManualDisposal
    /// </summary>
    [Obsolete("Use ManualDisposal")] 
    public bool ManualDiposal => ManualDisposal;

    /// <summary>
    /// Set the <see cref="QuantumEntityViewFlags"/> to further configure the entity view.
    /// </summary>
    [InlineHelp] public QuantumEntityViewFlags ViewFlags;

    /// <summary>
    /// Set the <see cref="QuantumEntityViewInterpolationMode"/>.
    /// Snapshot-interpolation or AUTO mode require the QuantumEntityViewFlags.SnapshotInterpolationEnabled flag to be set.
    /// Default is ExponentialDecay.
    /// </summary>
    [InlineHelp] public QuantumEntityViewInterpolationMode InterpolationMode = QuantumEntityViewInterpolationMode.ExponentialDecay;

    /// <summary>
    /// If set to true, the game object will be renamed to the EntityRef number.
    /// </summary>
    [Obsolete("Use QuantumEntityViewFlags.DisableEntityRefNaming")]
    public bool GameObjectNameIsEntityRef {
      get {
        return !HasViewFlag(QuantumEntityViewFlags.DisableEntityRefNaming);
      }
      set {
        SetViewFlag(QuantumEntityViewFlags.DisableEntityRefNaming, !value);
      }
    }

    /// <summary>
    ///   <para>
    ///     A factor with dimension of 1/s (Hz) that works as a lower limit for how much
    ///     of the accumulated prediction error is corrected every frame.
    ///     This factor affects both the position and the rotation correction.
    ///     Suggested values are greater than zero and smaller than
    ///     <see cref="ErrorCorrectionRateMax">ErrorCorrectionRateMax</see>.
    ///   </para>
    ///   <para>
    ///     E.g.: ErrorCorrectionRateMin = 3, rendering delta time = (1/60)s: at least 5% (3 * 1/60) of the accumulated error
    ///     will be corrected on this rendered frame.
    ///   </para>
    ///   <para>
    ///     This threshold might not be respected if the resultant correction magnitude is
    ///     below the <see cref="ErrorPositionMinCorrection">ErrorPositionMinCorrection</see>
    ///     or above the <see cref="ErrorPositionTeleportDistance">ErrorPositionTeleportDistance</see>, for the position error,
    ///     or above the <see cref="ErrorRotationTeleportDistance">ErrorRotationTeleportDistance</see>, for the rotation error.
    ///   </para>
    /// </summary>
    [Header("Prediction Error Correction")]
    [InlineHelp]
    [DrawIf("InterpolationMode", (int)QuantumEntityViewInterpolationMode.ExponentialDecay, compare: CompareOperator.NotEqual)]
    public Single ErrorCorrectionRateMin = 3.3f;

    /// <summary>
    ///   <para>
    ///     A factor with dimension of 1/s (Hz) that works as a upper limit for how much
    ///     of the accumulated prediction error is corrected every frame.
    ///     This factor affects both the position and the rotation correction.
    ///     Suggested values are greater than <see cref="ErrorCorrectionRateMin">ErrorCorrectionRateMin</see>
    ///     and smaller than half of a target rendering rate.
    ///   </para>
    ///   <para>
    ///     E.g.: ErrorCorrectionRateMax = 15, rendering delta time = (1/60)s: at maximum 25% (15 * 1/60) of the accumulated
    ///     error
    ///     will be corrected on this rendered frame.
    ///   </para>
    ///   <para>
    ///     This threshold might not be respected if the resultant correction magnitude is
    ///     below the <see cref="ErrorPositionMinCorrection">ErrorPositionMinCorrection</see> or
    ///     above the <see cref="ErrorPositionTeleportDistance">ErrorPositionTeleportDistance</see>, for the position error,
    ///     or above the <see cref="ErrorRotationTeleportDistance">ErrorRotationTeleportDistance</see>, for the rotation error.
    ///   </para>
    /// </summary>
    [InlineHelp]
    [DrawIf("InterpolationMode", (int)QuantumEntityViewInterpolationMode.ExponentialDecay, compare: CompareOperator.NotEqual)]
    public Single ErrorCorrectionRateMax = 10f;

    /// <summary>
    ///   <para>
    ///     The reference for the magnitude of the accumulated position error, in meters,
    ///     at which the position error will be corrected at the
    ///     <see cref="ErrorCorrectionRateMin">ErrorCorrectionRateMin</see>.
    ///     Suggested values are greater than <see cref="ErrorPositionMinCorrection">ErrorPositionMinCorrection</see>
    ///     and smaller than <see cref="ErrorPositionBlendEnd">ErrorPositionBlendEnd</see>.
    ///   </para>
    ///   <para>
    ///     In other words, if the magnitude of the accumulated error is equal to or smaller than this threshold,
    ///     it will be corrected at the <see cref="ErrorCorrectionRateMin">ErrorCorrectionRateMin</see>.
    ///     If, instead, the magnitude is between this threshold and
    ///     <see cref="ErrorPositionBlendEnd">ErrorPositionBlendEnd</see>,
    ///     the error is corrected at a rate between <see cref="ErrorCorrectionRateMin">ErrorCorrectionRateMin</see>
    ///     and <see cref="ErrorCorrectionRateMax">ErrorCorrectionRateMax</see>, proportionally.
    ///     If it is equal to or greater than <see cref="ErrorPositionBlendEnd">ErrorPositionBlendEnd</see>,
    ///     it will be corrected at the <see cref="ErrorCorrectionRateMax">ErrorCorrectionRateMax</see>.
    ///   </para>
    ///   <para>
    ///     Note: as the factor is expressed in distance units (meters), it might need to be scaled
    ///     proportionally to the overall scale of objects in the scene and speeds at which they move,
    ///     which are factors that affect the expected magnitude of prediction errors.
    ///   </para>
    /// </summary>
    [InlineHelp]
    [DrawIf("InterpolationMode", (int)QuantumEntityViewInterpolationMode.ExponentialDecay, compare: CompareOperator.NotEqual)]
    public Single ErrorPositionBlendStart = 0.25f;

    /// <summary>
    ///   <para>
    ///     The reference for the magnitude of the accumulated position error, in meters,
    ///     at which the position error will be corrected at the
    ///     <see cref="ErrorCorrectionRateMax">ErrorCorrectionRateMax</see>.
    ///     Suggested values are greater than <see cref="ErrorPositionBlendStart">ErrorPositionBlendStart</see>
    ///     and smaller than <see cref="ErrorPositionTeleportDistance">ErrorPositionTeleportDistance</see>.
    ///   </para>
    ///   <para>
    ///     In other words, if the magnitude of the accumulated error is equal to or greater than this threshold,
    ///     it will be corrected at the <see cref="ErrorCorrectionRateMax">ErrorCorrectionRateMax</see>.
    ///     If, instead, the magnitude is between <see cref="ErrorPositionBlendStart">ErrorPositionBlendStart</see> and this
    ///     threshold,
    ///     the error is corrected at a rate between <see cref="ErrorCorrectionRateMin">ErrorCorrectionRateMin</see>
    ///     and <see cref="ErrorCorrectionRateMax">ErrorCorrectionRateMax</see>, proportionally.
    ///     If it is equal to or smaller than <see cref="ErrorPositionBlendStart">ErrorPositionBlendStart</see>,
    ///     it will be corrected at the <see cref="ErrorCorrectionRateMin">ErrorCorrectionRateMin</see>.
    ///   </para>
    ///   <para>
    ///     Note: as the factor is expressed in distance units (meters), it might need to be scaled
    ///     proportionally to the overall scale of objects in the scene and speeds at which they move,
    ///     which are factors that affect the expected magnitude of prediction errors.
    ///   </para>
    /// </summary>
    [InlineHelp]
    [DrawIf("InterpolationMode", (int)QuantumEntityViewInterpolationMode.ExponentialDecay, compare: CompareOperator.NotEqual)]
    public Single ErrorPositionBlendEnd = 1f;

    /// <summary>
    ///   <para>
    ///     The reference for the magnitude of the accumulated rotation error, in radians,
    ///     at which the rotation error will be corrected at the
    ///     <see cref="ErrorCorrectionRateMin">ErrorCorrectionRateMin</see>.
    ///     Suggested values are smaller than <see cref="ErrorRotationBlendEnd">ErrorRotationBlendEnd</see>.
    ///   </para>
    ///   <para>
    ///     In other words, if the magnitude of the accumulated error is equal to or smaller than this threshold,
    ///     it will be corrected at the <see cref="ErrorCorrectionRateMin">ErrorCorrectionRateMin</see>.
    ///     If, instead, the magnitude is between this threshold and
    ///     <see cref="ErrorRotationBlendEnd">ErrorRotationBlendEnd</see>,
    ///     the error is corrected at a rate between <see cref="ErrorCorrectionRateMin">ErrorCorrectionRateMin</see>
    ///     and <see cref="ErrorCorrectionRateMax">ErrorCorrectionRateMax</see>, proportionally.
    ///     If it is equal to or greater than <see cref="ErrorRotationBlendEnd">ErrorRotationBlendEnd</see>,
    ///     it will be corrected at the <see cref="ErrorCorrectionRateMax">ErrorCorrectionRateMax</see>.
    ///   </para>
    /// </summary>
    [InlineHelp]
    [DrawIf("InterpolationMode", (int)QuantumEntityViewInterpolationMode.ExponentialDecay, compare: CompareOperator.NotEqual)]
    public Single ErrorRotationBlendStart = 0.1f;

    /// <summary>
    ///   <para>
    ///     The reference for the magnitude of the accumulated rotation error, in radians,
    ///     at which the rotation error will be corrected at the
    ///     <see cref="ErrorCorrectionRateMax">ErrorCorrectionRateMax</see>.
    ///     Suggested values are greater than <see cref="ErrorRotationBlendStart">ErrorRotationBlendStart</see>
    ///     and smaller than <see cref="ErrorRotationTeleportDistance">ErrorRotationTeleportDistance</see>.
    ///   </para>
    ///   <para>
    ///     In other words, if the magnitude of the accumulated error is equal to or greater than this threshold,
    ///     it will be corrected at the <see cref="ErrorCorrectionRateMax">ErrorCorrectionRateMax</see>.
    ///     If, instead, the magnitude is between <see cref="ErrorRotationBlendStart">ErrorRotationBlendStart</see> and this
    ///     threshold,
    ///     the error is corrected at a rate between <see cref="ErrorCorrectionRateMin">ErrorCorrectionRateMin</see>
    ///     and <see cref="ErrorCorrectionRateMax">ErrorCorrectionRateMax</see>, proportionally.
    ///     If it is equal to or smaller than <see cref="ErrorRotationBlendStart">ErrorRotationBlendStart</see>,
    ///     it will be corrected at the <see cref="ErrorCorrectionRateMin">ErrorCorrectionRateMin</see>.
    ///   </para>
    /// </summary>
    [InlineHelp]
    [DrawIf("InterpolationMode", (int)QuantumEntityViewInterpolationMode.ExponentialDecay, compare: CompareOperator.NotEqual)]
    public Single ErrorRotationBlendEnd = 0.5f;

    /// <summary>
    ///   <para>
    ///     The value, in meters, that represents the minimum magnitude of the accumulated position error
    ///     that will be corrected in a single frame, until it is fully corrected.
    ///   </para>
    ///   <para>
    ///     This setting has priority over the resultant correction rate, i.e. the restriction
    ///     will be respected even if it makes the effective correction rate be different than
    ///     the one computed according to the min/max rates and start/end blend values.
    ///     Suggested values are greater than zero and smaller than
    ///     <see cref="ErrorPositionBlendStart">ErrorPositionBlendStart</see>.
    ///   </para>
    ///   <para>
    ///     Note: as the factor is expressed in distance units (meters), it might need to be scaled
    ///     proportionally to the overall scale of objects in the scene and speeds at which they move,
    ///     which are factors that affect the expected magnitude of prediction errors.
    ///   </para>
    /// </summary>
    [InlineHelp]
    [DrawIf("InterpolationMode", (int)QuantumEntityViewInterpolationMode.ExponentialDecay, compare: CompareOperator.NotEqual)]
    public Single ErrorPositionMinCorrection = 0.025f;

    /// <summary>
    ///   <para>
    ///     The value, in meters, that represents the magnitude of the accumulated
    ///     position error above which the error will be instantaneously corrected,
    ///     effectively teleporting the rendered object to its correct position.
    ///     Suggested values are greater than <see cref="ErrorPositionBlendEnd">ErrorPositionBlendEnd</see>.
    ///   </para>
    ///   <para>
    ///     This setting has priority over the resultant correction rate, i.e. the restriction
    ///     will be respected even if it makes the effective correction rate be different than
    ///     the one computed according to the min/max rates and start/end blend values.
    ///   </para>
    ///   <para>
    ///     Note: as the factor is expressed in distance units (meters), it might need to be scaled
    ///     proportionally to the overall scale of objects in the scene and speeds at which they move,
    ///     which are factors that affect the expected magnitude of prediction errors.
    ///   </para>
    /// </summary>
    [InlineHelp]
    [DrawIf("InterpolationMode", (int)QuantumEntityViewInterpolationMode.ExponentialDecay, compare: CompareOperator.NotEqual)]
    public Single ErrorPositionTeleportDistance = 2f;

    /// <summary>
    ///   <para>
    ///     The value, in radians, that represents the magnitude of the accumulated
    ///     rotation error above which the error will be instantaneously corrected,
    ///     effectively teleporting the rendered object to its correct orientation.
    ///     Suggested values are greater than <see cref="ErrorRotationBlendEnd">ErrorRotationBlendEnd</see>.
    ///   </para>
    ///   <para>
    ///     This setting has priority over the resultant correction rate, i.e. the restriction
    ///     will be respected even if it makes the effective correction rate be different than
    ///     the one computed according to the min/max rates and start/end blend values.
    ///   </para>
    /// </summary>
    [InlineHelp]
    [DrawIf("InterpolationMode", (int)QuantumEntityViewInterpolationMode.ExponentialDecay, compare: CompareOperator.NotEqual)]
    public Single ErrorRotationTeleportDistance = 0.5f;

    /// <summary>
    /// Entities parented to a RectTransform require this to be enabled.
    /// </summary>
    [Header("Exponential Decay (experimental)")]
    [InlineHelp]
    [DrawIf("InterpolationMode", (int)QuantumEntityViewInterpolationMode.ExponentialDecay)]
    public bool TeleportWhenScreenChanged = false;

    /// <summary>
    /// Overwrite the smooth time constant for the exponential decay interpolation. 
    /// By default uses the simulation delta time.
    /// This represents the time to correct ~63% of the error, so smaller values will correct faster but might cause more jitter, while bigger values will be smoother but might cause more error.
    /// </summary>
    [InlineHelp]
    [DrawIf("InterpolationMode", (int)QuantumEntityViewInterpolationMode.ExponentialDecay)]
    public bool OverrideSmoothTime;

    /// <summary>
    /// The smooth time constant for the exponential decay interpolation.
    /// </summary>
    [InlineHelp]
    [DrawIf("InterpolationMode", (int)QuantumEntityViewInterpolationMode.ExponentialDecay)]
    [DrawIf("OverrideSmoothTime")]
    public float SmoothTime = 0.016f;

    /// <summary>
    /// The exponential decay interpolation alpha value for this entity view, read-only.
    /// </summary>
    [InlineHelp]
    [DrawIf("InterpolationMode", (int)QuantumEntityViewInterpolationMode.ExponentialDecay)]
    [ReadOnly]
    public float ExponentialAlpha;

    /// <summary>
    /// Is called after the entity view has been instantiated.
    /// </summary>
    [Header("Events")] public EntityUnityEvent OnEntityInstantiated;

    /// <summary>
    /// Is called before the entity view is destroyed.
    /// </summary>
    public EntityUnityEvent OnEntityDestroyed;

    /// <summary>
    /// Access the entity view components registered to this entity view.
    /// All view components found on this game object during creation are used.
    /// </summary>
    public IQuantumViewComponent[] ViewComponents => _viewComponents;

    /// <summary>
    /// A reference to the entity view updater that controls this entity view.
    /// </summary>
    public QuantumEntityViewUpdater EntityViewUpdater { get; internal set; }

    /// <summary>
    /// The per-tick transform history this view records into and interpolates from, owned by the <see cref="QuantumEntityViewUpdater"/>. Set on activation.
    /// </summary>
    public QuantumEntityViewTransformHistory TransformHistory { get; internal set; }

    /// <summary>
    /// Snapshot interpolation information, usually stored on <see cref="QuantumEntityViewUpdater.SnapshotInterpolation"/>.
    /// </summary>
    public IQuantumSnapshotInterpolationTimer SnapshotInterpolationTimer { get; internal set; }

    /// <summary>
    /// A reference to the current game that this entity view belongs to <see cref="QuantumEntityViewUpdater.ObservedGame"/>.
    /// Gets nullified during <see cref="OnDeactivate"/>.
    /// </summary>
    public QuantumGame Game { get; internal set; }

    /// <summary>
    /// All contexts found on the <see cref="QuantumEntityViewUpdater"/> game object accessible by their type.
    /// </summary>
    public Dictionary<Type, IQuantumViewContext> ViewContexts { get; private set; }

    /// <summary>
    /// Set the <see cref="QuantumEntityViewFlags"/> to further configure the entity view.
    /// </summary>
    /// <param name="flag">The flag enum value</param>
    /// <param name="isEnabled">Set or unset the flag.</param>
    public void SetViewFlag(QuantumEntityViewFlags flag, bool isEnabled) {
      if (isEnabled) {
        ViewFlags |= flag;
      } else {
        ViewFlags &= ~flag;
      }
    }

    /// <summary>
    /// Test if a view flag is set.
    /// </summary>
    /// <param name="flag"></param>
    /// <returns></returns>
    public bool HasViewFlag(QuantumEntityViewFlags flag) => (ViewFlags & flag) == flag;

    /// <summary>
    /// Access the transform of the entity view.
    /// In play mode the transform object will be cached to improve the performance.
    /// </summary>
    public Transform Transform {
      get {
#if UNITY_EDITOR
        if (Application.isPlaying == false)
          return base.transform;
#endif
        if (_transformCached == false) {
          _cachedTransform = base.transform;
          _transformCached = true;
        }

        return _cachedTransform;
      }
    }

    Vector3 _errorVisualVector;
    Quaternion _errorVisualQuaternion;

    IQuantumViewComponent[] _viewComponents;
    Transform _cachedTransform;
    bool _transformCached;
    bool _useSnapshotInterpolation = false;
    bool _useErrorCorrectionInterpolation = false;

    /// <summary>
    /// The uninterpolated predicted transform the last <see cref="UpdateFromTransform3D(ref UpdateViewParameter)"/> or
    /// <see cref="UpdateFromTransform2D(ref UpdateViewParameter)"/> displayed, the baseline of the next misprediction
    /// comparison in <see cref="UpdateDisplayedPredicted"/>. Invalid while nothing was displayed.
    /// </summary>
    QuantumEntityViewTransformData _displayedPredicted;

    /// <summary>
    /// Which transform component the <see cref="QuantumEntityViewTransformHistory"/> records for this view,
    /// <see cref="QuantumEntityViewTransformType.None"/> while not registered anywhere.
    /// Maintained by <see cref="QuantumEntityViewTransformHistory.UpdateRegistration"/>.
    /// </summary>
    internal QuantumEntityViewTransformType TransformHistoryType = QuantumEntityViewTransformType.None;

    /// <summary>
    /// Slot in the predicted registry of the <see cref="QuantumEntityViewTransformHistory"/>, or -1 while not recording predicted ticks.
    /// Maintained by <see cref="QuantumEntityViewTransformHistory.UpdateRegistration"/>.
    /// </summary>
    internal int PredictedHistoryIndex = -1;

    /// <summary>
    /// Slot in the verified registry of the <see cref="QuantumEntityViewTransformHistory"/>, or -1 while not recording verified ticks.
    /// Maintained by <see cref="QuantumEntityViewTransformHistory.UpdateRegistration"/>.
    /// </summary>
    internal int VerifiedHistoryIndex = -1;

    float InterpolationAlpha => _useSnapshotInterpolation ? SnapshotInterpolationTimer.Alpha : Game.InterpolationFactor;
    int InterpolationFrameFrom => SnapshotInterpolationTimer.CurrentFrom;

    /// <summary>
    /// The struct is used to gather all transform and interpolation data to apply new transform data to the entity view.
    /// <see cref="ApplyTransform(ref UpdatePositionParameter)"/>.
    /// </summary>
    public struct UpdatePositionParameter {
      /// <summary>
      /// The new position.
      /// </summary>
      public Vector3 NewPosition;
      /// <summary>
      /// The new rotation.
      /// </summary>
      public Quaternion NewRotation;
      /// <summary>
      /// The un-interpolated position.
      /// </summary>
      public Vector3 UninterpolatedPosition;
      /// <summary>
      /// The un-interpolated rotation.
      /// </summary>
      public Quaternion UninterpolatedRotation;
      /// <summary>
      /// The position error correction.
      /// </summary>
      public Vector3 ErrorVisualVector;
      /// <summary>
      /// The rotation error correction.
      /// </summary>
      public Quaternion ErrorVisualQuaternion;
      /// <summary>
      /// Is there a position error induced by misprediction.
      /// </summary>
      public bool PositionErrorTeleport;
      /// <summary>
      /// Is there a rotation error induced by misprediction.
      /// </summary>
      public bool RotationErrorTeleport;
      /// <summary>
      /// Is this a position teleport.
      /// </summary>
      public bool PositionTeleport;
      /// <summary>
      /// Is this a rotation teleport.
      /// </summary>
      public bool RotationTeleport;
    }

    /// <summary>
    /// Parameter for <see cref="UpdateFromTransform3D(ref UpdateViewParameter)"/> and <see cref="UpdateFromTransform2D(ref UpdateViewParameter)"/>.
    /// </summary>
    public struct UpdateViewParameter {
      /// <summary>
      /// The referenced Quantum Game.
      /// </summary>
      public QuantumGame Game;
      /// <summary>
      /// Use clock aliasing interpolation. 
      /// </summary>
      public Boolean UseClockAliasingInterpolation;
      /// <summary>
      /// Use error correction interpolation
      /// </summary>
      public Boolean UseErrorCorrectionInterpolation;
      /// <summary>
      /// Is the entity just spawning.
      /// </summary>
      public Boolean IsSpawning;
      /// <summary>
      /// Default exponential decay value.
      /// </summary>
      public float DefaultExponentialDecayAlpha;
      /// <summary>
      /// Default exponential decay value for culled entities.
      /// </summary>
      public float DefaultExponentialDecayAlphaCulled;
      /// <summary>
      /// <see cref="QuantumEntityViewInterpolationMode.ExponentialDecay"/> is based on Unity transforms, which can be 
      /// affected by parent RectTransforms during screen changes. This will try to cause a position teleport instead.
      /// </summary>
      public Boolean ScreenDimensionChanged;
    }

    /// <summary>
    /// A callback to override to add custom logic to the initialization of this entity view.
    /// </summary>
    public virtual void OnInitialize() { }
    /// <summary>
    /// A callback to override to add custom logic the activation of this entity view.
    /// </summary>
    /// <param name="frame">Frame</param>
    public virtual void OnActivate(Frame frame) { }
    /// <summary>
    /// A callback to override to add custom logic to the deactivation of this entity view.
    /// </summary>
    public virtual void OnDeactivate() { }
    /// <summary>
    /// A callback to override to add custom logic to the update method.
    /// </summary>
    public virtual void OnUpdateView() { }
    /// <summary>
    /// A callback to override to add custom logic to the late update method.
    /// </summary>
    public virtual void OnLateUpdateView() { }
    /// <summary>
    /// A callback to override to add custom logic when the associate game has changed on the connected <see cref="QuantumEntityViewUpdater"/>.
    /// </summary>
    public virtual void OnGameChanged() { }

    void Initialize(Dictionary<Type, IQuantumViewContext> contexts) {
      if ((ViewFlags & QuantumEntityViewFlags.DisableSearchChildrenForEntityViewComponents) > 0) {
        _viewComponents = GetComponents<IQuantumViewComponent>();
      } else {
        _viewComponents = GetComponentsInChildren<IQuantumViewComponent>(
          includeInactive: (ViewFlags & QuantumEntityViewFlags.DisableSearchInactiveForEntityViewComponents) == 0);
      }

      OnInitialize();

      for (int i = 0; i < _viewComponents.Length; i++) {
        if (_viewComponents[i].IsInitialized == false) {
          _viewComponents[i].Initialize(contexts);
        }
      }
    }

    internal void Activate(QuantumGame game, Frame frame, Dictionary<Type, IQuantumViewContext> contexts) {
      ResetVisualError();

      var updateViewParameter = new UpdateViewParameter {
        Game = game,
        IsSpawning = true,
        DefaultExponentialDecayAlpha = 1.0f,
        DefaultExponentialDecayAlphaCulled = 1.0f,
      };

      if (frame.Has<Transform2D>(EntityRef)) {
        Game = game;
        UpdateFromTransform2D(ref updateViewParameter);
      } else if (frame.Has<Transform3D>(EntityRef)) {
        Game = game;
        UpdateFromTransform3D(ref updateViewParameter);
      }

      ViewContexts = contexts;

      if (_viewComponents == null) {
        Initialize(contexts);
      }

      Game = game;
     
      OnActivate(frame);

      for (int i = 0; i < _viewComponents.Length; i++) {
#if QUANTUM_ENABLE_MIGRATION
        _viewComponents[i].Activate(frame, Game, (QuantumEntityView)this);
#else
        _viewComponents[i].Activate(frame, Game, this);
#endif
      }
    }

    /// <summary>
    /// Whether this view requires the predicted ticks kept by <see cref="QuantumEntityViewTransformHistory"/>
    /// for prediction interpolation.
    /// </summary>
    internal bool UsesPredictedHistory {
      get {
        if ((ViewFlags & QuantumEntityViewFlags.DisableUpdatePosition) != 0) {
          return false;
        }

        switch (InterpolationMode) {
          case QuantumEntityViewInterpolationMode.Prediction:
            return true;
          case QuantumEntityViewInterpolationMode.Auto:
            // prediction while the entity is not culled; without the flag the mode falls back to exponential decay
            return (ViewFlags & QuantumEntityViewFlags.EnableSnapshotInterpolation) != 0;
          default:
            return false;
        }
      }
    }

    /// <summary>
    /// Whether this view requires the verified ticks kept by <see cref="QuantumEntityViewTransformHistory"/>.
    /// <see cref="QuantumEntityViewFlags.EnableSnapshotInterpolation"/> toggles this.
    /// </summary>
    internal bool UsesVerifiedHistory {
      get {
        if ((ViewFlags & QuantumEntityViewFlags.DisableUpdatePosition) != 0) {
          return false;
        }

        return (ViewFlags & QuantumEntityViewFlags.EnableSnapshotInterpolation) != 0;
      }
    }

    /// <summary>
    /// Whether the misprediction error is applied to this view, see <see cref="UpdateUseTransformError"/>.
    /// The setter is only meant for tests, the view update overwrites the value.
    /// </summary>
    internal bool UsesErrorCorrection {
      get => _useErrorCorrectionInterpolation;
      set => _useErrorCorrectionInterpolation = value;
    }

    /// <summary>
    /// The accumulated visual position error that <see cref="UpdateRenderPosition"/> corrects over the following frames, see <see cref="AddVisualError"/>.
    /// </summary>
    internal Vector3 VisualPositionError => _errorVisualVector;

    /// <summary>
    /// Adds a misprediction to the visual error that <see cref="UpdateRenderPosition"/> corrects over the following frames.
    /// </summary>
    internal void AddVisualError(Vector3 positionError, Quaternion rotationError) {
      _errorVisualVector += positionError;
      _errorVisualQuaternion = rotationError * _errorVisualQuaternion;
    }

    /// <summary>
    /// Drops the accumulated visual error and the displayed transform it would be measured against.
    /// </summary>
    internal void ResetVisualError() {
      _errorVisualVector = Vector3.zero;
      _errorVisualQuaternion = Quaternion.identity;
      _displayedPredicted = default;
    }

    /// <summary>
    /// Books the misprediction of the tick displayed since the previous update and makes <paramref name="displayed"/> the new baseline.
    /// <para>
    /// The <see cref="QuantumEntityViewTransformHistory"/> keeps the latest version of that tick once the simulator re-simulated
    /// or verified it, see <see cref="QuantumEntityViewTransformHistory.TryGetPreviousUpdatePredicted"/>. Displayed minus corrected
    /// is added to the visual error, so the view keeps rendering where it was and <see cref="UpdateRenderPosition"/> decays the
    /// offset over the following frames. When the copy holds the same values, e.g. the rollback was skipped or the prediction
    /// was right, the error is zero.
    /// </para>
    /// Called once per rendered frame with the uninterpolated To transform. A view that skips a frame, e.g. while culled,
    /// misses the correction of that tick, the copy is replaced on the next update.
    /// </summary>
    /// <param name="displayed">The uninterpolated predicted transform applied this frame.</param>
    internal void UpdateDisplayedPredicted(in QuantumEntityViewTransformData displayed) {
      if (_useErrorCorrectionInterpolation && _displayedPredicted.IsValid && TransformHistory != null &&
          TransformHistory.TryGetPreviousUpdatePredicted(this, _displayedPredicted.Frame, _displayedPredicted.Type, out var corrected)) {
        _displayedPredicted.GetErrorTo(corrected, out var positionError, out var rotationError);
        AddVisualError(positionError, rotationError);
      }

      _displayedPredicted = displayed;
    }

    internal void GameChanged(QuantumGame game) {
      Game = game;

      // belongs to the previous game's ticks
      ResetVisualError();

      OnGameChanged();

      for (int i = 0; i < _viewComponents.Length; i++) {
        _viewComponents[i].GameChanged(game);
      }
    }

    internal void Deactivate() {
      if (_viewComponents == null) {
        // GameObjects already destroyed
        return;
      }

      for (int i = 0; i < _viewComponents.Length; i++) {
        _viewComponents[i].Deactivate();
      }

      OnDeactivate();

      Game = null;
      EntityViewUpdater = null;
      TransformHistory = null;
      SnapshotInterpolationTimer = null;
      EntityRef = EntityRef.None;
    }

    /// <summary>
    /// Get the type of transform this view has.
    /// </summary>
    /// <returns></returns>
    internal QuantumEntityViewTransformType GetTransformType() {
      if (Game != null && (ViewFlags & QuantumEntityViewFlags.DisableUpdatePosition) == 0) {
        if (Game.Frames.Predicted.Has<Transform2D>(EntityRef)) {
          return QuantumEntityViewTransformType.Transform2D;
        } else if (Game.Frames.Predicted.Has<Transform3D>(EntityRef)) {
          return QuantumEntityViewTransformType.Transform3D;
        }
      }
      return QuantumEntityViewTransformType.None;
    }

    internal void UpdateView(ref UpdateViewParameter updateViewParameter, QuantumEntityViewTransformType transformType) {
      if (Game == null) {
        return;
      }

      // QuantumEntityViewFlags.DisableUpdatePosition resolves to QuantumEntityViewTransformType.None, see GetTransformType
      switch (transformType) {
        case QuantumEntityViewTransformType.Transform2D:
          UpdateFromTransform2D(ref updateViewParameter);
          break;
        case QuantumEntityViewTransformType.Transform3D:
          UpdateFromTransform3D(ref updateViewParameter);
          break;
      }

      if ((ViewFlags & QuantumEntityViewFlags.DisableUpdateView) == 0) {
        OnUpdateView();

        for (int i = 0; i < _viewComponents.Length; i++) {
          if (_viewComponents[i].IsActiveAndEnabled) {
            _viewComponents[i].UpdateView();
          }
        }
      }
    }

    internal void LateUpdateView() {
      if ((ViewFlags & QuantumEntityViewFlags.DisableUpdateView) > 0) {
        return;
      }

      OnLateUpdateView();

      for (int i = 0; i < _viewComponents.Length; i++) {
        if (_viewComponents[i].IsActiveAndEnabled) {
          _viewComponents[i].LateUpdateView();
        }
      }
    }

    /// <summary>
    /// There are two sources how to get the transform 3D data from an entity.
    /// Using the Quantum predicted frames or a snapshot interpolation. Toggle the setting on <see cref="InterpolationMode"/>.
    /// </summary>
    /// <param name="timeRef">Time reference context</param>
    /// <param name="param">Transform parameter to be filled out</param>
    /// <param name="frameNumber">Resulting frame number</param>
    /// <param name="transform">Resulting transform</param>
    /// <param name="isSpawning">Is the entity spawning</param>
    /// <returns>True if data could be retrieved</returns>
    public bool TryGetTransform3DData(
      QuantumEntityViewTimeReference timeRef,
      ref UpdatePositionParameter param,
      out int frameNumber,
      out Transform3D transform,
      bool isSpawning
    ) {
      transform = default;
      frameNumber = 0;

      if (Game == null) {
        return false;
      }

      if (isSpawning == false && _useSnapshotInterpolation) {
        var frameFrom = InterpolationFrameFrom;

        switch (timeRef) {
          case QuantumEntityViewTimeReference.To:
            frameNumber = frameFrom + 1;
            break;
          case QuantumEntityViewTimeReference.From:
            frameNumber = frameFrom;
            break;
          default:
            return false;
        }

        if (TransformHistory != null && TransformHistory.TryGetVerified(this, frameNumber, QuantumEntityViewTransformType.Transform3D, out var data)) {
          transform = data.Transform3D;
          return true;
        }

        return false;
      } else {
        switch (timeRef) {
          case QuantumEntityViewTimeReference.To:
            frameNumber = Game.Frames.Predicted.Number;
            return Game.Frames.Predicted.TryGet(EntityRef, out transform);
          case QuantumEntityViewTimeReference.From: 
            frameNumber = Game.Frames.Predicted.Number - 1;
            if (TransformHistory != null && TransformHistory.TryGetPredicted(this, frameNumber, QuantumEntityViewTransformType.Transform3D, out var data)) {
              transform = data.Transform3D;
              return true;
            }
            return false;
          default:
            return false;
        }
      }
    }

    /// <summary>
    /// Apply new transform 3D data and interpolation.
    /// </summary>
    /// <param name="parameter">Parameter</param>
    public void UpdateFromTransform3D(ref UpdateViewParameter parameter) {
      if (parameter.Game == null)
        return;

      UpdateUseSnapshotInterpolation();
      UpdateUseTransformError(ref parameter);

      var param = new UpdatePositionParameter();

      if (TryGetTransform3DData(QuantumEntityViewTimeReference.To, ref param, out var frameNumber,
        out var transform, parameter.IsSpawning) == false) {
        return;
      }

      param.NewPosition = transform.Position.ToUnityVector3();
      param.NewRotation = transform.Rotation.ToUnityQuaternion();

      param.PositionTeleport = transform.PositionTeleportFrame == frameNumber;
      param.RotationTeleport = transform.RotationTeleportFrame == frameNumber;

      param.UninterpolatedPosition = param.NewPosition;
      param.UninterpolatedRotation = param.NewRotation;

      switch (InterpolationMode) {
        case QuantumEntityViewInterpolationMode.ExponentialDecay:
          if (TeleportWhenScreenChanged && parameter.ScreenDimensionChanged) {
            param.PositionTeleport = true;
          }
          RunExponentialDecayInterpolation(
              Game.Frames.Predicted.IsCulled(EntityRef) ? 
              parameter.DefaultExponentialDecayAlphaCulled :
              parameter.DefaultExponentialDecayAlpha, ref param);

          break;

        default:
          var fromFound = TryGetTransform3DData(QuantumEntityViewTimeReference.From, ref param, out var prevFrameNumber,
            out var prevTransform, parameter.IsSpawning);
          if (fromFound) {
            if (parameter.UseClockAliasingInterpolation) {
              var prevPosition = prevTransform.Position.ToUnityVector3();
              var prevRotation = prevTransform.Rotation.ToUnityQuaternion();

              param.NewPosition = Vector3.Lerp(prevPosition, param.NewPosition, InterpolationAlpha);
              param.NewRotation = Quaternion.Slerp(prevRotation, param.NewRotation, InterpolationAlpha);
            }
          }

          if (_useSnapshotInterpolation == false) {
            UpdateDisplayedPredicted(QuantumEntityViewTransformData.From3D(frameNumber, transform));
          }

          UpdateRenderPosition(ref param);

          break;
      }
    }

    /// <summary>
    /// There are two sources how to get the transform 3D data from an entity.
    /// Using the Quantum predicted frames or a snapshot interpolation. Toggle the setting on <see cref="InterpolationMode"/>.
    /// </summary>
    /// <param name="timeRef">Time reference context</param>
    /// <param name="param">Transform parameter to be filled out</param>
    /// <param name="frameNumber">Resulting frame number</param>
    /// <param name="transform">Resulting transform</param>
    /// <param name="transformVertical">Transform vertical component</param>
    /// <param name="hasVertical">Has a transform vertical 2D component</param>
    /// <param name="isSpawning">Is the entity spawning</param>
    /// <returns>True if data could be retrieved</returns>
    /// <returns></returns>
    public bool TryGetTransform2DData(
      QuantumEntityViewTimeReference timeRef,
      ref UpdatePositionParameter param,
      out int frameNumber,
      out Transform2D transform,
      out Transform2DVertical transformVertical,
      out bool hasVertical,
      bool isSpawning
    ) {
      transform = default;
      transformVertical = default;
      frameNumber = 0;
      hasVertical = false;

      if (Game == null) {
        return false;
      }

      if (isSpawning == false && _useSnapshotInterpolation) {
        var frameFrom = InterpolationFrameFrom;

        switch (timeRef) {
          case QuantumEntityViewTimeReference.To:
            frameNumber = frameFrom + 1;
            break;
          case QuantumEntityViewTimeReference.From:
            frameNumber = frameFrom;
            break;
          default:
            return false;
        }

        if (TransformHistory != null && TransformHistory.TryGetVerified(this, frameNumber, QuantumEntityViewTransformType.Transform2D, out var data)) {
          transform = data.Transform2D;
          transformVertical = data.Transform2DVertical;
          hasVertical = data.Has2DVertical;
          return true;
        }

        return false;
      } else {
        switch (timeRef) {
          case QuantumEntityViewTimeReference.To:
            frameNumber = Game.Frames.Predicted.Number;
            hasVertical = Game.Frames.Predicted.TryGet(EntityRef, out transformVertical);
            return Game.Frames.Predicted.TryGet(EntityRef, out transform);
          case QuantumEntityViewTimeReference.From:
            frameNumber = Game.Frames.Predicted.Number - 1;
            if (TransformHistory != null && TransformHistory.TryGetPredicted(this, frameNumber, QuantumEntityViewTransformType.Transform2D, out var data)) {
              transform = data.Transform2D;
              transformVertical = data.Transform2DVertical;
              hasVertical = data.Has2DVertical;
              return true;
            }
            return false;
          default:
            return false;
        }
      }
    }

    private void UpdateUseSnapshotInterpolation() {
      if (Game == null) {
        return;
      }

      _useSnapshotInterpolation = false;
      if ((ViewFlags & QuantumEntityViewFlags.EnableSnapshotInterpolation) == QuantumEntityViewFlags.EnableSnapshotInterpolation) {
        var culled = Game.Frames.Predicted.IsCulled(EntityRef);
        _useSnapshotInterpolation = InterpolationMode == QuantumEntityViewInterpolationMode.SnapshotInterpolation ||
                                    (culled && InterpolationMode == QuantumEntityViewInterpolationMode.Auto);
      } else {
        // Issue a warning when the EnableSnapshotInterpolation flag is missing and disable the mode
        if (InterpolationMode == QuantumEntityViewInterpolationMode.SnapshotInterpolation ||
            InterpolationMode == QuantumEntityViewInterpolationMode.Auto) {
#if DEBUG
          Log.Warn($"EntityView {name} InterpolationMode {InterpolationMode} is only supported when the QuantumEntityViewFlags.EnableSnapshotInterpolation is enabled, setting Interpolation mode to Exponential Decay");
#endif
          InterpolationMode = QuantumEntityViewInterpolationMode.ExponentialDecay;
        }
      }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static float CalculateExponentialDecay(float smoothTime) => 1.0f - Mathf.Exp(-Time.unscaledDeltaTime / smoothTime);

    private void RunExponentialDecayInterpolation(float defaultExponentialDecay, ref UpdatePositionParameter param) {
      if (OverrideSmoothTime) {
        ExponentialAlpha = CalculateExponentialDecay(SmoothTime);
      } else {
        ExponentialAlpha = defaultExponentialDecay;
      }

      param.NewPosition = Vector3.Lerp(transform.position, param.UninterpolatedPosition, ExponentialAlpha);
      param.NewRotation = Quaternion.Slerp(transform.rotation, param.UninterpolatedRotation, ExponentialAlpha);
      param.ErrorVisualQuaternion = Quaternion.identity;

      using (HostProfiler.Markers.EntityViewApplyTransform()) {
        ApplyTransform(ref param);
      }
    }

    /// <summary>
    /// Apply new transform 2D data and interpolation.
    /// </summary>
    /// <param name="parameter">Parameter</param>
    public void UpdateFromTransform2D(ref UpdateViewParameter parameter) {
      if (parameter.Game == null)
        return;

      var param = new UpdatePositionParameter();

      UpdateUseSnapshotInterpolation();
      UpdateUseTransformError(ref parameter);

      if (TryGetTransform2DData(QuantumEntityViewTimeReference.To, ref param, out var frameNumber,
        out var transform, out var transformVertical, out var hasVertical, parameter.IsSpawning) == false)
      {
        return;
      }

      param.NewPosition = transform.Position.ToUnityVector3();
      param.NewRotation = transform.Rotation.ToUnityQuaternion();

      param.PositionTeleport = transform.PositionTeleportFrame == frameNumber;
      param.RotationTeleport = transform.RotationTeleportFrame == frameNumber;

      if (hasVertical) {
#if QUANTUM_XY
        param.NewPosition.z = -transformVertical.Position.AsFloat;
#else
        param.NewPosition.y = transformVertical.Position.AsFloat;
#endif
      }

      param.UninterpolatedPosition = param.NewPosition;
      param.UninterpolatedRotation = param.NewRotation;

      switch (InterpolationMode) {
        case QuantumEntityViewInterpolationMode.ExponentialDecay:
          if (TeleportWhenScreenChanged && parameter.ScreenDimensionChanged) {
            param.PositionTeleport = true;
          }
          RunExponentialDecayInterpolation(
            Game.Frames.Predicted.IsCulled(EntityRef) ?
            parameter.DefaultExponentialDecayAlphaCulled :
            parameter.DefaultExponentialDecayAlpha, ref param);

          break;

        default:
          if (TryGetTransform2DData(QuantumEntityViewTimeReference.From, ref param, out var prevFrameNumber,
            out var prevTransform, out var prevTransformVertical, out var prevHasVertical, parameter.IsSpawning)) {
            if (parameter.UseClockAliasingInterpolation) {
              var prevPosition = prevTransform.Position.ToUnityVector3();
              var prevRotation = prevTransform.Rotation.ToUnityQuaternion();
              if (prevHasVertical) {
#if QUANTUM_XY
                prevPosition.z = -prevTransformVertical.Position.AsFloat;
#else
                prevPosition.y = prevTransformVertical.Position.AsFloat;
#endif
              }

              param.NewPosition = Vector3.Lerp(prevPosition, param.NewPosition, InterpolationAlpha);
              param.NewRotation = Quaternion.Slerp(prevRotation, param.NewRotation, InterpolationAlpha);
            }
          }

          if (_useSnapshotInterpolation == false) {
            UpdateDisplayedPredicted(QuantumEntityViewTransformData.From2D(frameNumber, transform, hasVertical, transformVertical));
          }

          UpdateRenderPosition(ref param);

          break;
      }
    }

    /// <summary>
    /// Whether the misprediction error is applied: only in prediction mode, snapshot interpolation and exponential decay
    /// have no error to correct. Otherwise the accumulated error is dropped, so a mode switch does not replay it.
    /// </summary>
    void UpdateUseTransformError(ref UpdateViewParameter parameter) {
      _useErrorCorrectionInterpolation = parameter.UseErrorCorrectionInterpolation
        && _useSnapshotInterpolation == false
        && InterpolationMode != QuantumEntityViewInterpolationMode.ExponentialDecay;

      if (_useErrorCorrectionInterpolation == false) {
        ResetVisualError();
      }
    }

    void UpdateRenderPosition(ref UpdatePositionParameter param) {
      var positionCorrectionRate = ErrorCorrectionRateMin;
      var rotationCorrectionRate = ErrorCorrectionRateMin;

      var positionErrorTeleport = false;
      var rotationErrorTeleport = false;

      // if we're going over teleport distance, we should just teleport
      var positionErrorMagnitude = _errorVisualVector.magnitude;
      if (positionErrorMagnitude > ErrorPositionTeleportDistance) {
        positionErrorTeleport = true;
        _errorVisualVector = Vector3.zero;
        // we need to revert the alias interpolation when detecting a visual teleport
        param.NewPosition = param.UninterpolatedPosition;
      } else {
        var blendDiff = ErrorPositionBlendEnd - ErrorPositionBlendStart;
        var blendRate = Mathf.Clamp01((positionErrorMagnitude - ErrorPositionBlendStart) / blendDiff);
        positionCorrectionRate = Mathf.Lerp(ErrorCorrectionRateMin, ErrorCorrectionRateMax, blendRate);
      }

      var quatDot = Quaternion.Dot(_errorVisualQuaternion, Quaternion.identity);
      // ensuring we stay within acos domain
      quatDot = Mathf.Clamp(quatDot, -1, 1);

      // angle, in radians, between the two quaternions
      var rotationErrorMagnitude = Mathf.Acos(quatDot) * 2.0f;
      if (rotationErrorMagnitude > ErrorRotationTeleportDistance) {
        rotationErrorTeleport = true;
        _errorVisualQuaternion = Quaternion.identity;
        param.NewRotation = param.UninterpolatedRotation;
      } else {
        var blendDiff = ErrorRotationBlendEnd - ErrorRotationBlendStart;
        var blendRate = Mathf.Clamp01((rotationErrorMagnitude - ErrorRotationBlendStart) / blendDiff);
        rotationCorrectionRate = Mathf.Lerp(ErrorCorrectionRateMin, ErrorCorrectionRateMax, blendRate);
      }

      // apply new position (+ potential error correction)
      param.ErrorVisualVector = _errorVisualVector;
      param.ErrorVisualQuaternion = _errorVisualQuaternion;
      param.PositionErrorTeleport = positionErrorTeleport;
      param.RotationErrorTeleport = rotationErrorTeleport;

      using (HostProfiler.Markers.EntityViewApplyTransform()) {
        ApplyTransform(ref param);
      }

      // reduce position error
      var positionCorrectionMultiplier = 1f - (Time.deltaTime * positionCorrectionRate);
      var positionCorrectionAmount = _errorVisualVector * positionCorrectionMultiplier;
      if (positionCorrectionAmount.magnitude < ErrorPositionMinCorrection) {
        UpdateMinPositionCorrection(positionCorrectionMultiplier, positionCorrectionAmount);
      } else {
        _errorVisualVector *= positionCorrectionMultiplier;
      }

      // reduce rotation error
      _errorVisualQuaternion = Quaternion.Slerp(_errorVisualQuaternion, Quaternion.identity,
        Time.deltaTime * rotationCorrectionRate);
    }

    /// <summary>
    /// The method to override to apply the final position and rotation interpolation to the view transform.
    /// </summary>
    /// <param name="param"></param>
    protected virtual void ApplyTransform(ref UpdatePositionParameter param) {
      Vector3 newPosition;
      if (param.PositionTeleport) {
        newPosition = param.UninterpolatedPosition;
      } else {
        newPosition = param.NewPosition + param.ErrorVisualVector;
      }

      Quaternion newRotation;
      if (param.RotationTeleport) {
        newRotation = param.UninterpolatedRotation;
      } else {
        newRotation = param.ErrorVisualQuaternion * param.NewRotation;
      }

      if ((ViewFlags & QuantumEntityViewFlags.UseCachedTransform) > 0) {
        // Override this in subclass to change how the new position is applied to the transform.
        Transform.position = newPosition;

        // Unity's quaternion multiplication is equivalent to applying rhs then lhs (despite their doc saying the opposite)
        Transform.rotation = newRotation;
      } else {
        // Override this in subclass to change how the new position is applied to the transform.
        transform.position = newPosition;

        // Unity's quaternion multiplication is equivalent to applying rhs then lhs (despite their doc saying the opposite)
        transform.rotation = newRotation;
      }
    }

    void UpdateMinPositionCorrection(float positionCorrectionMultiplier, Vector3 positionCorrectionAmount) {
      if (_errorVisualVector.x == 0f && _errorVisualVector.y == 0f && _errorVisualVector.z == 0f) {
        return;
      }

      // calculate normalized vector
      var normalized = _errorVisualVector.normalized;

      // store signs so we know when we flip an axis
      var xSign = _errorVisualVector.x >= 0f;
      var ySign = _errorVisualVector.y >= 0f;
      var zSign = _errorVisualVector.z >= 0f;

      // subtract vector by normalized*ErrorPositionMinCorrection
      _errorVisualVector -= (normalized * ErrorPositionMinCorrection);

      // if sign flipped it means we passed zero
      if (xSign != (_errorVisualVector.x >= 0f)) {
        _errorVisualVector.x = 0f;
      }

      if (ySign != (_errorVisualVector.y >= 0f)) {
        _errorVisualVector.y = 0f;
      }

      if (zSign != (_errorVisualVector.z >= 0f)) {
        _errorVisualVector.z = 0f;
      }
    }

    #region Legacy

    [Obsolete("Use UpdateFromTransform3D(UpdateViewParameter) instead")]
    public void UpdateFromTransform3D(QuantumGame game, Boolean useClockAliasingInterpolation, Boolean useErrorCorrectionInterpolation, bool isSpawning) {
      var updateViewParameter = new UpdateViewParameter {
        Game = game,
        UseClockAliasingInterpolation = useClockAliasingInterpolation,
        UseErrorCorrectionInterpolation = useErrorCorrectionInterpolation,
        IsSpawning = isSpawning,
        DefaultExponentialDecayAlpha = 1.0f,
        DefaultExponentialDecayAlphaCulled = 1.0f,
      };
      UpdateFromTransform3D(ref updateViewParameter);
    }

    [Obsolete("Use UpdateFromTransform3D(UpdateViewParameter) instead")]
    public void UpdateFromTransform2D(QuantumGame game, Boolean useClockAliasingInterpolation, Boolean useErrorCorrectionInterpolation, bool isSpawning) {
      var updateViewParameter = new UpdateViewParameter {
        Game = game,
        UseClockAliasingInterpolation = useClockAliasingInterpolation,
        UseErrorCorrectionInterpolation = useErrorCorrectionInterpolation,
        IsSpawning = isSpawning,
        DefaultExponentialDecayAlpha = 1.0f,
        DefaultExponentialDecayAlphaCulled = 1.0f,
      };
      UpdateFromTransform2D(ref updateViewParameter);
    }

    #endregion
  }
#if !QUANTUM_ENABLE_MIGRATION
} // namespace Quantum
#endif