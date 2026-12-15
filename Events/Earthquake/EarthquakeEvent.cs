using System.Collections.Generic;
using UnityEngine;

internal class EarthquakeEvent : EventBehaviour
{
    private const float ShakeInterval = 0.2f;
    private const float ShakeStrength = 1.5f;
    private const float WarningShakeStrength = 0.5f;
    private const float KickInterval = 0.3f;
    private const float KickUp = 1.4f;
    private const float KickSide = 0.8f;

    private static readonly Color Ambient = new Color(0.4f, 0.28f, 0.05f);
    private static readonly Color Fog = new Color(0.32f, 0.22f, 0.04f);

    private readonly List<PhysGrabObject> valuables = new List<PhysGrabObject>();
    private float shakeTimer;
    private float kickTimer;

    protected override EventType Type { get { return EventType.Earthquake; } }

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
        Tint(Ambient, Fog);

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
