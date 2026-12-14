using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

[BepInPlugin(ModGUID, ModName, ModVersion)]
public class Plugin : BaseUnityPlugin
{
    public const string ModGUID = "com.spefire.apocalypsemod";
    public const string ModName = "ApocalypseMod";
    public const string ModVersion = "0.1.0";

    public static ConfigEntry<bool> EnableMod;
    public static ConfigEntry<bool> DebugMode;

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
            "Mutates every enemy. Requires a game restart."
        );

        Log.LogInfo($"{ModName} loaded...");

        var harmony = new Harmony(ModGUID);
        harmony.PatchAll();

        Log.LogInfo("...with Harmony patched !");
    }
}
