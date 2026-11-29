using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.ValueProps;

namespace BossedRelics.BossedRelicsCode;

public class CallingBellSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterCardDrawn(
        PlayerChoiceContext choiceContext,
        CardModel card,
        bool fromHandDraw)
    {
        if (card.Type != CardType.Curse)
            return;
        foreach (CallingBell r in Util.GetBossedRelics<CallingBell>(card.Owner))
        {
            r.Flash();
            IReadOnlyList<Creature>? enemies = r.Owner.Creature.CombatState?.HittableEnemies;
            if (enemies != null)
                await CreatureCmd.Damage(choiceContext, enemies, 3, ValueProp.Unpowered, r.Owner.Creature);
        }
    }
}
