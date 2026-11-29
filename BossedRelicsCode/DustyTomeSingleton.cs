using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BossedRelics.BossedRelicsCode;

public class DustyTomeSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Rarity != CardRarity.Ancient)
            return;
        foreach (DustyTome r in Util.GetBossedRelics<DustyTome>(cardPlay.Player))
        {
            r.Flash();
            await CardPileCmd.Draw(choiceContext, 1, r.Owner);
        }
    }
}
