using System;

namespace PredictionBench
{
    // One tick of the arena over plain arrays: what FishNet, Fusion and PurrDiction run once their own networking has put
    // every object's state in them, and what the other two are compared with. Nothing is kept between two ticks but the
    // arrays and `tick`, so a rollback needs no more than those; nothing is allocated once it is made.
    public sealed class ArenaWorld
    {
        public readonly int count, players, side;
        public readonly ArenaActor[] actors;
        public readonly ArenaShot[] shots; // ArenaRules.Slots for each actor, by the number of the shot
        public int tick;
        public int until; // Scripted: the tick to stop at, with the players' buttons from a script. 0: played

        private readonly int[] _first, _next; // The actors on each tile, as lists
        private readonly int[] _pushX, _pushZ, _hits, _kills, _victims;

        public ArenaWorld(int count, int players)
        {
            this.count = count;
            this.players = players;
            side = ArenaRules.Side(count);
            actors = new ArenaActor[count];
            shots = new ArenaShot[count * ArenaRules.Slots];
            _first = new int[side * side];
            _next = new int[count];
            _pushX = new int[count];
            _pushZ = new int[count];
            _hits = new int[count];
            _kills = new int[count];
            _victims = new int[shots.Length];
            for (var i = 0; i < count; i++) actors[i] = ArenaRules.Born(i, side);
        }

        // The players' commands are in their actors already, by ArenaRules.Command, where no script writes them.
        public void Step()
        {
            if (until > 0)
            {
                if (tick >= until) return;
                for (var i = 0; i < players; i++) actors[i].buttons = ArenaRules.Scripted(i, tick);
            }
            else if (Stopped()) return;

            Place();
            Think();
            for (var i = 0; i < count; i++)
            {
                ref var a = ref actors[i];
                if (a.health <= 0) continue;
                a.aim = ArenaRules.Aim(a.buttons, a.aim);
                ArenaRules.Move(ref a.x, ref a.z, ref a.vx, ref a.vz, a.buttons, side);
            }
            Place();
            Separate();
            Place();
            Fly();
            Finish();
            tick++;
        }

        // Once every player has said it is done, the arena stands still, so that everybody can be compared.
        private bool Stopped()
        {
            if (players == 0) return false;
            for (var i = 0; i < players; i++)
                if ((actors[i].buttons & ArenaRules.Stop) == 0) return false;
            return true;
        }

        private void Place()
        {
            Array.Fill(_first, -1);
            for (var i = 0; i < count; i++)
            {
                if (actors[i].health <= 0) continue;
                var tile = ArenaRules.TileOf(actors[i].x, actors[i].z, side);
                _next[i] = _first[tile];
                _first[tile] = i;
            }
        }

        private void Think()
        {
            for (var i = players; i < count; i++)
            {
                ref var bot = ref actors[i];
                if (bot.health <= 0 || !ArenaRules.Thinks(i, tick)) continue;
                int tileX = bot.x / ArenaRules.Tile, tileZ = bot.z / ArenaRules.Tile;
                int best = int.MaxValue, target = -1, toX = 0, toZ = 0;
                for (var z = Math.Max(0, tileZ - ArenaRules.Sight); z <= Math.Min(side - 1, tileZ + ArenaRules.Sight); z++)
                for (var x = Math.Max(0, tileX - ArenaRules.Sight); x <= Math.Min(side - 1, tileX + ArenaRules.Sight); x++)
                for (var other = _first[z * side + x]; other >= 0; other = _next[other])
                {
                    if (other == i) continue;
                    int dx = actors[other].x - bot.x, dz = actors[other].z - bot.z;
                    if (!ArenaRules.Nearer(dx, dz, other, best, target)) continue;
                    best = ArenaRules.Away(dx, dz);
                    target = other;
                    toX = dx;
                    toZ = dz;
                }
                bot.buttons = ArenaRules.Thought(i, tick, target >= 0, toX, toZ);
            }
        }

