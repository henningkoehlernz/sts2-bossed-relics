using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BossedRelics.BossedRelicsCode;

public class GlitterSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Enchantment is null)
            return;
        foreach (Glitter r in Util.GetBossedRelics<Glitter>(cardPlay.Player))
        {
            r.Flash();
            (await PowerCmd.Apply<TheBombPower>(choiceContext,r.Owner.Creature, 2, r.Owner.Creature, cardPlay.Card))?.SetDamage(3);
        }
    }
}
