using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BossedRelics.BossedRelicsCode;

public class WhetstoneSingleton() : CustomSingletonModel(HookType.Run)
{
    public override async Task BeforeCardRemoved(CardModel card)
    {
        if (!BossedModConfig.Whetstone
            || card.Type != CardType.Attack
            || !card.IsUpgraded
            || !LocalContext.IsMe(card.Owner))
            return;
        foreach (RelicModel r in card.Owner.Relics)
            if (r is Whetstone)
                Util.UpgradeRandomCardInDeck(r, CardType.Attack);
    }
}
