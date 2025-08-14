using System;
using QuestGen.Core.Abstractions;

namespace QuestGen.Core.Runtime
{
    public sealed class RandomSource : IRandomSource
    {
        private readonly Random _rng;
        public RandomSource(int seed) => _rng = new Random(seed);
        public int NextInt(int minInclusive, int maxExclusive) => _rng.Next(minInclusive, maxExclusive);
        public double NextDouble() => _rng.NextDouble();
    }
}
