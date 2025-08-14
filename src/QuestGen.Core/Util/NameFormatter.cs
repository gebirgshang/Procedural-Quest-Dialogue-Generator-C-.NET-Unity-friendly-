using System.Globalization;

namespace QuestGen.Core.Util
{
    public static class NameFormatter
    {
        public static string TitleCase(string s)
            => CultureInfo.CurrentCulture.TextInfo.ToTitleCase(s.ToLowerInvariant());
    }
}
