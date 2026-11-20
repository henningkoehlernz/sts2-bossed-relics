using HarmonyLib;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace BossedRelics.BossedRelicsCode;

/*
MegaCrit.Sts2.Core.Models.RelicModel:
public LocString Description => new LocString("relics", this.Id.Entry + ".description");
public LocString EventDescription
{
 get => LocString.GetIfExists("relics", this.Id.Entry + ".eventDescription") ?? this.Description;
}
*/

[HarmonyPatch(typeof(RelicModel))]
internal static class RelicModelPatch
{
    internal static bool BossedDescription(RelicModel __instance, ref LocString __result)
    {
        if (BossedModConfig.IsBossed(__instance, false))
        {
            LocString? description = LocString.GetIfExists("relics", __instance.Id.Entry + ".bossed");
            if (description != null)
            {
                __result = description;
                return false;
            }
        }
        return true;
    }

    [HarmonyPrefix]
    [HarmonyPatch(nameof(RelicModel.Description), MethodType.Getter)]
    internal static bool BeforeDescription(RelicModel __instance, ref LocString __result)
    {
        return BossedDescription(__instance, ref __result);
    }

    [HarmonyPrefix]
    [HarmonyPatch(nameof(RelicModel.EventDescription), MethodType.Getter)]
    internal static bool BeforeEventDescription(RelicModel __instance, ref LocString __result)
    {
        return BossedDescription(__instance, ref __result);
    }
}
