using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BossedRelics.BossedRelicsCode;

public class HeftyTabletSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!BossedModConfig.HeftyTablet
            || cardPlay.Card.Rarity != CardRarity.Rare
            || !LocalContext.IsMe(cardPlay.Player))
            return;
        HeftyTablet? relic = cardPlay.Player.GetRelic<HeftyTablet>();
        if (relic != null)
        {
            bool cursesFound = false;
            // clone GetCards result to avoid modifying the list we iterate over
            foreach (CardModel card in CardPile.GetCards(relic.Owner, PileType.Hand).ToList())
                if (card.Type == CardType.Curse)
                {
                    cursesFound = true;
                    await CardCmd.Exhaust(choiceContext, card);
                }
            if (cursesFound)
                relic.Flash();
        }
    }
}
