namespace Quantum
{
    public partial class RuntimeConfig
    {
        // The prediction benchmark's population: so many objects, shared out once so many players were added.
        public int Clients;
        public int Objects;
        // They play the arena. Until: its tick to stop at, with the players' buttons from a script; 0 is played.
        public bool Arena;
        public int ArenaUntil;
    }
}
