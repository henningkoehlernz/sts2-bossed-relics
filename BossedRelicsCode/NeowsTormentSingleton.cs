using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BossedRelics.BossedRelicsCode;

public class NeowsTormentSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        if (!BossedModConfig.NeowsTorment
            || !card.Pool.IsColorless || card.Type != CardType.Attack
            || !LocalContext.IsMe(card.Owner))
            return;
        int cost = card.EnergyCost.Canonical;
        if (cost <= 0)
            return;
        foreach (RelicModel r in card.Owner.Relics)
            if (r is NeowsTorment)
            {
                r.Flash();
                await PowerCmd.Apply<StrengthPower>(choiceContext, r.Owner.Creature, cost, r.Owner.Creature, null);
            }
    }
}