        private void Separate()
        {
            for (var i = 0; i < count; i++)
            {
                _pushX[i] = _pushZ[i] = 0;
                if (actors[i].health <= 0) continue;
                int x = actors[i].x, z = actors[i].z, tileX = x / ArenaRules.Tile, tileZ = z / ArenaRules.Tile;
                // Nobody stands on the outermost tiles, which are walls
                for (var atZ = tileZ - 1; atZ <= tileZ + 1; atZ++)
                for (var atX = tileX - 1; atX <= tileX + 1; atX++)
                for (var other = _first[atZ * side + atX]; other >= 0; other = _next[other])
                    if (other != i) ArenaRules.Push(x - actors[other].x, z - actors[other].z, i < other, ref _pushX[i], ref _pushZ[i]);
            }
            for (var i = 0; i < count; i++)
                if (actors[i].health > 0) ArenaRules.Pushed(ref actors[i].x, ref actors[i].z, _pushX[i], _pushZ[i], side);
        }

        private void Fly()
        {
            Array.Clear(_hits, 0, count);
            Array.Clear(_kills, 0, count);
            for (var s = 0; s < shots.Length; s++)
            {
                _victims[s] = -1;
                ref var shot = ref shots[s];
                if (shot.life <= 0) continue;
                if (!ArenaRules.Fly(ref shot.x, ref shot.z, shot.aim, ref shot.life, side))
                {
                    shot = default;
                    continue;
                }
                var victim = int.MaxValue;
                int toX = (shot.x + ArenaRules.Radius) / ArenaRules.Tile, toZ = (shot.z + ArenaRules.Radius) / ArenaRules.Tile;
                for (var z = (shot.z - ArenaRules.Radius) / ArenaRules.Tile; z <= toZ; z++)
                for (var x = (shot.x - ArenaRules.Radius) / ArenaRules.Tile; x <= toX; x++)
                for (var other = _first[z * side + x]; other >= 0; other = _next[other])
                    if (other < victim && ArenaRules.Hits(shot.x, shot.z, shot.owner, other, actors[other].x, actors[other].z)) victim = other;
                if (victim == int.MaxValue) continue;
                _victims[s] = victim;
                _hits[victim]++;
            }
            for (var s = 0; s < shots.Length; s++)
            {
                var victim = _victims[s];
                if (victim < 0) continue;
                if (ArenaRules.Kills(actors[victim].health, _hits[victim])) _kills[shots[s].owner]++;
                shots[s] = default;
            }
        }

        private void Finish()
        {
            for (var i = 0; i < count; i++)
            {
                ref var a = ref actors[i];
                a.kills += _kills[i];
                switch (ArenaRules.Finish(ref a.health, ref a.wait, ref a.deaths, ref a.shots, a.buttons, _hits[i]))
                {
                    case ArenaRules.Reborn:
                        a.vx = a.vz = 0;
                        ArenaRules.SpawnPoint(i, a.deaths, side, out a.x, out a.z);
                        break;
                    case ArenaRules.Fired:
                        shots[i * ArenaRules.Slots + (a.shots - 1) % ArenaRules.Slots] =
                            new ArenaShot { x = a.x, z = a.z, aim = a.aim, life = ArenaRules.ShotLife, owner = i };
                        break;
                }
            }
        }

        // The whole state in one number, the same however a solution keeps its shots.
        public static int Hash(int tick, ArenaActor[] actors, int count, ArenaShot[] shots, int shotCount)
        {
            unchecked
            {
                var sum = tick * 31;
                for (var i = 0; i < count; i++) sum += ActorHash(i, actors[i]);
                for (var i = 0; i < shotCount; i++) if (shots[i].life > 0) sum += ShotHash(shots[i]);
                return sum;
            }
        }

        public int Hash() => Hash(tick, actors, count, shots, shots.Length);

        // Not `buttons` and `lastSequence` of a player, which a script writes in one solution and the network in another.
        public static int ActorHash(int index, in ArenaActor a)
        {
            unchecked
            {
                var h = index + 17;
                h = h * 31 + a.x; h = h * 31 + a.z; h = h * 31 + a.vx; h = h * 31 + a.vz; h = h * 31 + a.aim;
                h = h * 31 + a.health; h = h * 31 + a.wait; h = h * 31 + a.kills; h = h * 31 + a.deaths; h = h * 31 + a.shots;
                return h;
            }
        }

        public static int ShotHash(in ArenaShot s)
        {
            unchecked
            {
                var h = s.owner + 7919;
                h = h * 31 + s.x; h = h * 31 + s.z; h = h * 31 + s.aim; h = h * 31 + s.life;
                return h * 486187739;
            }
        }
    }
}
