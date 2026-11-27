using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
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
        if (card.Pile?.Type != PileType.Deck)
            return;
        foreach (LostCoffer r in Util.GetBossedRelics<LostCoffer>(card.Owner))
        {
            r.Flash();
            await CreatureCmd.GainMaxHp(r.Owner.Creature, 1);
        }
    }

    public override async Task AfterPotionUsed(PotionModel potion, Creature? target)
    {
        if (!BossedModConfig.LostCoffer
            || !LocalContext.IsMe(potion.Owner))
            return;
        foreach (LostCoffer r in Util.GetBossedRelics<LostCoffer>(potion.Owner))
        {
            r.Flash();
            await CreatureCmd.Heal(potion.Owner.Creature, 1);
        }
    }
}
