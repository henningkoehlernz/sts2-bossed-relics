using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BossedRelics.BossedRelicsCode;

public class DriftwoodSingleton() : CustomSingletonModel(HookType.Run)
{
    public override async Task AfterCardChangedPiles(
        CardModel card,
        PileType oldPileType,
        AbstractModel? clonedBy)
    {
        if (card.Pile?.Type != PileType.Deck)
            return;
        foreach (Driftwood r in Util.GetBossedRelics<Driftwood>(card.Owner))
        {
            List<CardModel> choices = r.Owner.Deck.Cards.Where(c => c.IsUpgradable).ToList();
            CardModel? pick = r.Owner.RunState.Rng.Niche.NextItem(choices);
            if (pick is not null)
            {
                r.Flash();
                CardCmd.Upgrade(pick);
            }
        }
    }
}
