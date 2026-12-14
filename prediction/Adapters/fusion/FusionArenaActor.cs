using Fusion;

namespace PredictionBench
{
    // ArenaActor and ArenaShot as Fusion networks them.
    public struct FusionActorState : INetworkStruct
    {
        public int x, z, vx, vz, buttons, aim, health, wait, kills, deaths, lastSequence, shots;
        public ArenaActor ToCommon() => new ArenaActor { x = x, z = z, vx = vx, vz = vz, buttons = buttons, aim = aim, health = health, wait = wait,
            kills = kills, deaths = deaths, lastSequence = lastSequence, shots = shots };
        public static FusionActorState From(in ArenaActor a) => new FusionActorState { x = a.x, z = a.z, vx = a.vx, vz = a.vz, buttons = a.buttons, aim = a.aim, health = a.health, wait = a.wait,
            kills = a.kills, deaths = a.deaths, lastSequence = a.lastSequence, shots = a.shots };
    }

    public struct FusionShotState : INetworkStruct
    {
        public int x, z, aim, life, owner;
        public ArenaShot ToCommon() => new ArenaShot { x = x, z = z, aim = aim, life = life, owner = owner };
        public static FusionShotState From(in ArenaShot s) => new FusionShotState { x = s.x, z = s.z, aim = s.aim, life = s.life, owner = s.owner };
    }

    public struct FusionArenaState : INetworkStruct
    {
        public FusionActorState actor;
        public FusionShotState shot0, shot1, shot2; // ArenaRules.Slots
    }

    // One actor of the arena and the shots it has in flight. FusionArenaWorld plays the tick.
    public class FusionArenaActor : NetworkBehaviour
    {
        [Networked] public int Index { get; set; }
        [Networked] public ref FusionArenaState State => ref MakeRef<FusionArenaState>();

        public override void Spawned()
        {
            // A client simulates what it has input authority over. This has it predict everyone else too.
            if (Object.IsProxy) Runner.SetIsSimulated(Object, true);
            FusionArenaWorld.Actors[Index] = this;
        }

        public override void Despawned(NetworkRunner runner, bool hasState)
        {
            for (var i = 0; i < FusionArenaWorld.Actors.Length; i++)
                if (FusionArenaWorld.Actors[i] == this) FusionArenaWorld.Actors[i] = null;
        }

        public override void FixedUpdateNetwork()
        {
            if (!GetInput(out FusionDriveInput input)) return;
            ref var actor = ref State.actor;
            if (PredictionWorkload.Sampling && input.sequence > actor.lastSequence) PredictionWorkload.AppliedInputs++;
            ArenaRules.Command(ref actor.lastSequence, ref actor.buttons, input.sequence, input.x, input.z);
        }
    }
}
