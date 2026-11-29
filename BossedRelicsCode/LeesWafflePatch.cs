using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BossedRelics.BossedRelicsCode;

[HarmonyPatch(typeof(CreatureCmd), nameof(CreatureCmd.GainMaxHp))]
public static class LeesWafflePatch
{
    [HarmonyPostfix]
    internal static async Task AfterGainMaxHp(Task __result, Creature creature, Decimal amount)
    {
        await __result;
        if (creature.Player is null)
            return;
        foreach (LeesWaffle r in Util.GetBossedRelics<LeesWaffle>(creature.Player))
        {
            r.Flash();
            await CreatureCmd.Heal(creature, amount);
        }
    }
}
