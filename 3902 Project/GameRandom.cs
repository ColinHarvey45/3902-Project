using System;

namespace CSE_3902_Project
{
    // Every random choice in the game (which way enemies walk, how long Gels rest, what dead enemies drop) comes from
    // this one generator, so the tests can reseed it and get the same game every time
    internal static class GameRandom
    {
        private static Random generator = new();

        // 0 up to, but not including, maxValue
        public static int Next(int maxValue)
        {
            return generator.Next(maxValue);
        }

        // 0 up to, but not including, 1
        public static double NextDouble()
        {
            return generator.NextDouble();
        }

        // Starts again from seed, so the same choices come out in the same order
        public static void Reseed(int seed)
        {
            generator = new Random(seed);
        }
    }
}
