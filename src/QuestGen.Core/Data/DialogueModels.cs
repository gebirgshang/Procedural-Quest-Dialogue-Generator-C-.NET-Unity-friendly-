using System.Collections.Generic;

namespace QuestGen.Core.Data
{
    public record DialogueNode(string Id, string Speaker, string Text, List<DialogueChoice> Choices);
    public record DialogueChoice(string Text, string? NextId, string? ConditionKey = null, string? EffectKey = null);

    public record DialogueTree(string RootId, Dictionary<string, DialogueNode> Nodes)
    {
        public DialogueNode Root => Nodes[RootId];
    }
}
