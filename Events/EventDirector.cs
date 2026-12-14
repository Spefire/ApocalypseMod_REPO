using HarmonyLib;
using System.Collections.Generic;
using UnityEngine;

internal static class EventDirector
{
    private static LevelGenerator rolledFor;
    private static EventType current;

    public static EventType HostEvent
    {
        get
        {
            if (!Plugin.EnableMod.Value || !SemiFunc.IsMasterClientOrSingleplayer() || !SemiFunc.RunIsLevel() || LevelGenerator.Instance == null)
                return EventType.None;

            if (rolledFor != LevelGenerator.Instance)
            {
                rolledFor = LevelGenerator.Instance;
                current = Roll();
                Plugin.Log.LogInfo("Event for this level: " + current);
            }

            return current;
        }
    }

    public static bool Is(EventType type)
    {
        return HostEvent == type;
    }

    private static EventType Roll()
    {
        if (Plugin.DebugAllow && Plugin.DebugEvent.Value != EventType.None)
            return Plugin.DebugEvent.Value;

        List<EventType> enabled = new List<EventType>();

        if (Plugin.EnableEvents.Value)
        {
            foreach (EventType type in EventInfo.All)
            {
                if (Plugin.EventToggles[type].Value)
                    enabled.Add(type);
            }
        }

        if (enabled.Count == 0)
            return EventType.None;

        if (Plugin.DebugAllow || Random.value < EventInfo.ChancePerLevel)
            return enabled[Random.Range(0, enabled.Count)];

        return EventType.None;
    }
}

[HarmonyPatch(typeof(PlayerAvatar), "Awake")]
internal static class EventRelayPatch
{
    private static void Postfix(PlayerAvatar __instance)
    {
        if (__instance.GetComponent<EventRelay>() == null)
            __instance.gameObject.AddComponent<EventRelay>();
    }
}

[HarmonyPatch(typeof(SemiFunc), nameof(SemiFunc.OnLevelGenDone))]
internal static class EventStartPatch
{
    private static void Postfix()
    {
        EventType type = EventDirector.HostEvent;

        if (type != EventType.None)
            EventRelay.StartEvent(type, Random.Range(1, int.MaxValue));
    }
}
