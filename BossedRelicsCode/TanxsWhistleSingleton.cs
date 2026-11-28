using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BossedRelics.BossedRelicsCode;

public class TanxsWhistleSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterShuffle(PlayerChoiceContext choiceContext, Player shuffler)
    {
        foreach (TanxsWhistle r in Util.GetBossedRelics<TanxsWhistle>(shuffler))
        {
            List<CardModel> ancientAttacks = CardPile.GetCards(shuffler, PileType.Exhaust)
                .Where(c => c is { Rarity: CardRarity.Ancient, Type: CardType.Attack }).ToList();
            if (ancientAttacks.Count > 0)
            {
                r.Flash();
                foreach (CardModel card in ancientAttacks)
                    await CardPileCmd.Add(card, PileType.Discard);
                MainFile.Logger.Info("Tank's Whistle: moved " + String.Join(", ", ancientAttacks.Select(c => c.Id)));
            }
        }
    }
}
