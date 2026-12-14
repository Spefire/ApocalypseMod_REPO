using UnityEngine;

internal enum MutationType
{
    None = 0,
    Fast = 1,
    Regenerating = 2,
    Golden = 3
}

internal static class MutationInfo
{
    public const float Chance = 0.25f;

    public static readonly MutationType[] Pool =
    {
        MutationType.Fast,
        MutationType.Regenerating,
        MutationType.Golden
    };

    public static string Label(MutationType type)
    {
        switch (type)
        {
            case MutationType.Fast: return "FAST";
            case MutationType.Regenerating: return "REGENERATING";
            case MutationType.Golden: return "GOLDEN";
            default: return string.Empty;
        }
    }

    public static Color LabelColor(MutationType type)
    {
        switch (type)
        {
            case MutationType.Fast: return new Color(1f, 0.55f, 0.1f);
            case MutationType.Regenerating: return new Color(0.3f, 1f, 0.45f);
            case MutationType.Golden: return new Color(1f, 0.85f, 0.2f);
            default: return Color.white;
        }
    }
}
