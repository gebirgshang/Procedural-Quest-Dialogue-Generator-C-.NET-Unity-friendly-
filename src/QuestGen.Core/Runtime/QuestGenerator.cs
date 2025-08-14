using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using QuestGen.Core.Abstractions;
using QuestGen.Core.Data;
using QuestGen.Core.Util;

namespace QuestGen.Core.Runtime
{
    public sealed class QuestGenerator
    {
        private readonly IRandomSource _rng;
        private readonly IWeightedPicker _picker;
        private readonly ThemeProfile _theme;
        private readonly List<QuestTemplate> _templates;

        public QuestGenerator(IRandomSource rng, ThemeProfile theme, IEnumerable<QuestTemplate> templates)
        {
            _rng = rng; _picker = new WeightedPicker(rng); _theme = theme; _templates = templates.ToList();
        }

        public Quest Generate()
        {
            var t = _picker.Pick(_templates.Select(x => (x, (float)x.Weight)).ToList());

            var verb = PickWS(t.Verbs);
            var objectives = new List<Objective>();
            var builderTokens = new Dictionary<string,string>(_theme.Tokens)
            {
                ["verb"] = verb.Value,
            };

            foreach (var ot in t.Objectives)
            {
                var count = _rng.NextInt(Math.Min(1, ot.MinCount), Math.Max(ot.MinCount, ot.MaxCount) + 1);
                var target = PickWS(ot.Targets).Value;
                var location = PickWS(ot.Locations).Value;
                objectives.Add(new Objective(ot.Type, target, location, count));
                builderTokens["target"] = target; builderTokens["location"] = location;
            }

            var title = TokenResolver.Resolve(t.TitlePattern, builderTokens);
            title = NameFormatter.TitleCase(title);

            var rewardCount = Math.Max(1, _rng.NextInt(1, Math.Min(3, t.Rewards.Count)));
            var rewards = Enumerable.Range(0, rewardCount).Select(_ => PickWS(t.Rewards).Value).ToList();

            var description = $"{title}. Speak to {{npc}} in {{town}}.";
            var descTokens = new Dictionary<string,string>(builderTokens)
            {
                ["npc"] = PickWS(_theme.NpcNames).Value,
                ["town"] = PickWS(_theme.TownNames).Value
            };
            description = TokenResolver.Resolve(description, descTokens);

            return new Quest(t.Id + "-" + Guid.NewGuid().ToString("N")[..6], title, description, objectives, rewards);
        }

        private (string Value, float Weight) PickWS(IReadOnlyList<WeightedString> list)
        {
            var tuple = list.Select(w => (w.Value, w.Weight)).ToList();
            var picked = _picker.Pick(tuple);
            return picked;
        }

        public static IEnumerable<QuestTemplate> LoadTemplates(string dir)
            => Directory.EnumerateFiles(dir, "*.json").Select(Exporters.FromJson<QuestTemplate>);
    }
}
