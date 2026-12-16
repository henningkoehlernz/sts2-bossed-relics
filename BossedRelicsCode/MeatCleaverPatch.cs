using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.RestSite;

namespace BossedRelics.BossedRelicsCode;

[HarmonyPatch(typeof(CookRestSiteOption), nameof(CookRestSiteOption.OnSelect))]
public static class MeatCleaverPatch
{
    public static void Postfix(CookRestSiteOption __instance)
    {
        if (BossedModConfig.MeatCleaver
            && LocalContext.IsMe(__instance.Owner))
        {
            PlayerCmd.MimicRestSiteHeal(__instance.Owner, false);
        }
    }
}
