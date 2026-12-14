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
        { "MINI", "MINI" },
        { "BLOOD MOON", "LUNE DE SANG" },
        { "BLACKOUT", "PANNE DE COURANT" },
        { "EARTHQUAKE", "SÉISME" },
        { "METEOR SHOWER", "PLUIE DE MÉTÉORITES" },
        { "WILD GRAVITY", "GRAVITÉ FOLLE" },
        { "THE LIGHTS ARE FAILING", "LES LUMIÈRES VACILLENT" },
        { "THE GROUND TREMBLES", "LE SOL TREMBLE" },
        { "METEORS INCOMING", "MÉTÉORITES EN APPROCHE" },
        { "GRAVITY IS FAILING", "LA GRAVITÉ FAIBLIT" }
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
