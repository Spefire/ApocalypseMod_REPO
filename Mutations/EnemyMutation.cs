using UnityEngine;

internal class EnemyMutation : MonoBehaviour
{
    private float regenTimer;

    public MutationType Type { get; set; }
    public bool Rolled { get; private set; }
    public bool BonusDropped { get; set; }
    public MutationLabel Label { get; set; }

    public void Roll()
    {
        Rolled = true;

        float chance = Plugin.DebugAllow ? 1f : MutationInfo.Chance;

        if (Random.value >= chance)
            return;

        Type = MutationInfo.Pool[Random.Range(0, MutationInfo.Pool.Length)];

        EnemyParent parent = GetComponent<EnemyParent>();

        if (Type == MutationType.Golden)
            GoldenMutation.Apply(parent);
    }

    private void Update()
    {
        if (Type != MutationType.Regenerating || !SemiFunc.IsMasterClientOrSingleplayer())
            return;

        regenTimer += Time.deltaTime;

        if (regenTimer < RegeneratingMutation.Interval)
            return;

        regenTimer = 0f;
        RegeneratingMutation.Tick(GetComponent<EnemyParent>());
    }
}
