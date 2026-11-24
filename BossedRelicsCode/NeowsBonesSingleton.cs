using BaseLib.Abstracts;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Runs;

namespace BossedRelics.BossedRelicsCode;

public class NeowsBonesSingleton() : CustomSingletonModel(HookType.Combat)
{
    [HarmonyPatch(typeof(RelicModel), "ExtraHoverTips", MethodType.Getter)]
    internal static class HoverTipPatch
    {
        [HarmonyPostfix]
        internal static void AfterGetExtraHoverTips(RelicModel __instance, ref IEnumerable<IHoverTip> __result)
        {
            if (__instance is NeowsBones && BossedModConfig.NeowsBones)
                __result = [..__result, ..HoverTipFactory.FromPowerWithPowerHoverTips<DoomPower>()];
        }
    }

    public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        if (!BossedModConfig.NeowsBones
            || card.Type != CardType.Curse
            || !CombatManager.Instance.IsInProgress
            || !LocalContext.IsMe(card.Owner))
            return;
        foreach (RelicModel r in card.Owner.Relics)
            if (r is NeowsBones)
            {
                r.Flash();
                RunRngSet rng = r.Owner.RunState.Rng;
                int damage = 2 + rng.Niche.NextInt(6) + rng.Niche.NextInt(6);
                IEnumerable<Creature>? targets = r.Owner.Creature.CombatState?.Creatures.Where(c => c.IsHittable);
                await PowerCmd.Apply<DoomPower>(choiceContext, targets, damage, r.Owner.Creature, card);
            }
    }
}
