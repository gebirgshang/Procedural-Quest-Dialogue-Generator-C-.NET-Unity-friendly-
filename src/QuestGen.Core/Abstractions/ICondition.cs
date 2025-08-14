using System.Collections.Generic;

namespace QuestGen.Core.Abstractions
{
    public interface ICondition
    {
        bool Evaluate(IReadOnlyDictionary<string, object> context);
    }
}
