using System.Collections.Generic;
using QuestGen.Core.Data;

namespace QuestGen.Core.Runtime
{
    public sealed class DialogueGenerator
    {
        private readonly QuestGen.Core.Abstractions.IRandomSource _rng;
        private readonly ThemeProfile _theme;

        public DialogueGenerator(QuestGen.Core.Abstractions.IRandomSource rng, ThemeProfile theme)
        {
            _rng = rng; _theme = theme;
        }

        public DialogueTree Generate(string style, string npcName)
        {
            var openers = _theme.DialogueOpeners.TryGetValue(style, out var list) ? list : _theme.DialogueOpeners["default"];
            var opener = openers[_rng.NextInt(0, openers.Count)].Value.Replace("{npc}", npcName);

            var nodes = new Dictionary<string, DialogueNode>();
            var root = new DialogueNode("root", npcName, opener, new List<DialogueChoice>
            {
                new DialogueChoice("I'm in.", "accept"),
                new DialogueChoice("Tell me more.", "more"),
                new DialogueChoice("Not interested.", null, effectKey: "decline")
            });
            nodes[root.Id] = root;
            nodes["accept"] = new DialogueNode("accept", npcName, "Excellent. Return when it's done.", new());
            nodes["more"] = new DialogueNode("more", npcName, "Objective details are in your journal.", new(){ new DialogueChoice("Got it.", "accept") });
            return new DialogueTree(root.Id, nodes);
        }
    }
}
