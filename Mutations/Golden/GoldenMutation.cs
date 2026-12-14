using HarmonyLib;
using Photon.Pun;
using UnityEngine;

internal static class GoldenMutation
{
    private const float HealthMultiplier = 1.5f;
    private const float DropHeight = 0.5f;

    public static void Apply(EnemyParent parent)
    {
        EnemyHealth health = parent.GetComponentInChildren<EnemyHealth>(true);

        if (health != null)
            health.health = Mathf.RoundToInt(health.health * HealthMultiplier);
    }

    // Drops one extra valuable, one tier above the vanilla one, when the enemy dies.
    public static void DropBonus(EnemyParent parent)
    {
        EnemyHealth health = parent.GetComponentInChildren<EnemyHealth>(true);
        Enemy enemy = parent.GetComponentInChildren<Enemy>(true);
        AssetManager assets = AssetManager.instance;

        if (health == null || enemy == null || assets == null || !health.spawnValuable)
            return;

        if (Traverse.Create(health).Field("healthCurrent").GetValue<int>() > 0)
            return;

        if (Traverse.Create(parent).Field("valuableSpawnTimer").GetValue<float>() <= 0f)
            return;

        GameObject prefab = parent.difficulty == EnemyParent.Difficulty.Difficulty1 ? assets.enemyValuableMedium : assets.enemyValuableBig;
        Transform anchor = enemy.CustomValuableSpawnTransform != null ? enemy.CustomValuableSpawnTransform : enemy.CenterTransform;

        if (prefab == null || anchor == null)
            return;

        Vector3 position = anchor.position + Vector3.up * DropHeight;

        if (SemiFunc.IsMultiplayer())
            PhotonNetwork.InstantiateRoomObject("Valuables/" + prefab.name, position, Quaternion.identity, 0);
        else
            Object.Instantiate(prefab, position, Quaternion.identity);

        parent.GetComponent<EnemyMutation>().BonusDropped = true;
    }
}

[HarmonyPatch(typeof(EnemyParent), "Despawn")]
internal static class GoldenDropPatch
{
    private static void Postfix(EnemyParent __instance)
    {
        if (!SemiFunc.IsMasterClientOrSingleplayer())
            return;

        EnemyMutation mutation = __instance.GetComponent<EnemyMutation>();

        if (mutation == null || mutation.Type != MutationType.Golden || mutation.BonusDropped)
            return;

        GoldenMutation.DropBonus(__instance);
    }
}
