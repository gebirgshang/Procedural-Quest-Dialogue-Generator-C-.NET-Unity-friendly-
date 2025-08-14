using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using QuestGen.Core.Data;

namespace QuestGen.Core.Runtime
{
    public static class Exporters
    {
        private static readonly JsonSerializerOptions Options = new()
        {
            WriteIndented = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        public static void ToJson<T>(T obj, string path)
        {
            var dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
            File.WriteAllText(path, JsonSerializer.Serialize(obj, Options));
        }

        public static T FromJson<T>(string path)
        {
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<T>(json, Options)!;
        }
    }
}
