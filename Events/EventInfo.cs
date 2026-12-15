using UnityEngine;

public enum EventType
{
    None,
    BloodMoon,
    Blackout,
    Earthquake,
    MeteorShower,
    WildGravity
}

internal static class EventInfo
{
    public const float ChancePerLevel = 0.75f;
    public const float FirstCalm = 120f;
    public const float NextCalm = 300f;
    public const float WarningTime = 5f;
    public const float ActiveTime = 120f;
    public const float DebugCalm = 30f;
    public const float DebugActive = 25f;

    public static readonly EventType[] All =
    {
        EventType.BloodMoon,
        EventType.Blackout,
        EventType.Earthquake,
        EventType.MeteorShower,
        EventType.WildGravity
    };

    public static string Name(EventType type)
    {
        switch (type)
        {
            case EventType.BloodMoon: return Loc.Tr("BLOOD MOON");
            case EventType.Blackout: return Loc.Tr("BLACKOUT");
            case EventType.Earthquake: return Loc.Tr("EARTHQUAKE");
            case EventType.MeteorShower: return Loc.Tr("METEOR SHOWER");
            case EventType.WildGravity: return Loc.Tr("WILD GRAVITY");
            default: return "";
        }
    }

    public static string Warning(EventType type)
    {
        switch (type)
        {
            case EventType.Blackout: return Loc.Tr("THE LIGHTS ARE FAILING");
            case EventType.Earthquake: return Loc.Tr("THE GROUND TREMBLES");
            case EventType.MeteorShower: return Loc.Tr("METEORS INCOMING");
            case EventType.WildGravity: return Loc.Tr("GRAVITY IS FAILING");
            default: return "";
        }
    }

    public static Color Color(EventType type)
    {
        switch (type)
        {
            case EventType.BloodMoon: return new Color(0.9f, 0.1f, 0.1f);
            case EventType.Blackout: return new Color(0.6f, 0.6f, 0.9f);
            case EventType.Earthquake: return new Color(0.8f, 0.55f, 0.25f);
            case EventType.MeteorShower: return new Color(1f, 0.45f, 0.1f);
            case EventType.WildGravity: return new Color(0.5f, 0.9f, 1f);
            default: return UnityEngine.Color.white;
        }
    }
}
