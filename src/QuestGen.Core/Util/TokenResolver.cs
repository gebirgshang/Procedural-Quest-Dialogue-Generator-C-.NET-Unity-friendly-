using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace QuestGen.Core.Util
{
    public static class TokenResolver
    {
        private static readonly Regex Token = new("\{(?<key>[^}]+)\}");
        public static string Resolve(string input, IReadOnlyDictionary<string,string> tokens)
        {
            return Token.Replace(input, m => tokens.TryGetValue(m.Groups["key"].Value, out var v) ? v : m.Value);
        }
    }
}
