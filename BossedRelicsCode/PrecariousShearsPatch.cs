using HarmonyLib;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes.Screens.Shops;

namespace BossedRelics.BossedRelicsCode;

/*
MegaCrit.Sts2.Core.Nodes.Screens.Shops.NMerchantCardRemoval:
public void OnCardRemovalUsed()
{
    this._removalEntry.SetUsed();
    this.UpdateVisual();
}
*/

[HarmonyPatch(typeof(NMerchantCardRemoval), nameof(NMerchantCardRemoval.OnCardRemovalUsed))]
public class PrecariousShearsPatch
{
    [HarmonyPrefix]
    internal static bool BeforeOnCardRemovalUsed(NMerchantCardRemoval __instance)
    {
        if (!BossedModConfig.PrecariousShears
            || __instance.Player == null
            || !LocalContext.IsMe(__instance.Player))
            return true;
        PrecariousShears? relic = __instance.Player.GetRelic<PrecariousShears>();
        if (relic is not null)
        {
            __instance._removalEntry.CalcCost();
            return false;
        }
        return true;
    }
}
