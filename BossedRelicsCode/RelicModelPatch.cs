using HarmonyLib;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace BossedRelics.BossedRelicsCode;

/*
MegaCrit.Sts2.Core.Models.RelicModel:
public LocString Description => new LocString("relics", this.Id.Entry + ".description");
*/

[HarmonyPatch(typeof(RelicModel), nameof(RelicModel.Description), MethodType.Getter)]
internal static class RelicModelPatch
{
    [HarmonyPrefix]
    internal static bool BeforeDescription(RelicModel __instance, ref LocString __result)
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
}
