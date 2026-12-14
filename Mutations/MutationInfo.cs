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
            case MutationType.Regenerating: return "REGEN.";
            case MutationType.Golden: return "GOLD.";
            default: return string.Empty;
        }
    }
}
