using System.Collections.Generic;
using UnityEngine;

internal class WildGravityEvent : EventBehaviour
{
    private const float Drag = 0.5f;
    private const float RefreshInterval = 1f;
    private const float LiftMin = 0.5f;
    private const float LiftMax = 1.5f;
    private const float SpinMax = 2f;
    private const float LandingProtection = 4f;

    private readonly List<PhysGrabObject> bodies = new List<PhysGrabObject>();
    private float refreshTimer;

    protected override EventType Type { get { return EventType.WildGravity; } }
    protected override float CalmMin { get { return 40f; } }
    protected override float CalmMax { get { return 80f; } }

    protected override void OnActiveStart()
    {
        if (!IsHost)
            return;

        Refresh();

        foreach (PhysGrabObject body in bodies)
        {
            if (body.rb == null || body.rb.isKinematic || body.grabbed)
                continue;

            body.rb.AddForce(Vector3.up * Random.Range(LiftMin, LiftMax), ForceMode.VelocityChange);
            body.rb.AddTorque(Random.insideUnitSphere * SpinMax, ForceMode.VelocityChange);
        }
    }

    protected override void Tick(EventPhase phase)
    {
        if (phase != EventPhase.Active)
            return;

        if (PlayerController.instance != null)
            PlayerController.instance.AntiGravity(0.1f);

        if (!IsHost)
            return;

        refreshTimer -= Time.deltaTime;

        if (refreshTimer <= 0f)
            Refresh();

        foreach (PhysGrabObject body in bodies)
        {
            if (body == null)
                continue;

            body.OverrideZeroGravity();
            body.OverrideDrag(Drag);
            body.OverrideAngularDrag(Drag);
        }
    }

    protected override void Restore()
    {
        foreach (PhysGrabObject body in bodies)
        {
            if (body != null)
                body.OverrideIndestructible(LandingProtection);
        }

        bodies.Clear();
    }

    private void Refresh()
    {
        refreshTimer = RefreshInterval;
        bodies.Clear();

        foreach (PhysGrabObject body in FindObjectsByType<PhysGrabObject>(FindObjectsSortMode.None))
        {
            if (body.GetComponent<EnemyRigidbody>() == null)
                bodies.Add(body);
        }
    }
}
