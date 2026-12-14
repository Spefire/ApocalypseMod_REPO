using System.Collections.Generic;
using UnityEngine.Localization.Settings;

internal static class Loc
{
    private static readonly Dictionary<string, string> French = new Dictionary<string, string>()
    {
        { "FAST", "RAPIDE" },
        { "REGEN.", "RÉGÉN." },
        { "GOLD.", "DORÉ" },
        { "GIANT", "GÉANT" },
        { "MINI", "MINI" }
    };

    private static bool IsFrench
    {
        get
        {
            try
            {
                var locale = LocalizationSettings.SelectedLocale;

                return locale != null && locale.Identifier.Code.StartsWith("fr", System.StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }
    }

    public static string Tr(string english)
    {
        if (string.IsNullOrEmpty(english) || !IsFrench)
            return english;

        string translated;

        return French.TryGetValue(english, out translated) ? translated : english;
    }
}
