using BaseLib.Abstracts;
using BaseLib.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace BossedRelics.BossedRelicsCode;

public class StorybookSingleton() : CustomSingletonModel(HookType.Run)
{
    public static readonly SavedSpireField<Storybook, bool> Used = new(() => false, MainFile.ModId + ".Used");

    public override async Task AfterRoomEntered(AbstractRoom room)
    {
        if (!BossedModConfig.Storybook) return;
        Player? player = Util.GetPlayer();
        if (player is null || player.RunState.BaseRoom != room)
            return;
        foreach (RelicModel r in player.Relics)
            if (r is Storybook storybook)
                Used[storybook] = false;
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
            if (!BossedModConfig.Storybook
                || creature != creature.Player?.Creature
                || !LocalContext.IsMe(creature.Player))
                return true;
            foreach (RelicModel r in creature.Player.Relics)
                if (r is Storybook storybook && !Used[storybook])
                {
                    storybook.Flash();
                    Used[storybook] = true;
                    __result = CreatureCmd.GainMaxHp(creature, amount);
                    return false;
                }
            return true;
        }
    }
}
