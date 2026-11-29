using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace BossedRelics.BossedRelicsCode;

public class AstrolabeSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        foreach (Astrolabe r in Util.GetBossedRelics<Astrolabe>(side, participants))
            r.Status = RelicStatus.Active;
    }

    public override async Task AfterCombatEnd(CombatRoom room)
    {
        foreach (Astrolabe r in Util.GetBossedRelics<Astrolabe>())
            r.Status = RelicStatus.Normal;
    }

    public override async Task AfterCardDrawn(
        PlayerChoiceContext choiceContext,
        CardModel card,
        bool fromHandDraw)
    {
        if (card.IsUpgraded)
            return;
        foreach (Astrolabe r in Util.GetBossedRelics<Astrolabe>(card.Owner))
        {
            if (r.Status == RelicStatus.Disabled)
                continue;
            r.Flash();
            if (card.IsUpgradable)
                CardCmd.Upgrade(card);
            else
                await CardCmd.Exhaust(choiceContext, card);
            r.Status = RelicStatus.Disabled;
            return;
        }
    }
}
