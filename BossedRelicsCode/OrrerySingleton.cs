using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BossedRelics.BossedRelicsCode;

public class OrrerySingleton : CustomSingletonModel
{
    public OrrerySingleton() : base(HookType.Run)
    {
        RelicCounter.Create<Orrery>();
    }

    public override async Task AfterCardChangedPiles(
        CardModel card,
        PileType oldPileType,
        AbstractModel? clonedBy)
    {
        if (card.Pile?.Type != PileType.Deck)
            return;
        foreach (Orrery r in Util.GetBossedRelics<Orrery>(card.Owner))
        {
            RelicCounter.Add(r, 1);
            if (RelicCounter.Get(r) >= r.DynamicVars.Cards.IntValue)
            {
                List<CardModel> choices = r.Owner.Deck.Cards.Where(c => c.IsUpgradable).ToList();
                CardModel? pick = r.Owner.RunState.Rng.Niche.NextItem(choices);
                if (pick is not null)
                {
                    RelicCounter.Add(r, -r.DynamicVars.Cards.IntValue);
                    r.Flash();
                    CardCmd.Upgrade(pick);
                }
            }
        }
    }
}
