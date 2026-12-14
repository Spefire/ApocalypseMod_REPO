using HarmonyLib;
using UnityEngine;

internal static class RegeneratingMutation
{
    public const float Interval = 1f;
    private const float HealFraction = 0.04f;

    public static void Tick(EnemyParent parent)
    {
        if (parent == null || (parent.EnableObject != null && !parent.EnableObject.activeInHierarchy))
            return;

        EnemyHealth health = parent.GetComponentInChildren<EnemyHealth>(true);

        if (health == null)
            return;

        Traverse state = Traverse.Create(health);

        int current = state.Field("healthCurrent").GetValue<int>();

        if (state.Field("dead").GetValue<bool>() || current <= 0 || current >= health.health)
            return;

        int amount = Mathf.Max(1, Mathf.RoundToInt(health.health * HealFraction));

        health.Heal(Mathf.Min(amount, health.health - current));
    }
}
