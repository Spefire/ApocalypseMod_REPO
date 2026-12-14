using HarmonyLib;

internal static class MutationDirector
{
    public static void OnEnemySpawn(EnemyParent parent)
    {
        EnemyMutation mutation = parent.GetComponent<EnemyMutation>();

        if (mutation == null)
            return;

        if (!mutation.Rolled)
            mutation.Roll();

        mutation.BonusDropped = false;

        if (mutation.Type != MutationType.None)
            MutationRelay.Sync(parent, mutation.Type);
    }
}

[HarmonyPatch(typeof(EnemyParent), "Awake")]
internal static class EnemyMutationSetupPatch
{
    private static void Postfix(EnemyParent __instance)
    {
        if (__instance.GetComponent<EnemyMutation>() == null)
            __instance.gameObject.AddComponent<EnemyMutation>();

        if (__instance.GetComponent<MutationRelay>() == null)
            __instance.gameObject.AddComponent<MutationRelay>();
    }
}

[HarmonyPatch(typeof(EnemyParent), "SpawnRPC")]
internal static class EnemySpawnPatch
{
    private static void Prefix(EnemyParent __instance)
    {
        if (!Plugin.EnableMod.Value || !SemiFunc.IsMasterClientOrSingleplayer())
            return;

        MutationDirector.OnEnemySpawn(__instance);
    }
}
