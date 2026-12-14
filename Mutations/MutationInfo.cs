using BepInEx.Configuration;
using System;
using System.Collections.Generic;

[Flags]
internal enum MutationType
{
    None = 0,
    Fast = 1,
    Regenerating = 2,
    Golden = 4,
    Giant = 8,
    Mini = 16
}

internal static class MutationInfo
{
    public const float Chance = 0.25f;
    public const float EliteChance = 0.2f;

    private const MutationType SizeMutations = MutationType.Giant | MutationType.Mini;

    public static readonly MutationType[] Pool =
    {
        MutationType.Fast,
        MutationType.Regenerating,
        MutationType.Golden,
        MutationType.Giant,
        MutationType.Mini
    };

    public static bool Has(MutationType mask, MutationType type)
    {
        return (mask & type) != 0;
    }

    public static bool Enabled(MutationType type)
    {
        ConfigEntry<bool> toggle;

        return Plugin.EnableMutations.Value && Plugin.MutationToggles.TryGetValue(type, out toggle) && toggle.Value;
    }

    public static MutationType Roll()
    {
        MutationType mask = Pick(MutationType.None);

        if (mask != MutationType.None && UnityEngine.Random.value < EliteChance)
            mask |= Pick(mask);

        return mask;
    }

    private static int Weight(MutationType type)
    {
        switch (type)
        {
            case MutationType.Fast: return 3;
            case MutationType.Regenerating: return 2;
            case MutationType.Golden: return 1;
            case MutationType.Giant: return 2;
            case MutationType.Mini: return 2;
            default: return 0;
        }
    }

    // Weighted pick among mutations not already taken; Giant and Mini exclude each other.
    private static MutationType Pick(MutationType taken)
    {
        List<MutationType> candidates = new List<MutationType>();
        int total = 0;

        foreach (MutationType type in Pool)
        {
            if (!Enabled(type) || Has(taken, type) || (Has(SizeMutations, type) && Has(taken, SizeMutations)))
                continue;

            candidates.Add(type);
            total += Weight(type);
        }

        if (candidates.Count == 0)
            return MutationType.None;

        int roll = UnityEngine.Random.Range(0, total);

        foreach (MutationType type in candidates)
        {
            roll -= Weight(type);

            if (roll < 0)
                return type;
        }

        return candidates[candidates.Count - 1];
    }

    public static float HealthMultiplier(MutationType mask)
    {
        float multiplier = 1f;

        if (Has(mask, MutationType.Golden))
            multiplier *= GoldenMutation.HealthMultiplier;

        if (Has(mask, MutationType.Giant))
            multiplier *= GiantMutation.HealthMultiplier;

        if (Has(mask, MutationType.Mini))
            multiplier *= MiniMutation.HealthMultiplier;

        return multiplier;
    }

    public static float SpeedMultiplier(MutationType mask)
    {
        float multiplier = 1f;

        if (Has(mask, MutationType.Fast))
            multiplier *= FastMutation.SpeedMultiplier;

        if (Has(mask, MutationType.Mini))
            multiplier *= MiniMutation.SpeedMultiplier;

        return multiplier;
    }

    public static float Scale(MutationType mask)
    {
        if (Has(mask, MutationType.Giant))
            return GiantMutation.Scale;

        return Has(mask, MutationType.Mini) ? MiniMutation.Scale : 1f;
    }

    public static string Label(MutationType mask)
    {
        List<string> labels = new List<string>();

        foreach (MutationType type in Pool)
        {
            if (Has(mask, type))
                labels.Add(Loc.Tr(Name(type)));
        }

        return string.Join("/", labels.ToArray());
    }

    private static string Name(MutationType type)
    {
        switch (type)
        {
            case MutationType.Fast: return "FAST";
            case MutationType.Regenerating: return "REGEN.";
            case MutationType.Golden: return "GOLD.";
            case MutationType.Giant: return "GIANT";
            case MutationType.Mini: return "MINI";
            default: return string.Empty;
        }
    }
}
