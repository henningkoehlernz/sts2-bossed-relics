using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.ValueProps;

namespace BossedRelics.BossedRelicsCode;

public class FurCoatSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override Decimal ModifyDamageCap(
        Creature? target,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (!BossedModConfig.FurCoat
            || dealer is null
            || target is null
            || !LocalContext.IsMe(target.Player))
            return Decimal.MaxValue;
        if (target.Player?.GetRelic<FurCoat>() != null)
            return dealer.CurrentHp;
        return Decimal.MaxValue;
    }
}
