using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BossedRelics.BossedRelicsCode;

public class PaelsHornSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        if (!BossedModConfig.PaelsHorn
            || card.Rarity != CardRarity.Ancient
            || !LocalContext.IsMe(card.Owner))
            return;
        foreach (RelicModel r in card.Owner.Relics)
            if (r is PaelsHorn)
            {
                r.Flash();
                await CardPileCmd.Draw(choiceContext, r.Owner);
                await PlayerCmd.GainEnergy(1, r.Owner);
            }
    }
}
