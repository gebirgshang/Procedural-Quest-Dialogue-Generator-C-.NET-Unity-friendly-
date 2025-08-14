using System.Collections.Generic;

namespace QuestGen.Core.Data
{
    public record ThemeProfile
    (
        string Id,
        string Name,
        List<WeightedString> NpcNames,
        List<WeightedString> TownNames,
        List<WeightedString> Factions,
        Dictionary<string, List<WeightedString>> DialogueOpeners, // key = style
        Dictionary<string, string> Tokens // arbitrary token -> value (e.g., {currency}=Credits)
    );
}
