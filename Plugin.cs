using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using System.Collections.Generic;

[BepInPlugin(ModGUID, ModName, ModVersion)]
public class Plugin : BaseUnityPlugin
{
    public const string ModGUID = "com.spefire.apocalypsemod";
    public const string ModName = "ApocalypseMod";
    public const string ModVersion = "0.4.0";

    public static ConfigEntry<bool> EnableMod;
    public static ConfigEntry<bool> DebugMode;
    public static ConfigEntry<EventType> DebugEvent;

    internal static ConfigEntry<bool> EnableMutations;
    internal static ConfigEntry<bool> EnableEvents;
    internal static readonly Dictionary<MutationType, ConfigEntry<bool>> MutationToggles = new Dictionary<MutationType, ConfigEntry<bool>>();
    internal static readonly Dictionary<EventType, ConfigEntry<bool>> EventToggles = new Dictionary<EventType, ConfigEntry<bool>>();

    internal static ManualLogSource Log;

    public static bool DebugAllow
    {
        get { return DebugMode != null && DebugMode.Value; }
    }

    void Awake()
    {
        Log = Logger;

        EnableMod = Config.Bind(
            "General",
            "EnableMod",
            true,
            "Enable or disable the mod."
        );

        DebugMode = Config.Bind(
            "General",
            "DebugMode",
            false,
            "Mutates every enemy and triggers an event on every level. Requires a game restart."
        );

        DebugEvent = Config.Bind(
            "General",
            "DebugEvent",
            EventType.None,
            "Event forced on every level when DebugMode is on. None picks a random event."
        );

        EnableMutations = Config.Bind(
            "Mutations",
            "EnableMutations",
            true,
            "Enable enemy mutations. Only the host's setting matters."
        );

        foreach (MutationType type in MutationInfo.Pool)
        {
            MutationToggles[type] = Config.Bind(
                "Mutations",
                type.ToString(),
                true,
                "Allow the " + type + " mutation. Only the host's setting matters."
            );
        }

        EnableEvents = Config.Bind(
            "Events",
            "EnableEvents",
            true,
            "Enable apocalyptic events. Only the host's setting matters."
        );

        foreach (EventType type in EventInfo.All)
        {
            EventToggles[type] = Config.Bind(
                "Events",
                type.ToString(),
                true,
                "Allow the " + type + " event. Only the host's setting matters."
            );
        }

        Log.LogInfo($"{ModName} loaded...");

        var harmony = new Harmony(ModGUID);
        harmony.PatchAll();

        Log.LogInfo("...with Harmony patched !");
    }
}
