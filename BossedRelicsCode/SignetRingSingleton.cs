using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.ValueProps;

namespace BossedRelics.BossedRelicsCode;

public class SignetRingSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override Decimal ModifyDamageAdditive(
        Creature? target,
        Decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        Player? player = Util.GetPlayer();
        if (!BossedModConfig.SignetRing
            || player is null
            || target != player.Creature)
            return 0;
        int total = 0;
        foreach (RelicModel r in player.Relics)
            if (r is SignetRing && player.Gold >= r.DynamicVars.Gold.BaseValue)
                total--;
        return total;
    }
}
