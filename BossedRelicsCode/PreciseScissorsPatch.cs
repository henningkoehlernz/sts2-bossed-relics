using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BossedRelics.BossedRelicsCode;

/*
MegaCrit.Sts2.Core.Entities.Merchant.MerchantCardRemovalEntry:
public static int PriceIncrease
{
    get => AscensionHelper.GetValueIfAscension(AscensionLevel.Inflation, 50, 25);
}
*/

[HarmonyPatch(typeof(MerchantCardRemovalEntry), nameof(MerchantCardRemovalEntry.PriceIncrease), MethodType.Getter)]
public class PreciseScissorsPatch
{
    [HarmonyPrefix]
    internal static bool BeforePriceIncrease(MerchantCardRemovalEntry __instance, ref int __result)
    {
        if (!BossedModConfig.PreciseScissors)
            return true;
        Player? player = MainFile.GetPlayer();
        if (player is not null)
        {
            PreciseScissors? relic = player.GetRelic<PreciseScissors>();
            if (relic is not null)
            {
                __result = AscensionHelper.GetValueIfAscension(AscensionLevel.Inflation, 10, 5);
                return false;
            }
        }
        return true;
    }
}
