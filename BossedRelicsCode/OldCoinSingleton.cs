using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BossedRelics.BossedRelicsCode;

public class OldCoinSingleton() : CustomSingletonModel(HookType.Run)
{
    public override Decimal ModifyGoldGained(Player player, Decimal amount)
    {
        if (BossedModConfig.OldCoin && LocalContext.IsMe(player))
        {
            foreach (RelicModel r in player.Relics)
                if (r is OldCoin)
                    amount++;
        }
        return amount;
    }
}
