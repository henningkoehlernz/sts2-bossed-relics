using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BossedRelics.BossedRelicsCode;

public class PreservedFogSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        if (card.Type != CardType.Curse
            || !CombatManager.Instance.IsInProgress)
            return;
        foreach (PreservedFog r in Util.GetBossedRelics<PreservedFog>(card.Owner))
        {
            r.Flash();
            IEnumerable<Creature>? targets = r.Owner.Creature.CombatState?.HittableEnemies;
            await PowerCmd.Apply<StrengthPower>(choiceContext, targets, -1, r.Owner.Creature, card);
        }
    }
}
