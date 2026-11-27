using BaseLib.Abstracts;
using BaseLib.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;

namespace BossedRelics.BossedRelicsCode;

public class SandCastleSingleton : CustomSingletonModel
{
    public SandCastleSingleton() : base(HookType.Combat)
    {
        RelicCounter.Create<SandCastle>(
            rc => CombatManager.Instance.IsInProgress,
            rc => rc.Counter);
    }

    public override async Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (!BossedModConfig.SandCastle) return;
        foreach (RelicModel r in Util.TurnPlayer(side, participants)?.Relics ?? [])
            if (r is SandCastle relic)
                RelicCounter.Set(relic, 0);
    }

    public override async Task AfterCombatEnd(CombatRoom room)
    {
        if (!BossedModConfig.SandCastle) return;
        foreach (RelicModel r in Util.GetPlayer()?.Relics ?? [])
            if (r is SandCastle)
                r.InvokeDisplayAmountChanged();
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!BossedModConfig.SandCastle
            || !cardPlay.Card.IsUpgraded
            || !LocalContext.IsMe(cardPlay.Player))
            return;
        foreach (RelicModel r in cardPlay.Player.Relics)
            if (r is SandCastle relic)
            {
                int threshold = r.DynamicVars.Cards.IntValue;
                int played = RelicCounter.Get(relic) + 1;
                RelicCounter.Set(relic, played);
                if (played == threshold)
                {
                    r.Flash();
                    await CreatureCmd.GainBlock(r.Owner.Creature, threshold, ValueProp.Unpowered, null);
                }
                r.InvokeDisplayAmountChanged();
            }
    }
}
