using HarmonyLib;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BossedRelics.BossedRelicsCode;

[HarmonyPatch(typeof(Hook), nameof(Hook.ModifyBlock))]
public static class KifudaPatch
{
    [HarmonyPostfix]
    internal static Decimal AfterModifyBlock(
        Decimal __result,
        CardModel? cardSource,
        IEnumerable<AbstractModel> modifiers)
    {
        int minBlock = 4;
        if (!BossedModConfig.Kifuda
            || cardSource?.Enchantment is null
            || __result >= minBlock
            || !LocalContext.IsMe(cardSource.Owner))
            return __result;
        Kifuda? relic = cardSource.Owner.GetRelic<Kifuda>();
        if (relic is not null)
        {
            __result = minBlock;
            modifiers.AddItem(relic);
        }
        return __result;
    }
}
