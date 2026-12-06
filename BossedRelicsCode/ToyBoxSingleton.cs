using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.ValueProps;

namespace BossedRelics.BossedRelicsCode;

public class ToyBoxSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override Decimal ModifyDamageAdditive(
        Creature? target,
        Decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (cardSource is null
            || cardSource.Type != CardType.Status
            || target is null
            || target.Player is null)
            return 0;
        int total = 0;
        foreach (ToyBox r in Util.GetBossedRelics<ToyBox>(target.Player))
            total += r.Owner.Relics.Count(r => r.IsMelted);
        return -total;
    }
}
