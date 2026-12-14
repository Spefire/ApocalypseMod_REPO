using Photon.Pun;
using UnityEngine;

internal class EventRelay : MonoBehaviour
{
    [PunRPC]
    public void StartEventRPC(int type, int seed, PhotonMessageInfo info = default(PhotonMessageInfo))
    {
        if (!FromHost(info))
            return;

        Begin((EventType)type, seed);
    }

    [PunRPC]
    public void MeteorRPC(Vector3 position, float delay, PhotonMessageInfo info = default(PhotonMessageInfo))
    {
        if (!FromHost(info) || !Plugin.EnableMod.Value)
            return;

        MeteorStrike.Create(position, delay);
    }

    public static void StartEvent(EventType type, int seed)
    {
        Send(nameof(StartEventRPC), r => r.Begin(type, seed), (int)type, seed);
    }

    public static void Meteor(Vector3 position, float delay)
    {
        Send(nameof(MeteorRPC), r => MeteorStrike.Create(position, delay), position, delay);
    }

    private static void Send(string method, System.Action<EventRelay> local, params object[] args)
    {
        PlayerAvatar avatar = PlayerAvatar.instance;

        if (avatar == null)
            return;

        EventRelay relay = avatar.GetComponent<EventRelay>();

        if (relay == null)
            return;

        if (!SemiFunc.IsMultiplayer())
        {
            local(relay);
            return;
        }

        ModNetwork.RpcToModdedPlayers(avatar.photonView, method, args);
    }

    private bool FromHost(PhotonMessageInfo info)
    {
        PlayerAvatar avatar = GetComponent<PlayerAvatar>();

        return info.Sender != null && info.Sender.IsMasterClient && avatar != null && info.Sender == avatar.photonView.Owner;
    }

    private void Begin(EventType type, int seed)
    {
        if (!Plugin.EnableMod.Value)
            return;

        foreach (EventBehaviour previous in GetComponents<EventBehaviour>())
            Destroy(previous);

        EventBehaviour behaviour = null;

        switch (type)
        {
            case EventType.BloodMoon: behaviour = gameObject.AddComponent<BloodMoonEvent>(); break;
            case EventType.Blackout: behaviour = gameObject.AddComponent<BlackoutEvent>(); break;
            case EventType.Earthquake: behaviour = gameObject.AddComponent<EarthquakeEvent>(); break;
            case EventType.MeteorShower: behaviour = gameObject.AddComponent<MeteorShowerEvent>(); break;
            case EventType.WildGravity: behaviour = gameObject.AddComponent<WildGravityEvent>(); break;
        }

        if (behaviour != null)
            behaviour.Begin(seed);
    }
}
