using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.ValueProps;

namespace BossedRelics.BossedRelicsCode;

public class LeafyPoulticeSingleton() : CustomSingletonModel(HookType.Combat)
{
    private static Decimal GetModifier(CardModel? cardSource)
    {
        if (!BossedModConfig.LeafyPoultice
            || cardSource?.Rarity == CardRarity.Basic
            || !LocalContext.IsMe(cardSource?.Owner))
            return 0;
        int total = 0;
        foreach (RelicModel r in cardSource?.Owner.Relics ?? [])
            if (r is LeafyPoultice)
                total++;
        return total;
    }

    public override Decimal ModifyDamageAdditive(
        Creature? target,
        Decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        return props.IsPoweredAttack() ? GetModifier(cardSource) : 0;
    }

    public override Decimal ModifyBlockAdditive(
        Creature target,
        Decimal block,
        ValueProp props,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        return props.IsPoweredCardOrMonsterMoveBlock() ? GetModifier(cardSource) : 0;
    }
}
