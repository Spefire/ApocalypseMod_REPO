using ExitGames.Client.Photon;
using HarmonyLib;
using Photon.Pun;
using Photon.Realtime;

internal static class ModNetwork
{
    private const string PlayerPropertyKey = "ApocalypseMod";

    public static void Announce()
    {
        if (!PhotonNetwork.InRoom)
            return;

        Player local = PhotonNetwork.LocalPlayer;

        if (local == null || local.CustomProperties.ContainsKey(PlayerPropertyKey))
            return;

        local.SetCustomProperties(new Hashtable { { PlayerPropertyKey, Plugin.ModVersion } });
    }

    public static bool HasMod(Player player)
    {
        return player != null && (player.IsLocal || player.CustomProperties.ContainsKey(PlayerPropertyKey));
    }

    public static int RpcToModdedPlayers(PhotonView view, string method, params object[] args)
    {
        if (view == null)
            return 0;

        int sent = 0;

        foreach (Player player in PhotonNetwork.PlayerList)
        {
            if (!HasMod(player))
                continue;

            view.RPC(method, player, args);
            sent++;
        }

        return sent;
    }
}

[HarmonyPatch(typeof(RunManager), "Update")]
internal static class ModController
{
    private static void Postfix()
    {
        if (Plugin.EnableMod.Value)
            ModNetwork.Announce();
    }
}
