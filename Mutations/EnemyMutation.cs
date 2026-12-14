using System.Collections.Generic;
using UnityEngine;

internal class EnemyMutation : MonoBehaviour
{
    private readonly Dictionary<Transform, Vector3> baseScales = new Dictionary<Transform, Vector3>();
    private float regenTimer;

    public MutationType Type { get; set; }
    public bool Rolled { get; private set; }
    public bool BonusDropped { get; set; }

    public bool Has(MutationType type)
    {
        return MutationInfo.Has(Type, type);
    }

    public void Roll()
    {
        Rolled = true;

        if (!Plugin.EnableMutations.Value)
            return;

        float chance = Plugin.DebugAllow ? 1f : MutationInfo.Chance;

        if (Random.value >= chance)
            return;

        Type = MutationInfo.Roll();

        if (Type == MutationType.None)
            return;

        EnemyHealth health = GetComponentInChildren<EnemyHealth>(true);

        if (health != null)
            health.health = Mathf.Max(1, Mathf.RoundToInt(health.health * MutationInfo.HealthMultiplier(Type)));
    }

    // Both the enemy logic and its physical body are scaled, since the visuals live under either depending on the prefab.
    public void ApplyScale()
    {
        float scale = MutationInfo.Scale(Type);
        Enemy enemy = GetComponentInChildren<Enemy>(true);
        EnemyRigidbody body = GetComponentInChildren<EnemyRigidbody>(true);

        if (enemy != null)
            SetScale(enemy.transform, scale);

        if (body != null)
            SetScale(body.transform, scale);
    }

    private void SetScale(Transform target, float scale)
    {
        if (!baseScales.ContainsKey(target))
            baseScales[target] = target.localScale;

        target.localScale = baseScales[target] * scale;
    }

    private void Update()
    {
        if (!Has(MutationType.Regenerating) || !SemiFunc.IsMasterClientOrSingleplayer())
            return;

        regenTimer += Time.deltaTime;

        if (regenTimer < RegeneratingMutation.Interval)
            return;

        regenTimer = 0f;
        RegeneratingMutation.Tick(GetComponent<EnemyParent>());
    }
}
