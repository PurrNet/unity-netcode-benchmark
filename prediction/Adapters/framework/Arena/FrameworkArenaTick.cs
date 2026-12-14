using PurrNet.Simulation;

namespace PredictionBench
{
    // A shot in flight, an entity of its own with no GameObject.
    public struct FrameworkArenaShot : IComponent
    {
        public int x, z, aim, life, owner;
        public int victim; // Whom it hit this tick, its last; -1: nobody
        public FrameworkArenaLife target;
        public bool killed;
    }

    // A tick of the arena, in the order it runs. What a phase reads of others is never what it writes, so each runs its
    // actors on every core. ArenaWorld is the same over arrays.
    public partial class FrameworkArena
    {
        [Simulate, With(typeof(Owner))]
        static void Command(FrameworkArenaPilot pilot, in FrameworkDriveInput input)
        {
            if (input.sequence <= pilot.lastSequence) return;
            pilot.lastSequence = input.sequence;
            pilot.buttons = ArenaRules.Buttons(input.x, input.z);
        }

        [Simulate]
        static void Begin(FrameworkArena arena)
        {
            if (Actors == 0) return;
            var there = 0;
            var done = 0;
            foreach (var pilot in Match.FindAll<FrameworkArenaPilot>())
            {
                there++;
                if ((pilot.buttons & ArenaRules.Stop) != 0) done++;
            }
            Running = there == Actors &&
                (Until > 0 ? Tick < Until : done < Players);
        }

        [Simulate]
        static void Script(FrameworkArenaPilot pilot, in FrameworkArenaBody body)
        {
            if (!Running || Until == 0 || body.index >= Players) return;
            pilot.buttons = ArenaRules.Scripted(body.index, Tick);
        }

        [Simulate]
        static void Think(FrameworkArenaPilot pilot, in FrameworkArenaBody body)
        {
            if (!Running || body.tile < 0 || body.index < Players) return;
            if (!ArenaRules.Thinks(body.index, Tick)) return;
            int best = int.MaxValue, target = -1, toX = 0, toZ = 0;
            for (var z = -ArenaRules.Sight; z <= ArenaRules.Sight; z++)
            for (var x = -ArenaRules.Sight; x <= ArenaRules.Sight; x++)
            {
                var tile = ArenaRules.TileNear(body.x, body.z, x, z, Side);
                foreach (var other in Match.FindAll<FrameworkArenaBody>())
                {
                    if (other.tile != tile || other.index == body.index) continue;
                    int dx = other.x - body.x, dz = other.z - body.z;
                    if (!ArenaRules.Nearer(dx, dz, other.index, best, target)) continue;
                    best = ArenaRules.Away(dx, dz);
                    target = other.index;
                    toX = dx;
                    toZ = dz;
                }
            }
            pilot.buttons = ArenaRules.Thought(body.index, Tick, target >= 0, toX, toZ);
        }

        [Simulate]
        static void Aim(FrameworkArenaPilot pilot, in FrameworkArenaBody body)
        {
            if (Running && body.tile >= 0) pilot.aim = ArenaRules.Aim(pilot.buttons, pilot.aim);
        }

        [Simulate]
        static void Move(FrameworkArenaBody body, in FrameworkArenaPilot pilot)
        {
            if (!Running || body.tile < 0) return;
            ArenaRules.Move(ref body.x, ref body.z, ref body.vx, ref body.vz, pilot.buttons, Side);
            body.tile = ArenaRules.TileOf(body.x, body.z, Side);
        }

        [Simulate]
        static void Separate(FrameworkArenaPush push, in FrameworkArenaBody body)
        {
            push.x = 0;
            push.z = 0;
            if (!Running || body.tile < 0) return;
            for (var z = -1; z <= 1; z++)
            for (var x = -1; x <= 1; x++)
            {
                var tile = body.tile + z * Side + x; // Nobody stands on the outermost tiles
                foreach (var other in Match.FindAll<FrameworkArenaBody>())
                {
                    if (other.tile != tile || other.index == body.index) continue;
                    ArenaRules.Push(body.x - other.x, body.z - other.z, body.index < other.index, ref push.x, ref push.z);
                }
            }
        }

        [Simulate]
        static void Pushed(FrameworkArenaBody body, in FrameworkArenaPush push)
        {
            if (!Running || body.tile < 0) return;
            ArenaRules.Pushed(ref body.x, ref body.z, push.x, push.z, Side);
            body.tile = ArenaRules.TileOf(body.x, body.z, Side);
        }

        [Simulate]
        static void Fly(ref FrameworkArenaShot shot, Entity entity)
        {
            if (!Running) return;
            if (!ArenaRules.Fly(ref shot.x, ref shot.z, shot.aim, ref shot.life, Side))
            {
                entity.Destroy();
                return;
            }
            var victim = int.MaxValue;
            int toX = (shot.x + ArenaRules.Radius) / ArenaRules.Tile, toZ = (shot.z + ArenaRules.Radius) / ArenaRules.Tile;
            for (var z = (shot.z - ArenaRules.Radius) / ArenaRules.Tile; z <= toZ; z++)
            for (var x = (shot.x - ArenaRules.Radius) / ArenaRules.Tile; x <= toX; x++)
            {
                var tile = z * Side + x;
                foreach (var body in Match.FindAll<FrameworkArenaBody>())
                {
                    if (body.tile != tile || body.index >= victim) continue;
                    if (!ArenaRules.Hits(shot.x, shot.z, shot.owner, body.index, body.x, body.z)) continue;
                    victim = body.index;
                    shot.target = body.GetComponent<FrameworkArenaLife>();
                }
            }
            if (victim == int.MaxValue) return;
            shot.victim = victim;
            entity.Destroy();
        }

        [Simulate]
        static void Hit(FrameworkArenaLife life, in FrameworkArenaBody body)
        {
            life.hits = 0;
            if (!Running || body.tile < 0) return;
            foreach (var shot in Match.FindAll<FrameworkArenaShot>())
                if (shot.victim == body.index) life.hits++;
        }

        [Simulate]
        static void Kill(ref FrameworkArenaShot shot)
        {
            if (shot.target == null) return;
            shot.killed = ArenaRules.Kills(shot.target.health, shot.target.hits);
        }

        [Simulate]
        static void Finish(FrameworkArenaLife life, FrameworkArenaBody body, in FrameworkArenaPilot pilot)
        {
            if (!Running) return;
            foreach (var shot in Match.FindAll<FrameworkArenaShot>())
                if (shot.killed && shot.owner == body.index) life.kills++;
            switch (ArenaRules.Finish(ref life.health, ref life.wait, ref life.deaths, ref life.shots, pilot.buttons, life.hits))
            {
                case ArenaRules.Died:
                    body.tile = -1;
                    break;
                case ArenaRules.Reborn:
                    body.vx = 0;
                    body.vz = 0;
                    ArenaRules.SpawnPoint(body.index, life.deaths, Side, out body.x, out body.z);
                    body.tile = ArenaRules.TileOf(body.x, body.z, Side);
                    break;
                case ArenaRules.Fired:
                    Match.Spawn(new FrameworkArenaShot { x = body.x, z = body.z, aim = pilot.aim,
                        life = ArenaRules.ShotLife, owner = body.index, victim = -1 });
                    break;
            }
        }

        [Simulate]
        static void End(FrameworkArena arena)
        {
            if (Running) Tick++;
        }
    }
}
