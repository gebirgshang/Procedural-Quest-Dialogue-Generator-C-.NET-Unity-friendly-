using System.Collections.Generic;

namespace QuestGen.Core.Abstractions
{
    public interface IWeightedPicker
    {
        T Pick<T>(IReadOnlyList<(T item, float weight)> items);
    }
}
