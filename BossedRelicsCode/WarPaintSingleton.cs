using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BossedRelics.BossedRelicsCode;

public class WarPaintSingleton() : CustomSingletonModel(HookType.Run)
{
    public override async Task BeforeCardRemoved(CardModel card)
    {
        if (!BossedModConfig.WarPaint
            || card.Type != CardType.Skill
            || !card.IsUpgraded
            || !LocalContext.IsMe(card.Owner))
            return;
        foreach (RelicModel r in card.Owner.Relics)
            if (r is WarPaint)
                Util.UpgradeRandomCardInDeck(r, CardType.Skill);
    }
}
