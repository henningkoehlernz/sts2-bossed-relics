using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BossedRelics.BossedRelicsCode;

public class OldCoinSingleton() : CustomSingletonModel(HookType.Run)
{
    public override Decimal ModifyGoldGained(Player player, Decimal amount)
    {
        return amount + Util.GetBossedRelics<OldCoin>(player).Count();
    }
}
