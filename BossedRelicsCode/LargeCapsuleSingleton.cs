using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.ValueProps;

namespace BossedRelics.BossedRelicsCode;

public class LargeCapsuleSingleton() : CustomSingletonModel(HookType.Combat)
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
        if (!BossedModConfig.LargeCapsule
            || player is null
            || target != player.Creature
            || player.Creature.CurrentHp >= player.Deck.Cards.Count(c => c.Rarity == CardRarity.Basic))
            return 0;
        return -player.Relics.Count(r => r is LargeCapsule);
    }
}
