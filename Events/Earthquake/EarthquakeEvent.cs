using System.Collections.Generic;
using UnityEngine;

internal class EarthquakeEvent : EventBehaviour
{
    private const float ShakeInterval = 0.2f;
    private const float ShakeStrength = 1.5f;
    private const float WarningShakeStrength = 0.5f;
    private const float KickInterval = 0.3f;
    private const float KickUp = 1.2f;
    private const float KickSide = 0.6f;

    private readonly List<PhysGrabObject> valuables = new List<PhysGrabObject>();
    private float shakeTimer;
    private float kickTimer;

    protected override EventType Type { get { return EventType.Earthquake; } }
    protected override float CalmMin { get { return 40f; } }
    protected override float CalmMax { get { return 80f; } }
    protected override float ActiveMin { get { return 8f; } }
    protected override float ActiveMax { get { return 12f; } }

    protected override void OnActiveStart()
    {
        valuables.Clear();

        if (!IsHost)
            return;

        foreach (ValuableObject valuable in FindObjectsByType<ValuableObject>(FindObjectsSortMode.None))
        {
            PhysGrabObject body = valuable.GetComponent<PhysGrabObject>();

            if (body != null)
                valuables.Add(body);
        }
    }

    protected override void Tick(EventPhase phase)
    {
        bool active = phase == EventPhase.Active;

        shakeTimer -= Time.deltaTime;

        if (shakeTimer <= 0f && GameDirector.instance != null)
        {
            shakeTimer = ShakeInterval;
            GameDirector.instance.CameraShake.Shake(active ? ShakeStrength : WarningShakeStrength, 0.3f);
        }

        if (!active || !IsHost)
            return;

        kickTimer -= Time.deltaTime;

        if (kickTimer > 0f)
            return;

        kickTimer = KickInterval;

        foreach (PhysGrabObject body in valuables)
        {
            if (body == null || body.rb == null || body.rb.isKinematic || body.grabbed)
                continue;

            body.OverrideIndestructible(KickInterval * 2f);
            body.rb.AddForce(new Vector3(Random.Range(-KickSide, KickSide), KickUp, Random.Range(-KickSide, KickSide)), ForceMode.VelocityChange);
        }
    }
}
