using System;
using System.Diagnostics;
using System.Linq;

namespace PredictionBench
{
    // The arena on its own: what its rules come to after a number of ticks, which every solution's player is held to
    // (`-arenaScripted`), and that they are a fight and not a standstill.
    //   dotnet run --project prediction/ArenaCheck -- [actors] [players] [ticks]
    internal static class Program
    {
        private static int Main(string[] args)
        {
            int Arg(int i, int otherwise) => args.Length > i ? int.Parse(args[i]) : otherwise;
            int actors = Arg(0, 256), players = Arg(1, 8), ticks = Arg(2, 1800);
            var world = new ArenaWorld(actors, players) { until = ticks };
            var watch = Stopwatch.StartNew();
            long flying = 0, dead = 0, moving = 0;
            for (var t = 0; t < ticks; t++)
            {
                world.Step();
                foreach (var shot in world.shots) if (shot.life > 0) flying++;
                foreach (var actor in world.actors) { if (actor.health <= 0) dead++; else if ((actor.vx | actor.vz) != 0) moving++; }
            }
            var ms = watch.Elapsed.TotalMilliseconds;
            Console.WriteLine($"arena actors={actors} players={players} ticks={world.tick} hash={world.Hash()}");
            Console.WriteLine($"  a tick {ms * 1000 / ticks:F1} us; in flight {flying / (double)ticks:F0}, dead {dead / (double)ticks:F0}, moving {moving / (double)ticks:F0}; " +
                $"shots {world.actors.Sum(a => a.shots)}, kills {world.actors.Sum(a => a.kills)}, deaths {world.actors.Sum(a => a.deaths)}");
            foreach (var a in world.actors)
                if (a.health > 0 && (ArenaRules.Wall((a.x - ArenaRules.Radius) / ArenaRules.Tile, (a.z - ArenaRules.Radius) / ArenaRules.Tile, world.side) ||
                                     ArenaRules.Wall((a.x + ArenaRules.Radius) / ArenaRules.Tile, (a.z + ArenaRules.Radius) / ArenaRules.Tile, world.side)))
                {
                    Console.Error.WriteLine($"an actor stands in a wall at {a.x}, {a.z}");
                    return 1;
                }
            if (world.actors.Sum(a => a.kills) > 0 && world.actors.Sum(a => a.deaths) > 0) return 0;
            Console.Error.WriteLine("nobody died: this is no fight");
            return 1;
        }
    }
}
