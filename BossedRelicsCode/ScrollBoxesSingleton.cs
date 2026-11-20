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
        if (entry is MerchantCardEntry && LocalContext.IsMe(player))
        {
            ScrollBoxes? relic = player.GetRelic<ScrollBoxes>();
            if (relic != null && BossedModConfig.IsBossed(relic))
                return originalPrice / 2;
        }
        return originalPrice;
    }
}
