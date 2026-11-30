using BaseLib.Abstracts;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;

namespace BossedRelics.BossedRelicsCode;

public class DistinguishedCapeSingleton : CustomSingletonModel
{
    private static int _intangibleTurns = 0;

    public DistinguishedCapeSingleton() : base(HookType.Combat)
    {
        RelicCounter.CreateStateless<DistinguishedCape>(
            rc => CombatManager.Instance.IsInProgress,
            rc => DisplayAmount(rc.Relic));
    }

    private static int DisplayAmount(RelicModel relic)
    {
        int turnNumber = relic.Owner.PlayerCombatState?.TurnNumber ?? 1;
        return 6 * Math.Max(1, turnNumber - _intangibleTurns);
    }

    public override async Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        foreach (DistinguishedCape r in Util.GetBossedRelics<DistinguishedCape>(side, participants))
            r.InvokeDisplayAmountChanged();
    }

    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        foreach (DistinguishedCape r in Util.GetBossedRelics<DistinguishedCape>(side, participants))
            if (r.Owner.HasPower<IntangiblePower>())
            {
                _intangibleTurns++;
                break;
            }
    }

    public override async Task AfterCombatEnd(CombatRoom room)
    {
        _intangibleTurns = 0;
        foreach (DistinguishedCape r in Util.GetBossedRelics<DistinguishedCape>())
            r.InvokeDisplayAmountChanged();
    }

    public override Decimal ModifyHpLostAfterOsty(
        Creature target,
        Decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        if (target != target.Player?.Creature)
            return amount;
        foreach (DistinguishedCape r in Util.GetBossedRelics<DistinguishedCape>(target.Player))
        {
            int cap = DisplayAmount(r);
            if (cap < amount)
            {
                MainFile.Logger.Info($"Distinguished Cape: reduced HP loss {amount} -> {cap}");
                r.Flash();
                return cap;
            }
        }
        return amount;
    }

    public override Decimal ModifyDamageCap(
        Creature? target,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (target is null || target != target.Player?.Creature)
            return Decimal.MaxValue;
        foreach (DistinguishedCape r in Util.GetBossedRelics<DistinguishedCape>(target.Player))
            return DisplayAmount(r);
        return Decimal.MaxValue;
    }
}
