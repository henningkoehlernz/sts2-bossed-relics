using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.ValueProps;

namespace BossedRelics.BossedRelicsCode;

public class NeowsTalismanSingleton() : CustomSingletonModel(HookType.Combat)
{
    private static Decimal GetModifier(CardModel? cardSource)
    {
        if (cardSource?.Rarity != CardRarity.Basic
            || !cardSource.IsUpgraded)
            return 0;
        return Util.GetBossedRelics<NeowsTalisman>().Count();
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
