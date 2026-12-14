using HarmonyLib;
using System.Collections.Generic;
using UnityEngine;

internal class MeteorShowerEvent : EventBehaviour
{
    private const float IntervalMin = 1.5f;
    private const float IntervalMax = 3.5f;
    private const float ImpactDelay = 2.5f;
    private const float DistanceMin = 2.5f;
    private const float DistanceMax = 9f;
    private const float GroundSearch = 5f;
    private const int Attempts = 6;

    private float nextMeteor;

    protected override EventType Type { get { return EventType.MeteorShower; } }
    protected override float CalmMin { get { return 40f; } }
    protected override float CalmMax { get { return 70f; } }
    protected override float ActiveMin { get { return 20f; } }
    protected override float ActiveMax { get { return 30f; } }

    protected override void Tick(EventPhase phase)
    {
        if (phase != EventPhase.Active || !IsHost)
            return;

        nextMeteor -= Time.deltaTime;

        if (nextMeteor > 0f)
            return;

        nextMeteor = Random.Range(IntervalMin, IntervalMax);

        Vector3 point;

        if (TryPickImpact(out point))
            EventRelay.Meteor(point, ImpactDelay);
    }

    private static bool TryPickImpact(out Vector3 point)
    {
        point = Vector3.zero;

        List<PlayerAvatar> targets = new List<PlayerAvatar>();

        foreach (PlayerAvatar player in SemiFunc.PlayerGetList())
        {
            if (player == null || Traverse.Create(player).Field("isDisabled").GetValue<bool>() || Traverse.Create(player).Field("deadSet").GetValue<bool>())
                continue;

            if (SemiFunc.IsMultiplayer() && !ModNetwork.HasMod(player.photonView.Owner))
                continue;

            targets.Add(player);
        }

        if (targets.Count == 0)
            return false;

        Vector3 origin = targets[Random.Range(0, targets.Count)].transform.position;
        int ground = LayerMask.GetMask("Default");

        for (int i = 0; i < Attempts; i++)
        {
            Vector2 offset = Random.insideUnitCircle.normalized * Random.Range(DistanceMin, DistanceMax);
            Vector3 probe = origin + new Vector3(offset.x, 1f, offset.y);
            RaycastHit hit;

            if (!Physics.Raycast(probe, Vector3.down, out hit, GroundSearch, ground))
                continue;

            if (Physics.Linecast(origin + Vector3.up, hit.point + Vector3.up * 0.8f, ground))
                continue;

            point = hit.point;
            return true;
        }

        return false;
    }
}

internal class MeteorStrike : MonoBehaviour
{
    public const int PlayerDamage = 10;
    public const int EnemyDamage = 50;
    public const float Size = 0.8f;
    public const float ForceMultiplier = 2f;

    private const float StartHeight = 35f;

    private static ParticleScriptExplosion explosion;

    private Vector3 target;
    private float delay;
    private float elapsed;
    private Light fireball;
    private Light marker;

    public static void Create(Vector3 position, float delay)
    {
        GameObject strike = new GameObject("Meteor");
        strike.transform.position = position;
        strike.AddComponent<MeteorStrike>().Init(position, delay);
    }

    private void Init(Vector3 position, float time)
    {
        target = position;
        delay = Mathf.Max(0.5f, time);

        marker = CreateLight(position + Vector3.up * 0.3f, new Color(1f, 0.1f, 0.05f), 4f);
        fireball = CreateLight(position + Vector3.up * StartHeight, new Color(1f, 0.55f, 0.15f), 10f);
    }

    private Light CreateLight(Vector3 position, Color color, float range)
    {
        GameObject child = new GameObject("Light");
        child.transform.SetParent(transform, true);
        child.transform.position = position;

        Light light = child.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = color;
        light.range = range;
        light.shadows = LightShadows.None;

        return light;
    }

    private void Update()
    {
        elapsed += Time.deltaTime;

        float progress = Mathf.Clamp01(elapsed / delay);

        marker.intensity = (0.5f + 0.5f * Mathf.Sin(elapsed * 12f)) * 3f * progress;
        fireball.transform.position = Vector3.Lerp(target + Vector3.up * StartHeight, target + Vector3.up * 0.5f, progress * progress);
        fireball.intensity = 2f + progress * 6f;

        if (progress >= 1f)
        {
            Explode();
            Destroy(gameObject);
        }
    }

    private void Explode()
    {
        ParticleScriptExplosion source = GetExplosion();

        if (source != null)
            source.Spawn(target + Vector3.up * 0.3f, Size, PlayerDamage, EnemyDamage, ForceMultiplier);
    }

    private static ParticleScriptExplosion GetExplosion()
    {
        if (explosion != null)
            return explosion;

        GameObject prefab = Resources.Load<GameObject>("Items/Item Grenade Explosive");
        ParticleScriptExplosion template = prefab != null ? prefab.GetComponentInChildren<ParticleScriptExplosion>(true) : null;

        if (template == null || template.explosionPreset == null)
        {
            Plugin.Log.LogWarning("No explosion preset found, meteor skipped.");
            return null;
        }

        explosion = new GameObject("Meteor Explosion").AddComponent<ParticleScriptExplosion>();
        explosion.explosionPreset = template.explosionPreset;

        return explosion;
    }
}
