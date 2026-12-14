namespace Quantum
{
    using UnityEngine.Scripting;

    // Spawns the population once every client's player was added. The harness's observer adds none, so it owns no pawn.
    [Preserve]
    public unsafe class PredictionPopulationSystem : SystemSignalsOnly, ISignalOnPlayerAdded
    {
        public void OnPlayerAdded(Frame f, PlayerRef player, bool firstTime)
        {
            if (++f.Global->PlayersAdded != f.RuntimeConfig.Clients) return;
            if (f.RuntimeConfig.Arena)
            {
                ArenaSystem.Populate(f);
                return;
            }
            for (var i = 0; i < f.RuntimeConfig.Objects; i++)
                f.Set(f.Create(), new PredictionPawn { Index = i, Player = i % f.RuntimeConfig.Clients });
        }
    }

    // PredictionWorkload.Simulate's state and logic, as the simulation's own: every client runs it for every pawn.
    [Preserve]
    public unsafe class PredictionPawnSystem : SystemMainThreadFilter<PredictionPawnSystem.Filter>
    {
        public struct Filter
        {
            public EntityRef Entity;
            public PredictionPawn* Pawn;
        }

        public override bool UseCulling => false;

        public override void Update(Frame f, ref Filter filter)
        {
            var pawn = filter.Pawn;
            var input = f.GetPlayerInput(pawn->Player);
            unchecked
            {
                if (input->Sequence > pawn->LastSequence)
                {
                    pawn->HeldX = input->X;
                    pawn->HeldZ = input->Z;
                    pawn->LastSequence = input->Sequence;
                    pawn->AppliedInputs++;
                    pawn->Hash = pawn->Hash * 31 + input->Sequence * (2 * pawn->Index + 1);
                }
                if ((pawn->HeldX | pawn->HeldZ) == 0) return;
                pawn->X += pawn->HeldX * (1 + pawn->Index % 31);
                pawn->Z += pawn->HeldZ * (1 + pawn->Index % 37);
                pawn->MovedTicks++;
            }
        }
    }
}
