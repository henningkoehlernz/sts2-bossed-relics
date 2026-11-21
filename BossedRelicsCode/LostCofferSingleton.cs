using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BossedRelics.BossedRelicsCode;

public class LostCofferSingleton() : CustomSingletonModel(HookType.Run)
{
    public override async Task AfterCardChangedPiles(
        CardModel card,
        PileType oldPileType,
        AbstractModel? clonedBy)
    {
        if (!BossedModConfig.LostCoffer
            || card.Pile?.Type != PileType.Deck
            || card.Owner != MainFile.GetPlayer())
            return;
        foreach (RelicModel r in card.Owner.Relics)
            if (r is LostCoffer)
            {
                r.Flash();
                await CreatureCmd.GainMaxHp(r.Owner.Creature, 1);
            }
    }

    public override async Task AfterPotionUsed(PotionModel potion, Creature? target)
    {
        if (!BossedModConfig.LostCoffer
            || potion.Owner != MainFile.GetPlayer())
            return;
        foreach (RelicModel r in potion.Owner.Relics)
            if (r is LostCoffer)
            {
                r.Flash();
                await CreatureCmd.Heal(potion.Owner.Creature, 1);
            }
    }
}
