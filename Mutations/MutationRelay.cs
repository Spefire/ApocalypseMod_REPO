using Photon.Pun;
using UnityEngine;

internal class MutationRelay : MonoBehaviour
{
    // Only the host decides mutations; clients just receive them to show the label.
    [PunRPC]
    public void SetMutationRPC(int type, PhotonMessageInfo info = default(PhotonMessageInfo))
    {
        if (info.Sender == null || !info.Sender.IsMasterClient)
            return;

        Apply((MutationType)type);
    }

    public static void Sync(EnemyParent parent, MutationType type)
    {
        MutationRelay relay = parent.GetComponent<MutationRelay>();

        if (relay == null)
            return;

        if (!SemiFunc.IsMultiplayer())
        {
            relay.Apply(type);
            return;
        }

        ModNetwork.RpcToModdedPlayers(parent.GetComponent<PhotonView>(), nameof(SetMutationRPC), (int)type);
    }

    private void Apply(MutationType type)
    {
        EnemyMutation mutation = GetComponent<EnemyMutation>();

        if (mutation == null || !Plugin.EnableMod.Value)
            return;

        mutation.Type = type;

        if (mutation.Label == null && type != MutationType.None)
            mutation.Label = MutationLabel.Create(GetComponent<EnemyParent>(), type);
    }
}
