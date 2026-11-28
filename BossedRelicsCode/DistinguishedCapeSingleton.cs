using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;

namespace BossedRelics.BossedRelicsCode;

public class DistinguishedCapeSingleton : CustomSingletonModel
{
    public DistinguishedCapeSingleton() : base(HookType.Combat)
    {
        RelicCounter.CreateStateless<DistinguishedCape>(
            rc => CombatManager.Instance.IsInProgress,
            rc => DisplayAmount(rc.Relic));
    }

    private static int DisplayAmount(RelicModel relic)
    {
        int turnNumber = relic.Owner.PlayerCombatState?.TurnNumber ?? 1;
        return 3 * turnNumber;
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

    public override async Task AfterCombatEnd(CombatRoom room)
    {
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
}
