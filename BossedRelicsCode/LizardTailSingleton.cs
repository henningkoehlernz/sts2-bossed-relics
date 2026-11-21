using BaseLib.Abstracts;
using BaseLib.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace BossedRelics.BossedRelicsCode;

public class LizardTailSingleton() : CustomSingletonModel(HookType.Run)
{
    // new persistent field to track relic charges, displayed as counter
    public static readonly SavedSpireField<LizardTail, int> CountDown = new(() => 0, MainFile.ModId + ".CountDown");

    private static void ModifyCountdown(LizardTail relic, int amount)
    {
        CountDown[relic] = Math.Max(0, CountDown[relic] + amount);
        if (CountDown[relic] <= 0)
        {
            relic.WasUsed = false;
            relic.Status = RelicStatus.Normal;
        }
        relic.InvokeDisplayAmountChanged();
    }

    [HarmonyPatch(typeof(RelicModel), nameof(RelicModel.DisplayAmount), MethodType.Getter)]
    static class DisplayAmountPatch
    {
        [HarmonyPrefix]
        internal static bool BeforeGetDisplayAmount(RelicModel __instance, ref int __result)
        {
            if (__instance is LizardTail relic)
            {
                __result = CountDown[relic];
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(RelicModel), nameof(RelicModel.ShowCounter), MethodType.Getter)]
    static class ShowCounterPatch
    {
        [HarmonyPrefix]
        internal static bool BeforeGetShowCounter(RelicModel __instance, ref bool __result)
        {
            if (__instance is LizardTail relic && BossedModConfig.LizardTail)
            {
                __result = CountDown[relic] > 0;
                return false;
            }
            return true;
        }
    }

    public override async Task AfterRoomEntered(AbstractRoom room)
    {
        if (!BossedModConfig.LizardTail) return;
        Player? player = Util.GetPlayer();
        if (player is null || player.RunState.BaseRoom != room)
            return;
        foreach (RelicModel r in player.Relics)
            if (r is LizardTail relic)
                ModifyCountdown(relic,-1);
    }

    [HarmonyPatch(typeof(LizardTail), nameof(LizardTail.AfterPreventingDeath))]
    static class AfterPreventingDeathPatch
    {
        [HarmonyPostfix]
        internal static async Task AfterAfterPreventingDeath(Task __result, LizardTail __instance, Creature creature)
        {
            await __result;
            if (BossedModConfig.LizardTail)
                ModifyCountdown(__instance,5);
        }
    }
}
