using HarmonyLib;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BossedRelics.BossedRelicsCode;

[HarmonyPatch(typeof(Ectoplasm), nameof(Ectoplasm.ModifyGoldGained))]
public static class EctoplasmPatch
{
    [HarmonyPrefix]
    internal static bool BeforeModifyGoldGain(Ectoplasm __instance, Player player, Decimal amount, ref Decimal __result)
    {
        if (BossedModConfig.Ectoplasm && LocalContext.IsMe(player))
        {
            __instance.Flash();
            __result = amount / 2;
            return false;
        }
        return true;
    }
}
