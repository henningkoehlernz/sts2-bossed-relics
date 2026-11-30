using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BossedRelics.BossedRelicsCode;

public class AlchemicalCofferSingleton() : CustomSingletonModel(HookType.Run)
{
    public override async Task AfterPotionUsed(PotionModel potion, Creature? target)
    {
        foreach (AlchemicalCoffer r in Util.GetBossedRelics<AlchemicalCoffer>(potion.Owner))
        {
            r.Flash();
            await CreatureCmd.Heal(potion.Owner.Creature, 5);
        }
    }

    public override Decimal ModifyMerchantPrice(
        Player player,
        MerchantEntry entry,
        Decimal originalPrice)
    {
        if (entry is MerchantPotionEntry)
        {
            foreach (AlchemicalCoffer r in Util.GetBossedRelics<AlchemicalCoffer>(player))
                originalPrice /= 2;
        }
        return originalPrice;
    }
}
