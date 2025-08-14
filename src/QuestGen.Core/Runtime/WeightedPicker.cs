using System;
using System.Collections.Generic;
using QuestGen.Core.Abstractions;

namespace QuestGen.Core.Runtime
{
    public sealed class WeightedPicker : IWeightedPicker
    {
        private readonly IRandomSource _rng;
        public WeightedPicker(IRandomSource rng) => _rng = rng;

        public T Pick<T>(IReadOnlyList<(T item, float weight)> items)
        {
            float total = 0f;
            for (int i = 0; i < items.Count; i++) total += Math.Max(0, items[i].weight);
            double r = _rng.NextDouble() * total;
            double acc = 0;
            for (int i = 0; i < items.Count; i++)
            {
                acc += Math.Max(0, items[i].weight);
                if (r <= acc) return items[i].item;
            }
            return items[^1].item; // fallback
        }
    }
}
