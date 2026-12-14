using HarmonyLib;
using System.Collections.Generic;
using UnityEngine;

internal class BloodMoonEvent : EventBehaviour
{
    public const float ValueMultiplier = 1.5f;
    public const int ExtraEnemiesTier1 = 2;
    public const int ExtraEnemiesTier2 = 1;

    private static readonly Color Ambient = new Color(0.4f, 0.04f, 0.04f);
    private static readonly Color Fog = new Color(0.25f, 0.01f, 0.01f);

    protected override EventType Type { get { return EventType.BloodMoon; } }
    protected override bool Phased { get { return false; } }

    protected override void Tick(EventPhase phase)
    {
        if (EnvironmentDirector.Instance == null)
            return;

        EnvironmentDirector.Instance.OverrideAmbientColor(Ambient);
        EnvironmentDirector.Instance.OverrideFogColor(Fog);
    }
}

[HarmonyPatch(typeof(EnemyDirector), nameof(EnemyDirector.AmountSetup))]
internal static class BloodMoonEnemiesPatch
{
    private static void Postfix(EnemyDirector __instance)
    {
        if (!EventDirector.Is(EventType.BloodMoon))
            return;

        Traverse director = Traverse.Create(__instance);

        Add(director, __instance.enemiesDifficulty1, BloodMoonEvent.ExtraEnemiesTier1);
        Add(director, __instance.enemiesDifficulty2, BloodMoonEvent.ExtraEnemiesTier2);
    }

    private static void Add(Traverse director, List<EnemySetup> pool, int count)
    {
        if (pool == null || pool.Count == 0)
            return;

        for (int i = 0; i < count; i++)
            director.Method("PickEnemies", pool).GetValue();

        director.Field("totalAmount").SetValue(director.Field("totalAmount").GetValue<int>() + count);
    }
}

[HarmonyPatch(typeof(ValuableObject), nameof(ValuableObject.DollarValueSetLogic))]
internal static class BloodMoonValuablePatch
{
    private static void Prefix(ValuableObject __instance, out bool __state)
    {
        __state = Traverse.Create(__instance).Field("dollarValueSet").GetValue<bool>();
    }

    private static void Postfix(ValuableObject __instance, bool __state)
    {
        if (__state || !EventDirector.Is(EventType.BloodMoon))
            return;

        Traverse valuable = Traverse.Create(__instance);

        if (valuable.Field("dollarValueOverride").GetValue<int>() != 0)
            return;

        float value = Mathf.Round(valuable.Field("dollarValueOriginal").GetValue<float>() * BloodMoonEvent.ValueMultiplier / 100f) * 100f;

        valuable.Field("dollarValueOriginal").SetValue(value);
        valuable.Field("dollarValueCurrent").SetValue(value);
    }
}
