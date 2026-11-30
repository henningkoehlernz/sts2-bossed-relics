using BaseLib.Abstracts;
using HarmonyLib;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace BossedRelics.BossedRelicsCode;

public class LizardTailSingleton : CustomSingletonModel
{
    public LizardTailSingleton() : base(HookType.Run)
    {
        RelicCounter.Create<LizardTail>(rc => rc.Counter > 0, rc => rc.Counter);
    }

    private static void ModifyCountdown(LizardTail relic, int amount)
    {
        int newVal = Math.Max(0, RelicCounter.Get(relic) + amount);
        if (newVal <= 0)
        {
            relic.WasUsed = false;
            relic.Status = RelicStatus.Normal;
        }
        RelicCounter.Set(relic, newVal);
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
            if (BossedModConfig.LizardTail && LocalContext.IsMe(creature.Player))
                ModifyCountdown(__instance,5);
        }
    }
}
