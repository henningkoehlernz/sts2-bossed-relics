using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace BossedRelics.BossedRelicsCode;

public class ClawsSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card is not Maul)
            return;
        foreach (Claws r in Util.GetBossedRelics<Claws>(cardPlay.Player))
            r.Status = RelicStatus.Disabled;
    }

    public override async Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        foreach (Claws r in Util.GetBossedRelics<Claws>(side, participants))
            r.Status = RelicStatus.Active;
    }

    public override async Task AfterCombatEnd(CombatRoom room)
    {
        foreach (Claws r in Util.GetBossedRelics<Claws>())
            r.Status = RelicStatus.Normal;
    }

    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        foreach (Claws r in Util.GetBossedRelics<Claws>(side, participants))
            if (r.Status != RelicStatus.Disabled)
            {
                r.Flash();
                await PowerCmd.Apply<StrengthPower>(choiceContext, r.Owner.Creature, 1, r.Owner.Creature, null);
            }
    }
}
