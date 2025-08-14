# QuestGen — Procedural Quest & Dialogue Generator

Engine-agnostic C# core (targets **.NET Standard 2.1**) that generates **quests** and **branching dialogues**
from weighted, data-driven templates. Includes a Unity demo, console demo, tests, and three theme packs
(**fantasy**, **sci‑fi**, **post‑apoc**). Deterministic with seeds, JSON import/export.

## Quick Start (Console)
```bash
cd examples/ConsoleDemo
dotnet run -- --seed 1337 --theme ../../data/themes/fantasy.theme.json --templates ../../data/templates
```

## Unity (Overview)
- Copy `src/QuestGen.Core` into your Unity project or reference its DLL.
- Add the scripts in `examples/UnityDemo/Scripts`.
- Create a `ScriptableThemeProfile` that references your theme JSON and a templates folder.
- Press Play to see generated quests in the Console.

## Roadmap
- Conditional dialogue (effects, flags)
- Token filters (pluralization, a/an, casing)
- Locales (TR / RO / EN)
