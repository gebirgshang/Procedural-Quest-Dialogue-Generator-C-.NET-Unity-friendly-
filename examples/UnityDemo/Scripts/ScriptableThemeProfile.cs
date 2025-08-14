using UnityEngine;

[CreateAssetMenu(menuName = "QuestGen/ThemeProfile")]
public class ScriptableThemeProfile : ScriptableObject
{
    public TextAsset themeJson;
    public DefaultAsset templatesFolder; // Use AssetDatabase to enumerate in editor-only, or embed paths at build time
}
