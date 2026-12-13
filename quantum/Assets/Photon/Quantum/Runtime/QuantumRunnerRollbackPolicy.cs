namespace Quantum {
  using Photon.Deterministic;
  using System;
  using UnityEngine;

  /// <summary>
  /// A ruleset that controls how the simulator spends its per-update budget between verified ticks, 
  /// prediction rollbacks and predicted ticks.
  /// Attach to a scene object; applies itself to <see cref="QuantumRunner.Default"/>.
  /// Use this script to optimize worst case rollback performance in online mode.
  /// Verify results by running the graph profiler.
  /// </summary>
  public class QuantumRunnerRollbackPolicy : QuantumMonoBehaviour {
    /// <summary>
    /// Pre-defined rule sets.
    /// </summary>
    public enum PolicyMode {
      /// <summary>
      /// Balanced between performance and prediction depth.
      /// </summary>
      Balanced,
      /// <summary>
      /// Updates the prediction more frequently.
      /// </summary>
      Accurate,
      /// <summary>
      /// Best performance by doing rollbacks less often.
      /// </summary>
      Performance,
      /// <summary>
      /// Customize the values.
      /// </summary>
      Custom
    }

    /// <summary>
    /// Simulator context rule data.
    /// </summary>
    [Serializable]
    public struct SimulatorContextRuleData {
      /// <summary>
      /// Limit how many verified frames per update are computed.
      /// This value is added to the average verified frames per render update 
      /// to give headroom for deferred rollbacks.
      /// </summary>
      [InlineHelp, Range(1, 10)]
      public int VerifiedPerUpdateOffset;
      /// <summary>
      /// Force a rollback if the last rollback is at least this number of verified ticks ago.
      /// </summary>
      [InlineHelp, Range(2, 10)]
      public int MaximumRollbackAge;
    }

    internal readonly static SimulatorContextRuleData[] Presets = new SimulatorContextRuleData[3] {
      new() { VerifiedPerUpdateOffset  = 2, MaximumRollbackAge = 6 },
      new() { VerifiedPerUpdateOffset  = 3, MaximumRollbackAge = 7 },
      new() { VerifiedPerUpdateOffset  = 4, MaximumRollbackAge = 8 }
    };

    /// <summary>
    /// Selected policy mode.
    /// </summary>
    [InlineHelp]
    public PolicyMode Mode;
    /// <summary>
    /// Simulator context rules settings.
    /// </summary>
    [InlineHelp, DrawIf("Mode", (int)PolicyMode.Custom)]
    public SimulatorContextRuleData Settings = new SimulatorContextRuleData { VerifiedPerUpdateOffset = 2, MaximumRollbackAge = 6 };

    private const int MaxQueuedVerifiedFactor = 3;
    private float _movingAverage;
    private int _movingAvgCount;
    private const int AvgWindowSize = 30;

    void OnEnable() {
      if (Mode < PolicyMode.Custom) {
        Settings = Presets[(int)Mode];
      }

      QuantumCallback.Subscribe(this, (CallbackBeforeSimulationStage callback) => OnBeforeSimulationStage(callback.SimulatorContext, callback.Game));
    }

    void OnDisable() {
      QuantumCallback.UnsubscribeListener(this);
    }

    void OnValidate() {
      if (Mode < PolicyMode.Custom) {
        Settings = Presets[(int)Mode];
      }
    }

    void OnBeforeSimulationStage(SimulatorContext simContext, QuantumGame game) {
      if (simContext.Stage == SimulatorStage.BeforeVerification) {
        // update the render time moving average used to scale how many ticks to verify
        if (_movingAvgCount < AvgWindowSize) {
          _movingAvgCount++;
        }

        var sample = Mathf.Min(Time.unscaledDeltaTime, Time.maximumDeltaTime);
        _movingAverage += (sample - _movingAverage) / _movingAvgCount;

        // set TicksToVerify to keep up with a slow update rate
        var framesPerUpdate = _movingAverage / (1f / game.Session.SimulationRate);
        // ceil so a partial tick of render time always counts as a full tick of pace
        var maxVerifiedPerUpdate = Mathf.CeilToInt(framesPerUpdate) + Mathf.Max(1, Settings.VerifiedPerUpdateOffset);

        // skip optimizations and disable predictions if queued too many verified frames 
        var verifiedMissing = simContext.MaxVerifiableTick - simContext.VerifiedFromTick;
        if (verifiedMissing > maxVerifiedPerUpdate * MaxQueuedVerifiedFactor) {
          simContext.TicksToVerify = verifiedMissing;
          simContext.SkipPrediction = true;
          return;
        }
        
        simContext.TicksToVerify = maxVerifiedPerUpdate;

        // how far the predicted state's base lags behind the latest verified state
        var rollbackAge = simContext.VerifiedFromTick - simContext.LatestVerifiedRolledBackTo;

        if (rollbackAge >= Settings.MaximumRollbackAge) {
          // disable verifications, so predictions can catch up
          simContext.TicksToVerify = 0;
        }
      }

      if (simContext.Stage == SimulatorStage.BeforePrediction) {
        // skip rollback if any tick was verified
        if (simContext.TicksVerified > 0) {
          simContext.SkipPredictionRollbackIfPossible = true;
        }
      }
    }
  }
}