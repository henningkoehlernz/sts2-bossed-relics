using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace BossedRelics.BossedRelicsCode;

public class GlitterSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        foreach (Glitter r in Util.GetBossedRelics<Glitter>(side, participants))
            r.Status = RelicStatus.Normal;
    }

    public override async Task AfterCombatEnd(CombatRoom room)
    {
        foreach (Glitter r in Util.GetBossedRelics<Glitter>())
            r.Status = RelicStatus.Normal;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Enchantment is null)
            return;
        foreach (Glitter r in Util.GetBossedRelics<Glitter>(cardPlay.Player))
        {
            if (r.Status == RelicStatus.Active)
            {
                r.Flash();
                (await PowerCmd.Apply<TheBombPower>(choiceContext, r.Owner.Creature, 2, r.Owner.Creature,
                    cardPlay.Card))?.SetDamage(3);
                r.Status = RelicStatus.Disabled;
            }
            else if (r.Status == RelicStatus.Normal)
                r.Status = RelicStatus.Active;
        }
    }
}
