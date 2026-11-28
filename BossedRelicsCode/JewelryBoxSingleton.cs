using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BossedRelics.BossedRelicsCode;

public class JewelryBoxSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterCardGeneratedForCombat(CardModel card, Player? creator)
    {
        if (creator == null)
            return;
        foreach (JewelryBox r in Util.GetBossedRelics<JewelryBox>(creator))
            if (card.IsUpgradable)
            {
                r.Flash();
                CardCmd.Upgrade(card);
            }
    }
}
