using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BossedRelics.BossedRelicsCode;

public class WhetstoneSingleton() : CustomSingletonModel(HookType.Run)
{
    public override async Task BeforeCardRemoved(CardModel card)
    {
        if (card.Type != CardType.Attack
            || !card.IsUpgraded)
            return;
        foreach (Whetstone r in Util.GetBossedRelics<Whetstone>(card.Owner))
            Util.UpgradeRandomCardInDeck(r, CardType.Attack);
    }
}
