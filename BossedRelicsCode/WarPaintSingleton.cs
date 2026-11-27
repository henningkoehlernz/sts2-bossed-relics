using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BossedRelics.BossedRelicsCode;

public class WarPaintSingleton() : CustomSingletonModel(HookType.Run)
{
    public override async Task BeforeCardRemoved(CardModel card)
    {
        if (card.Type != CardType.Skill
            || !card.IsUpgraded)
            return;
        foreach (RelicModel r in Util.GetBossedRelics<WarPaint>(card.Owner))
            Util.UpgradeRandomCardInDeck(r, CardType.Skill);
    }
}
