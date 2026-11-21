using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.ValueProps;

namespace BossedRelics.BossedRelicsCode;

public class NeowsTalismanSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override Decimal ModifyDamageAdditive(
        Creature? target,
        Decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (!BossedModConfig.NeowsTalisman
            || !props.IsPoweredAttack()
            || cardSource == null
            || !cardSource.IsBasicStrikeOrDefend
            || !cardSource.IsUpgraded
            || dealer?.Player is null
            || dealer != MainFile.GetPlayer()?.Creature)
            return 0;
        int total = 0;
        foreach (RelicModel r in dealer.Player.Relics)
            if (r is NeowsTalisman)
                total++;
        return total;
    }

    public override Decimal ModifyBlockAdditive(
        Creature target,
        Decimal block,
        ValueProp props,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (!BossedModConfig.NeowsTalisman
            || !props.IsPoweredCardOrMonsterMoveBlock()
            || cardSource == null
            || !cardSource.IsBasicStrikeOrDefend
            || !cardSource.IsUpgraded
            || target != MainFile.GetPlayer()?.Creature)
            return 0;
        int total = 0;
        foreach (RelicModel r in target.Player?.Relics ?? [])
            if (r is NeowsTalisman)
                total++;
        return total;
    }
}
