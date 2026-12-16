namespace LudoGrade.Vivarist
{
    /// <summary>
    /// A sealed world that runs itself. Implement the rules here with no rendering, so the same class runs on screen and
    /// headless thousands of times. All randomness must come from the seed passed to Reset.
    /// </summary>
    public interface IVivarium
    {
        /// <summary>How many entrants compete.</summary>
        int EntrantCount { get; }

        /// <summary>Starts a fresh run from this seed. The same seed must always give the same run.</summary>
        void Reset(ulong seed);

        /// <summary>Advances one tick. Returns false once the run has ended.</summary>
        bool Step();

        /// <summary>The entrant currently ahead, or -1 if nobody is.</summary>
        int Leader { get; }

        /// <summary>The winner once the run has ended, or -1 for no winner (a draw or a cap).</summary>
        int Winner { get; }

        /// <summary>The entrant viewers would bet on before the run starts (from what they can see), or -1.</summary>
        int Favourite { get; }
    }

    /// <summary>Deterministic SplitMix64 for vivarium rules.</summary>
    public sealed class VivariumRandom
    {
        private ulong _state;

        public VivariumRandom(ulong seed) => _state = seed;

        public ulong NextULong()
        {
            ulong z = _state += 0x9E3779B97F4A7C15UL;
            z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
            z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
            return z ^ (z >> 31);
        }

        public double NextDouble() => (NextULong() >> 11) * (1.0 / (1UL << 53));

        public int Range(int minInclusive, int maxExclusive) =>
            maxExclusive <= minInclusive ? minInclusive : (int)(minInclusive + (long)(NextULong() % (ulong)((long)maxExclusive - minInclusive)));
    }
}
