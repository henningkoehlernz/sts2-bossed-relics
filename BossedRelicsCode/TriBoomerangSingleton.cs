using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BossedRelics.BossedRelicsCode;

public class TriBoomerangSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        foreach (TriBoomerang r in Util.GetBossedRelics<TriBoomerang>(side, participants))
        {
            List<CardModel> hand = CardPile.GetCards(r.Owner, PileType.Hand).ToList();
            if (hand.All(c => c.Type != CardType.Attack))
            {
                r.Flash();
                PlayerChoiceContext choiceContext = new ThrowingPlayerChoiceContext();
                foreach (CardModel card in hand)
                    await CardCmd.Exhaust(choiceContext, card);
                await CardPileCmd.Draw(choiceContext, 3, r.Owner);
            }
        }
    }
}
