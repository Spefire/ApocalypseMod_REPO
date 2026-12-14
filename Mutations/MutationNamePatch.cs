using HarmonyLib;

[HarmonyPatch(typeof(ItemInfoUI), nameof(ItemInfoUI.ItemInfoText))]
internal static class MutationNamePatch
{
    private static void Prefix(ref string message, bool enemy)
    {
        if (!enemy || !Plugin.EnableMod.Value || PhysGrabber.instance == null)
            return;

        PhysGrabObject grabbed = Traverse.Create(PhysGrabber.instance).Field("grabbedPhysGrabObject").GetValue<PhysGrabObject>();

        if (grabbed == null)
            return;

        EnemyMutation mutation = grabbed.GetComponentInParent<EnemyMutation>();

        if (mutation == null || mutation.Type == MutationType.None)
            return;

        message = $"{message} ({MutationInfo.Label(mutation.Type)})";
    }
}
