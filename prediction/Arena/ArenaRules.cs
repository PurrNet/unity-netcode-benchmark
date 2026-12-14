using System;

namespace PredictionBench
{
    // The arena's rules, as every solution plays them: a top-down shooter in whole numbers, 512 units to a metre, which
    // needs no engine's mathematics or physics. Each phase of a tick reads only what the phase before it left, and adds up
    // or picks the lowest index, so that no order of the actors, and no number of threads, can change a result.
    //
    // FishNet, Fusion and PurrDiction run this very code. The Framework's and Quantum's simulations are the same written
    // in their own C#, `framework-search` is the Framework's by its searches, and ArenaCheck compares what they come to with this, tick by tick (prediction/README.md, The arena).
    [Serializable]
    public struct ArenaActor
    {
        public int x, z, vx, vz;
        public int buttons, aim;    // Held since the last command or thought; the way it last went, as buttons
        public int health, wait;    // Wait: ticks to the next shot, or to the next life while health is 0
        public int kills, deaths, lastSequence, shots;
    }

    [Serializable]
    public struct ArenaShot
    {
        public int x, z, aim, life, owner; // Life: ticks left; 0 is no shot
    }

    public static class ArenaRules
    {
        public const int Tile = 1024, Radius = 180, TopSpeed = 48, Acceleration = 6;
        public const int Health = 100, Damage = 25, ShotSpeed = 160, ShotLife = 40, ShotWait = 15, RespawnWait = 90;
        public const int Sight = 3;         // Tiles a bot looks each way
        public const int ThinkEvery = 8;    // Ticks between a bot's thoughts
        public const int Slots = 3;         // Shots of one actor in flight at most: ShotLife / ShotWait, rounded up
        public const int Left = 1, Right = 2, Down = 4, Up = 8, Fire = 16, Stop = 32; // Buttons. Stop: this player is done

        public static int Abs(int a) => a < 0 ? -a : a;
        public static int Min(int a, int b) => a < b ? a : b;
        public static int Max(int a, int b) => a > b ? a : b;
        public static int Clamp(int a, int least, int most) => a < least ? least : a > most ? most : a;

        // ---- The map: every tile says by itself whether it is a wall -----------------------------------------------

        public static int Hash(int a, int b)
        {
            unchecked
            {
                var h = (a * 73856093) ^ (b * 19349663);
                h ^= h >> 13 & 0x7ffff;
                h *= 1274126177;
                h ^= h >> 16 & 0xffff;
                return h & 0x7fffffff;
            }
        }

        // Tiles a side: six for each actor, so that a crowd of any size is as dense.
        public static int Side(int actors)
        {
            var side = 12;
            while (side * side < actors * 6) side++;
            return side + 2;
        }

        public static bool Wall(int tileX, int tileZ, int side)
            => tileX <= 0 || tileZ <= 0 || tileX >= side - 1 || tileZ >= side - 1 || Hash(tileX, tileZ) % 11 == 0;

        // Every tile's number. Near: the one that many tiles from where (x, z) is, or -2 off the map.
        public static int TileOf(int x, int z, int side) => z / Tile * side + x / Tile;

        public static int TileNear(int x, int z, int byX, int byZ, int side)
        {
            var tileX = x / Tile + byX;
            var tileZ = z / Tile + byZ;
            return tileX < 0 || tileZ < 0 || tileX >= side || tileZ >= side ? -2 : tileZ * side + tileX;
        }

        public static void SpawnPoint(int index, int life, int side, out int x, out int z)
        {
            for (var attempt = 0; ; attempt++)
            {
                var h = Hash(index * 31 + attempt, life * 17 + 5);
                var tileX = 1 + h % (side - 2);
                var tileZ = 1 + h / 4096 % (side - 2);
                if (Wall(tileX, tileZ, side)) continue;
                x = tileX * Tile + Tile / 2;
                z = tileZ * Tile + Tile / 2;
                return;
            }
        }

        public static ArenaActor Born(int index, int side)
        {
            var actor = new ArenaActor { health = Health, aim = Right, wait = index % ShotWait };
            SpawnPoint(index, 0, side, out actor.x, out actor.z);
            return actor;
        }

        // ---- What one actor does -----------------------------------------------------------------------------------

        // The same command every solution sends, PredictionWorkload's: `x` has the way, `z` the trigger.
        public static int Buttons(int x, int z) => (x & 15) | (z & 3) << 4;

        public static int AxisX(int buttons) => (buttons >> 1 & 1) - (buttons & 1);
        public static int AxisZ(int buttons) => (buttons >> 3 & 1) - (buttons >> 2 & 1);

        // A player's command counts once and is held until the next, so that every machine predicts a missing one alike.
        public static void Command(ref int lastSequence, ref int buttons, int sequence, int x, int z)
        {
            if (sequence <= lastSequence) return;
            lastSequence = sequence;
            buttons = Buttons(x, z);
        }

        // What a script has the players press, for comparing solutions whatever their networks do.
        public static int Scripted(int index, int tick)
        {
            var h = Hash(index + 1000, tick / 24);
            return (h & 15) | (h >> 4 & 1) * Fire;
        }

        public static bool Thinks(int index, int tick) => (index + tick) % ThinkEvery == 0;

