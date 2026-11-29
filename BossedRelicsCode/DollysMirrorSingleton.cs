using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace BossedRelics.BossedRelicsCode;

public class DollysMirrorSingleton() : CustomSingletonModel(HookType.Combat)
{
    private static CardModel? _lastCardPlayed = null;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!LocalContext.IsMe(cardPlay.Player))
            return;
        bool identical = cardPlay.Card.GetType() == _lastCardPlayed?.GetType()
                         && cardPlay.Card.IsUpgraded == _lastCardPlayed.IsUpgraded
                         && cardPlay.Card.Enchantment?.GetType() == _lastCardPlayed.Enchantment?.GetType();
        _lastCardPlayed = cardPlay.Card;
        if (!identical)
            return;
        foreach (DollysMirror r in Util.GetBossedRelics<DollysMirror>(cardPlay.Player))
            if (r.Status != RelicStatus.Disabled)
            {
                r.Status = RelicStatus.Disabled;
                r.Flash();
                CardModel clone = cardPlay.Card.CreateClone();
                CardCmd.ApplyKeyword(clone, CardKeyword.Ethereal);
                await CardPileCmd.AddGeneratedCardToCombat(clone, PileType.Hand, r.Owner);
            }
    }

    public override async Task AfterCombatEnd(CombatRoom combatRoom)
    {
        _lastCardPlayed = null;
        foreach (DollysMirror r in Util.GetBossedRelics<DollysMirror>())
            r.Status = RelicStatus.Normal;
    }
}
