using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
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
        foreach (SandCastle r in Util.GetBossedRelics<SandCastle>(side, participants))
            RelicCounter.Set(r, 0);
    }

    public override async Task AfterCombatEnd(CombatRoom room)
    {
        foreach (SandCastle r in Util.GetBossedRelics<SandCastle>())
            r.InvokeDisplayAmountChanged();
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!cardPlay.Card.IsUpgraded)
            return;
        foreach (SandCastle r in Util.GetBossedRelics<SandCastle>(cardPlay.Player))
        {
            int threshold = r.DynamicVars.Cards.IntValue;
            int played = RelicCounter.Get(r) + 1;
            RelicCounter.Set(r, played);
            if (played == threshold)
            {
                r.Flash();
                await CreatureCmd.GainBlock(r.Owner.Creature, threshold, ValueProp.Unpowered, null);
            }
            r.InvokeDisplayAmountChanged();
        }
    }
}
