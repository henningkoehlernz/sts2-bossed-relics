using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Runs;

namespace BossedRelics.BossedRelicsCode;

public class PomanderSingleton() : CustomSingletonModel(HookType.Run)
{
    // copied from EggRelicHelper
    private static void UpgradeCommonCards(List<CardCreationResult> cards, RelicModel relic)
    {
        foreach (CardCreationResult cardResult in cards)
        {
            CardModel card = cardResult.Card;
            if (card.Rarity == CardRarity.Common && card.IsUpgradable)
            {
                CardModel newCard = relic.Owner.RunState.CloneCard(card);
                CardCmd.Upgrade(newCard);
                cardResult.ModifyCard(newCard, relic);
            }
        }
    }

    public override bool TryModifyCardRewardOptionsLate(Player player, List<CardCreationResult> cardRewards, CardCreationOptions options)
    {
        if (!BossedModConfig.Pomander
            || options.Flags.HasFlag(CardCreationFlags.NoHookUpgrades)
            || !LocalContext.IsMe(player))
            return false;
        Pomander? relic = player.GetRelic<Pomander>();
        if (relic != null)
        {
            UpgradeCommonCards(cardRewards, relic);
            return true;
        }
        return false;
    }

    public override void ModifyMerchantCardCreationResults(Player player, List<CardCreationResult> cards)
    {
        if (!BossedModConfig.Pomander
            || !LocalContext.IsMe(player))
            return;
        Pomander? relic = player.GetRelic<Pomander>();
        if (relic != null)
            UpgradeCommonCards(cards, relic);
    }

    public override bool TryModifyCardBeingAddedToDeck(CardModel card, out CardModel? newCard)
    {
        if (BossedModConfig.Pomander
            && card.Rarity == CardRarity.Common
            && !LocalContext.IsMe(card.Owner))
        {
            Pomander? relic = card.Owner.GetRelic<Pomander>();
            if (relic != null && card.IsUpgradable && card.CurrentUpgradeLevel < 1)
            {
                relic.Flash();
                newCard = relic.Owner.RunState.CloneCard(card);
                CardCmd.Upgrade(newCard);
                return true;
            }
        }
        newCard = null;
        return false;
    }
}