        // A bot's thought: towards the nearest other actor in sight, firing once in line with it; wandering without one.
        // `dx`, `dz`: from the bot to that actor, when `found`.
        public static int Thought(int index, int tick, bool found, int dx, int dz)
        {
            if (!found) return Hash(index, tick / 64) & 15;
            var buttons = 0;
            if (dx > Radius) buttons |= Right; else if (dx < -Radius) buttons |= Left;
            if (dz > Radius) buttons |= Up; else if (dz < -Radius) buttons |= Down;
            var across = Abs(dx);
            var along = Abs(dz);
            if (across < Radius || along < Radius || Abs(across - along) < Radius) buttons |= Fire;
            return buttons;
        }

        public static int Away(int dx, int dz) => Max(Abs(dx), Abs(dz));

        // Nearest by the longer axis, then by the lower index.
        public static bool Nearer(int dx, int dz, int index, int best, int bestIndex)
        {
            var away = Away(dx, dz);
            return away < best || (away == best && index < bestIndex);
        }

        public static int Towards(int speed, int wanted)
            => speed < wanted ? Min(speed + Acceleration, wanted) : Max(speed - Acceleration, wanted);

        // Along one axis after the other, each stopped by the wall it would enter.
        public static int SlideX(int x, int z, int by, int side)
        {
            if (by == 0) return x;
            var to = x + by;
            var edge = by > 0 ? to + Radius : to - Radius;
            var tile = edge / Tile;
            if (!Wall(tile, (z - Radius) / Tile, side) && !Wall(tile, (z + Radius) / Tile, side)) return to;
            return by > 0 ? tile * Tile - Radius - 1 : (tile + 1) * Tile + Radius;
        }

        public static int SlideZ(int x, int z, int by, int side)
        {
            if (by == 0) return z;
            var to = z + by;
            var edge = by > 0 ? to + Radius : to - Radius;
            var tile = edge / Tile;
            if (!Wall((x - Radius) / Tile, tile, side) && !Wall((x + Radius) / Tile, tile, side)) return to;
            return by > 0 ? tile * Tile - Radius - 1 : (tile + 1) * Tile + Radius;
        }

        public static int Aim(int buttons, int aim) => AxisX(buttons) != 0 || AxisZ(buttons) != 0 ? buttons & 15 : aim;

        public static void Move(ref int x, ref int z, ref int vx, ref int vz, int buttons, int side)
        {
            vx = Towards(vx, AxisX(buttons) * TopSpeed);
            vz = Towards(vz, AxisZ(buttons) * TopSpeed);
            var toX = SlideX(x, z, vx, side);
            if (toX != x + vx) vx = 0;
            x = toX;
            var toZ = SlideZ(x, z, vz, side);
            if (toZ != z + vz) vz = 0;
            z = toZ;
        }

        // How far another actor pushes one it overlaps: a quarter of the overlap, along the axis they are further apart on.
        // `dx`, `dz`: from the other to the one pushed.
        public static void Push(int dx, int dz, bool lower, ref int pushX, ref int pushZ)
        {
            var across = Abs(dx);
            var along = Abs(dz);
            var away = Max(across, along);
            if (away >= 2 * Radius) return;
            var by = (2 * Radius - away + 3) / 4;
            if (across >= along) pushX += dx > 0 || (dx == 0 && lower) ? by : -by;
            else pushZ += dz > 0 ? by : -by;
        }

        public static void Pushed(ref int x, ref int z, int pushX, int pushZ, int side)
        {
            x = SlideX(x, z, Clamp(pushX, -64, 64), side);
            z = SlideZ(x, z, Clamp(pushZ, -64, 64), side);
        }

        // ---- Shots -------------------------------------------------------------------------------------------------

        // One tick of a shot's flight. False: it ended, in a wall or of age.
        public static bool Fly(ref int x, ref int z, int aim, ref int life, int side)
        {
            x += AxisX(aim) * ShotSpeed;
            z += AxisZ(aim) * ShotSpeed;
            life--;
            return life > 0 && !Wall(x / Tile, z / Tile, side);
        }

        // Of an actor that is alive.
        public static bool Hits(int shotX, int shotZ, int owner, int index, int x, int z)
            => index != owner && Abs(shotX - x) < Radius && Abs(shotZ - z) < Radius;

        // ---- The end of an actor's tick: what the hits did, its next life, its next shot ----------------------------

        public const int Nothing = 0, Reborn = 1, Died = 2, Fired = 3;

        // Reborn: it stands still at SpawnPoint(index, deaths). Fired: a shot leaves from where it is, along its aim, with
        // ShotLife to go, and flies from the next tick on.
        public static int Finish(ref int health, ref int wait, ref int deaths, ref int shots, int buttons, int hits)
        {
            if (wait > 0) wait--;
            if (health <= 0)
            {
                if (wait > 0) return Nothing;
                health = Health;
                return Reborn;
            }
            health = Max(0, health - hits * Damage);
            if (health == 0)
            {
                deaths++;
                wait = RespawnWait;
                return Died;
            }
            if ((buttons & Fire) == 0 || wait > 0) return Nothing;
            wait = ShotWait;
            shots++;
            return Fired;
        }

        // Whether one more shot, with those that hit at the same time, takes the last of an actor's health. Each shot of
        // the hits that do is a kill for its owner.
        public static bool Kills(int health, int hits) => health > 0 && health - hits * Damage <= 0;
    }
}
