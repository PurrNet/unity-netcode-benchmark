namespace Quantum
{
    using PredictionBench;
    using UnityEngine.Scripting;

    // A tick of the arena (prediction/Arena), with its actors and shots as entities. What it works out on the way, like the
    // actors on each tile, is in the frame context's memory for one tick. ArenaWorld is the same over arrays.
    [Preserve]
    public unsafe class ArenaSystem : SystemMainThread
    {
        private struct Work
        {
            public int Count, Players, Side, Tick;
            public ArenaPawn** Actors; // By their index
            public int* First, Next;   // The actors on each tile, as lists
            public int* PushX, PushZ, Hits, Kills;
        }

        public static int Tick(Frame f) => f.Global->ArenaTick;

        public static void Populate(Frame f)
        {
            var side = ArenaRules.Side(f.RuntimeConfig.Objects);
            for (var i = 0; i < f.RuntimeConfig.Objects; i++)
            {
                var born = ArenaRules.Born(i, side);
                f.Set(f.Create(), new ArenaPawn { Index = i, Player = i < f.RuntimeConfig.Clients ? i : PlayerRef.None,
                    X = born.x, Z = born.z, Aim = born.aim, Health = born.health, Wait = born.wait });
            }
        }

        public override void Update(Frame f)
        {
            var w = new Work { Count = f.ComponentCount<ArenaPawn>(), Players = f.RuntimeConfig.Clients, Tick = f.Global->ArenaTick };
            if (w.Count == 0) return;
            w.Side = ArenaRules.Side(w.Count);
            w.Actors = (ArenaPawn**)f.Context.TempAllocateAndClear(sizeof(ArenaPawn*) * w.Count);
            foreach (var pair in f.Unsafe.GetComponentBlockIterator<ArenaPawn>()) w.Actors[pair.Component->Index] = pair.Component;
            if (!Commands(f, ref w)) return;

            w.First = (int*)f.Context.TempAllocateAndClear(sizeof(int) * w.Side * w.Side);
            w.Next = Numbers(f, w.Count);
            w.PushX = Numbers(f, w.Count);
            w.PushZ = Numbers(f, w.Count);
            w.Hits = Numbers(f, w.Count);
            w.Kills = Numbers(f, w.Count);

            Place(ref w);
            Think(ref w);
            for (var i = 0; i < w.Count; i++)
            {
                var a = w.Actors[i];
                if (a->Health <= 0) continue;
                a->Aim = ArenaRules.Aim(a->Buttons, a->Aim);
                ArenaRules.Move(ref a->X, ref a->Z, ref a->VX, ref a->VZ, a->Buttons, w.Side);
            }
            Place(ref w);
            Separate(ref w);
            Place(ref w);
            Fly(f, ref w);
            Finish(f, ref w);
            f.Global->ArenaTick++;
        }

        private static int* Numbers(Frame f, int count) => (int*)f.Context.TempAllocateAndClear(sizeof(int) * count);

        // False: the arena stands still, once its script is over or every player has said it is done.
        private static bool Commands(Frame f, ref Work w)
        {
            var done = 0;
            for (var i = 0; i < w.Players; i++)
            {
                var a = w.Actors[i];
                var input = f.GetPlayerInput(a->Player);
                ArenaRules.Command(ref a->LastSequence, ref a->Buttons, input->Sequence, input->X, input->Z);
                if ((a->Buttons & ArenaRules.Stop) != 0) done++;
            }
            if (f.RuntimeConfig.ArenaUntil == 0) return done < w.Players;
            if (w.Tick >= f.RuntimeConfig.ArenaUntil) return false;
            for (var i = 0; i < w.Players; i++) w.Actors[i]->Buttons = ArenaRules.Scripted(i, w.Tick);
            return true;
        }

        private static void Place(ref Work w)
        {
            for (var tile = 0; tile < w.Side * w.Side; tile++) w.First[tile] = -1;
            for (var i = 0; i < w.Count; i++)
            {
                if (w.Actors[i]->Health <= 0) continue;
                var tile = ArenaRules.TileOf(w.Actors[i]->X, w.Actors[i]->Z, w.Side);
                w.Next[i] = w.First[tile];
                w.First[tile] = i;
            }
        }

        private static void Think(ref Work w)
        {
            for (var i = w.Players; i < w.Count; i++)
            {
                var bot = w.Actors[i];
                if (bot->Health <= 0 || !ArenaRules.Thinks(i, w.Tick)) continue;
                int tileX = bot->X / ArenaRules.Tile, tileZ = bot->Z / ArenaRules.Tile;
                int toTileX = ArenaRules.Min(w.Side - 1, tileX + ArenaRules.Sight), toTileZ = ArenaRules.Min(w.Side - 1, tileZ + ArenaRules.Sight);
                int best = int.MaxValue, target = -1, toX = 0, toZ = 0;
                for (var z = ArenaRules.Max(0, tileZ - ArenaRules.Sight); z <= toTileZ; z++)
                for (var x = ArenaRules.Max(0, tileX - ArenaRules.Sight); x <= toTileX; x++)
                for (var other = w.First[z * w.Side + x]; other >= 0; other = w.Next[other])
                {
                    if (other == i) continue;
                    int dx = w.Actors[other]->X - bot->X, dz = w.Actors[other]->Z - bot->Z;
                    if (!ArenaRules.Nearer(dx, dz, other, best, target)) continue;
                    best = ArenaRules.Away(dx, dz);
                    target = other;
                    toX = dx;
                    toZ = dz;
                }
                bot->Buttons = ArenaRules.Thought(i, w.Tick, target >= 0, toX, toZ);
            }
        }

        private static void Separate(ref Work w)
        {
            for (var i = 0; i < w.Count; i++)
            {
                var a = w.Actors[i];
                if (a->Health <= 0) continue;
                int tileX = a->X / ArenaRules.Tile, tileZ = a->Z / ArenaRules.Tile;
                for (var atZ = tileZ - 1; atZ <= tileZ + 1; atZ++)
                for (var atX = tileX - 1; atX <= tileX + 1; atX++)
                for (var other = w.First[atZ * w.Side + atX]; other >= 0; other = w.Next[other])
                    if (other != i) ArenaRules.Push(a->X - w.Actors[other]->X, a->Z - w.Actors[other]->Z, i < other, ref w.PushX[i], ref w.PushZ[i]);
            }
            for (var i = 0; i < w.Count; i++)
                if (w.Actors[i]->Health > 0) ArenaRules.Pushed(ref w.Actors[i]->X, ref w.Actors[i]->Z, w.PushX[i], w.PushZ[i], w.Side);
        }

        private static void Fly(Frame f, ref Work w)
        {
            var flying = f.ComponentCount<ArenaBullet>();
            if (flying == 0) return;
            var victims = Numbers(f, flying);
            var shots = 0;
            foreach (var pair in f.Unsafe.GetComponentBlockIterator<ArenaBullet>())
            {
                var shot = pair.Component;
                var victim = int.MaxValue;
                var flies = ArenaRules.Fly(ref shot->X, ref shot->Z, shot->Aim, ref shot->Life, w.Side);
                if (flies)
                {
                    int toX = (shot->X + ArenaRules.Radius) / ArenaRules.Tile, toZ = (shot->Z + ArenaRules.Radius) / ArenaRules.Tile;
                    for (var z = (shot->Z - ArenaRules.Radius) / ArenaRules.Tile; z <= toZ; z++)
                    for (var x = (shot->X - ArenaRules.Radius) / ArenaRules.Tile; x <= toX; x++)
                    for (var other = w.First[z * w.Side + x]; other >= 0; other = w.Next[other])
                        if (other < victim && ArenaRules.Hits(shot->X, shot->Z, shot->Owner, other, w.Actors[other]->X, w.Actors[other]->Z)) victim = other;
                }
                victims[shots++] = !flies ? -1 : victim;
                if (flies && victim != int.MaxValue) w.Hits[victim]++;
            }
            shots = 0;
            foreach (var pair in f.Unsafe.GetComponentBlockIterator<ArenaBullet>())
            {
                var victim = victims[shots++];
                if (victim == int.MaxValue) continue;
                if (victim >= 0 && ArenaRules.Kills(w.Actors[victim]->Health, w.Hits[victim])) w.Kills[pair.Component->Owner]++;
                f.Destroy(pair.Entity); // Once the frame is over
            }
        }

        private static void Finish(Frame f, ref Work w)
        {
            for (var i = 0; i < w.Count; i++)
            {
                var a = w.Actors[i];
                a->Kills += w.Kills[i];
                switch (ArenaRules.Finish(ref a->Health, ref a->Wait, ref a->Deaths, ref a->Shots, a->Buttons, w.Hits[i]))
                {
                    case ArenaRules.Reborn:
                        a->VX = a->VZ = 0;
                        ArenaRules.SpawnPoint(i, a->Deaths, w.Side, out a->X, out a->Z);
                        break;
                    case ArenaRules.Fired:
                        f.Set(f.Create(), new ArenaBullet { X = a->X, Z = a->Z, Aim = a->Aim, Life = ArenaRules.ShotLife, Owner = i });
                        break;
                }
            }
        }
    }
}
