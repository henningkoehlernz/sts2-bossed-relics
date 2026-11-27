using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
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
        int cost = card.EnergyCost.Canonical;
        if (!card.Pool.IsColorless
            || card.Type != CardType.Attack
            || cost <= 0)
            return;
        foreach (NeowsTorment r in Util.GetBossedRelics<NeowsTorment>(card.Owner))
        {
            r.Flash();
            await PowerCmd.Apply<StrengthPower>(choiceContext, r.Owner.Creature, cost, r.Owner.Creature, null);
        }
    }
}
