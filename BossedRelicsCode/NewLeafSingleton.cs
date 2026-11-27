using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BossedRelics.BossedRelicsCode;

public class NewLeafSingleton : CustomSingletonModel
{
    public NewLeafSingleton() : base(HookType.Run)
    {
        RelicCounter.Create<NewLeaf>();
    }

    public override async Task BeforeCardRemoved(CardModel card)
    {
        if (card.Rarity != CardRarity.Basic)
            return;
        foreach (NewLeaf relic in Util.GetBossedRelics<NewLeaf>(card.Owner))
            RelicCounter.Add(relic, 1);
    }

    public override bool TryModifyCardBeingAddedToDeck(CardModel card, out CardModel? newCard)
    {
        foreach (NewLeaf relic in Util.GetBossedRelics<NewLeaf>(card.Owner))
            if (RelicCounter.Get(relic) > 0
                && card.IsUpgradable
                && card.CurrentUpgradeLevel < 1)
            {
                relic.Flash();
                RelicCounter.Add(relic, -1);
                MainFile.Logger.Info("New Leaf upgraded " + card.Id);
                newCard = relic.Owner.RunState.CloneCard(card);
                CardCmd.Upgrade(newCard);
                return true;
            }
        newCard = null;
        return false;
    }
}
