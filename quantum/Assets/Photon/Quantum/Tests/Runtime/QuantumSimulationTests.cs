namespace Quantum.Simulation.Tests {
  using Photon.Deterministic;
  using Quantum.Testing;
  using NUnit.Framework;
  using Assert = NUnit.Framework.Assert;

  public unsafe class SimulationTests {
    [Test]
    public void AddPlayer_IsAppliedInTheNextStep() {
      using var emulator = FrameEmulator.Create(new Core.PlayerConnectedSystem());

      var frame = emulator.Frame;

      // add a player and input
      var runtimePlayer = new RuntimePlayer { PlayerNickname = "Player0" };
      emulator.AddPlayer(0, runtimePlayer);
      emulator.SetInput(0, default);

      Assert.That(frame.GetPlayerData(0), Is.Null);
      Assert.That(frame.PlayerConnectedCount, Is.EqualTo(0));

      emulator.Step();

      Assert.That(frame.GetPlayerData(0), Is.SameAs(runtimePlayer));
      Assert.That(frame.GetPlayerData(0).PlayerNickname, Is.EqualTo("Player0"));
      Assert.That(frame.PlayerConnectedCount, Is.EqualTo(1));

      // GetRawInput() is engine API, the typed GetPlayerInput() only exists after the Qtn codegen ran
      var input = frame.GetRawInput(0);
      Assert.That(input != null, "no input for player 0");
    }

    [Test]
    public void Rigidbody_FallsOntoPlane() {
      using var emulator = FrameEmulator.Create(
        map: AssetObject.Create<Map>(), 
        systems: new Core.PhysicsSystem3D());
      
      var frame = emulator.Frame;

      // make sure Default <-> Default collision is enabled
      frame.PhysicsSceneSettings->Layers[0] |= 1 << 0;

      // a static 20x20 plane at y = 0
      var planeEntity = frame.Create();
      frame.Add(planeEntity, Transform3D.Create(new FPVector3(0, -FP._0_50, 0)));
      frame.Add(planeEntity, PhysicsCollider3D.Create(frame, Shape3D.CreateBox(new FPVector3(FP._10, FP._0_50, FP._10))));

      // a dynamic ball two units above the planeEntity
      var ballEntity = frame.Create();
      frame.Add(ballEntity, Transform3D.Create(new FPVector3(0, FP._2, 0)));
      frame.Add(ballEntity, PhysicsCollider3D.Create(frame, Shape3D.CreateSphere(FP._0_50)));
      frame.Add(ballEntity, PhysicsBody3D.CreateDynamic(FP._1));

      // two seconds at 64 Hz
      emulator.Step(128);

      // resting on the planeEntity: the center is one radius above it, minus the penetration allowance
      var expected = FP._0_50 - frame.SimulationConfig.Physics.PenetrationAllowance;
      var y = frame.Get<Transform3D>(ballEntity).Position.Y;
      Assert.That(FPMath.Abs(y - expected) <= FP.EN2, $"ballEntity at y {y}, expected {expected}");
    }
  }
}