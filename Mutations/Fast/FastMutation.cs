using HarmonyLib;

internal static class FastMutation
{
    public const float SpeedMultiplier = 1.5f;

    public static float GetMultiplier(EnemyNavMeshAgent agent)
    {
        EnemyMutation mutation = agent.GetComponentInParent<EnemyMutation>();

        return mutation != null && mutation.Type == MutationType.Fast ? SpeedMultiplier : 1f;
    }
}

[HarmonyPatch(typeof(EnemyNavMeshAgent), "OverrideAgent")]
internal static class FastOverrideAgentPatch
{
    private static void Prefix(EnemyNavMeshAgent __instance, ref float speed, ref float acceleration)
    {
        float multiplier = FastMutation.GetMultiplier(__instance);

        speed *= multiplier;
        acceleration *= multiplier;
    }
}

[HarmonyPatch(typeof(EnemyNavMeshAgent), "UpdateAgent")]
internal static class FastUpdateAgentPatch
{
    private static void Prefix(EnemyNavMeshAgent __instance, ref float speed, ref float acceleration)
    {
        float multiplier = FastMutation.GetMultiplier(__instance);

        speed *= multiplier;
        acceleration *= multiplier;
    }
}
