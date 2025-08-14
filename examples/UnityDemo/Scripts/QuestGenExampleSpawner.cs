using UnityEngine;
using QuestGen.Core.Runtime;
using QuestGen.Core.Data;
using System.Linq;
using System.IO;

public class QuestGenExampleSpawner : MonoBehaviour
{
    public QuestGenInstaller installer;

    void Start()
    {
        var theme = installer.Theme;
        var rng = installer.RNG;

        // Put JSON templates in StreamingAssets/QuestGen/Templates
        var templatesPath = Application.streamingAssetsPath + "/QuestGen/Templates";
        var templates = QuestGenerator.LoadTemplates(templatesPath);

        var qg = new QuestGenerator(rng, theme, templates);
        var quest = qg.Generate();
        Debug.Log($"Quest: {quest.Title} -> {string.Join(", ", quest.Rewards)}");
    }
}
