using System.Collections.Generic;

namespace QuestGen.Core.Data
{
    public record WeightedString(string Value, float Weight = 1f);

    public record ObjectiveTemplate
    (
        string Type,                       // e.g., "fetch", "rescue", "bounty"
        List<WeightedString> Targets,      // items, NPCs, creatures
        List<WeightedString> Locations,
        int MinCount = 1,
        int MaxCount = 1
    );

    public record QuestTemplate
    (
        string Id,
        string TitlePattern,               // e.g., "{verb} {target} in {location}"
        List<WeightedString> Verbs,
        List<ObjectiveTemplate> Objectives,
        List<WeightedString> Rewards,
        string? DialogueStyle = null,      // link into theme dialogue flavors
        int Weight = 1
    );

    public record Quest
    (
        string Id,
        string Title,
        string Description,
        List<Objective> Objectives,
        List<string> Rewards
    );

    public record Objective(string Type, string Target, string Location, int Count);
}
