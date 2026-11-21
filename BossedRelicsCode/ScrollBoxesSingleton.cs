using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BossedRelics.BossedRelicsCode;

public class ScrollBoxesSingleton() : CustomSingletonModel(HookType.Run)
{
    public override Decimal ModifyMerchantPrice(
        Player player,
        MerchantEntry entry,
        Decimal originalPrice)
    {
        if (BossedModConfig.ScrollBoxes
            && entry is MerchantCardEntry
            && LocalContext.IsMe(player))
        {
            ScrollBoxes? relic = player.GetRelic<ScrollBoxes>();
            if (relic != null)
                return originalPrice / 2;
        }
        return originalPrice;
    }
}
