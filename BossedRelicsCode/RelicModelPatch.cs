using HarmonyLib;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace BossedRelics.BossedRelicsCode;

/*
MegaCrit.Sts2.Core.Models.RelicModel:
public LocString Description => new LocString("relics", this.Id.Entry + ".description");
*/

internal static class RelicModelPatch
{

    [HarmonyPatch(typeof(RelicModel), nameof(RelicModel.Description), MethodType.Getter)]
    static class DescriptionPatch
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

}
