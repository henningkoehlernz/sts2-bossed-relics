using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes.CommonUi;

namespace BossedRelics.BossedRelicsCode;

public class NewLeafSingleton() : CustomSingletonModel(HookType.Run)
{
    // not working properly: triggers when removing cards at the merchant, but not when transforming cards
    // reason for this is unclear: card transform seems to call CardPile.CardRemoved, though hard to follow how that gets populated ...
    public override async Task BeforeCardRemoved(CardModel card)
    {
        MainFile.Logger.Info("NewLeafSingleton.BeforeCardRemoved: " + card.Id);
        if (card.Rarity != CardRarity.Basic || card.Owner != MainFile.GetPlayer())
            return;
        NewLeaf? relic = card.Owner.GetRelic<NewLeaf>();
        if (relic != null && BossedModConfig.IsBossed(relic))
        {
            relic.Status = RelicStatus.Active;
            MainFile.Logger.Info("New Leaf relic is active");
        }
    }

    public override bool TryModifyCardBeingAddedToDeck(CardModel card, out CardModel? newCard)
    {
        MainFile.Logger.Info("NewLeafSingleton.TryModifyCardBeingAddedToDeck: " + card.Id);
        if (card.Owner == MainFile.GetPlayer())
        {
            NewLeaf? relic = card.Owner.GetRelic<NewLeaf>();
            if (relic?.Status == RelicStatus.Active && BossedModConfig.IsBossed(relic))
            {
                relic.Flash();
                relic.Status = RelicStatus.Normal;
                MainFile.Logger.Info("Upgrading " + card.Id);
                if (card.IsUpgradable && card.CurrentUpgradeLevel < 1)
                {
                    newCard = relic.Owner.RunState.CloneCard(card);
                    CardCmd.Upgrade(newCard, CardPreviewStyle.None);
                    return true;
                }
            }
        }
        newCard = null;
        return false;
    }
}
