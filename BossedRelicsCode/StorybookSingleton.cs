using BaseLib.Abstracts;
using BaseLib.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace BossedRelics.BossedRelicsCode;

public class StorybookSingleton() : CustomSingletonModel(HookType.Run)
{
    public static readonly SavedSpireField<Storybook, bool> Used = new(() => false, MainFile.ModId + ".Used");

    [HarmonyPatch(typeof(RelicModel), nameof(RelicModel.IsUsedUp), MethodType.Getter)]
    internal static class IsUsedUpPatch
    {
        internal static void Postfix(RelicModel __instance, ref bool __result)
        {
            if (BossedModConfig.Storybook
                && __instance is Storybook storybook
                // cannot use Owner as this screws up relic preview
                && LocalContext.IsMe(__instance._owner))
                __result = Used[storybook];
        }
    }

    public override async Task AfterRoomEntered(AbstractRoom room)
    {
        if (!BossedModConfig.Storybook) return;
        Player? player = Util.GetPlayer();
        if (player is null || player.RunState.BaseRoom != room)
            return;
        foreach (RelicModel r in player.Relics)
            if (r is Storybook storybook)
            {
                Used[storybook] = false;
                r.Status = RelicStatus.Normal;
            }
    }

    [HarmonyPatch(typeof(CreatureCmd), nameof(CreatureCmd.LoseMaxHp))]
    internal static class LoseMaxHpPatch
    {
        [HarmonyPrefix]
        internal static bool BeforeLoseMaxHp(
            PlayerChoiceContext choiceContext,
            Creature creature,
            Decimal amount,
            bool isFromCard,
            ref Task __result)
        {
            if (creature != creature.Player?.Creature)
                return true;
            foreach (Storybook storybook in Util.GetBossedRelics<Storybook>(creature.Player))
                if (!Used[storybook])
                {
                    storybook.Flash();
                    Used[storybook] = true;
                    storybook.Status = RelicStatus.Disabled;
                    //__result = CreatureCmd.GainMaxHp(creature, amount);
                    __result = Task.CompletedTask;
                    return false;
                }
            return true;
        }
    }
}
