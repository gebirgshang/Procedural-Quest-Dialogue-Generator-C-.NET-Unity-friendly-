using QuestGen.Core.Runtime;
using QuestGen.Core.Data;
using UnityEngine;

public class QuestGenInstaller : MonoBehaviour
{
    public ScriptableThemeProfile profile;
    public int seed = 1337;

    public RandomSource RNG { get; private set; }
    public ThemeProfile Theme { get; private set; }

    void Awake()
    {
        RNG = new RandomSource(seed);
        Theme = System.Text.Json.JsonSerializer.Deserialize<ThemeProfile>(profile.themeJson.text);
    }
}
