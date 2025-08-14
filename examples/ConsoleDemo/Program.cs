using System;
using System.CommandLine;
using QuestGen.Core.Data;
using QuestGen.Core.Runtime;

class Program
{
    static int Main(string[] args)
    {
        var seedOption = new Option<int>(name: "--seed", getDefaultValue: () => 1337, description: "RNG seed");
        var themePath = new Option<string>(name: "--theme", description: "Path to theme JSON") { IsRequired = true };
        var templatesDir = new Option<string>(name: "--templates", description: "Directory with quest templates") { IsRequired = true };
        var root = new RootCommand("QuestGen demo");
        root.AddOption(seedOption);
        root.AddOption(themePath);
        root.AddOption(templatesDir);

        root.SetHandler((int seed, string theme, string dir) =>
        {
            var rng = new RandomSource(seed);
            var themeProfile = Exporters.FromJson<ThemeProfile>(theme);
            var templates = QuestGenerator.LoadTemplates(dir);

            var qg = new QuestGenerator(rng, themeProfile, templates);
            var quest = qg.Generate();

            var dg = new DialogueGenerator(rng, themeProfile);
            var npc = "Eldric"; // or pick from theme
            var dlg = dg.Generate(style: "default", npcName: npc);

            Console.WriteLine($"
=== QUEST ===
{quest.Title}
{quest.Description}");
            foreach (var o in quest.Objectives)
                Console.WriteLine($" - [{o.Type}] {o.Count}x {o.Target} @ {o.Location}");
            Console.WriteLine("Rewards: " + string.Join(", ", quest.Rewards));

            Console.WriteLine("
=== DIALOGUE (Root) ===");
            Console.WriteLine($"{dlg.Root.Speaker}: {dlg.Root.Text}");
            foreach (var c in dlg.Root.Choices)
                Console.WriteLine($"  > {c.Text} -> {c.NextId}");

            Exporters.ToJson(quest, "out/generated_quest.json");
            Exporters.ToJson(dlg,   "out/generated_dialogue.json");
            Console.WriteLine("
Written to ./out/");
        }, seedOption, themePath, templatesDir);

        return root.Invoke(args);
    }
}
