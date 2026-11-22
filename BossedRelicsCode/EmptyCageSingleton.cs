using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace BossedRelics.BossedRelicsCode;

public class EmptyCageSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (!BossedModConfig.EmptyCage) return;
        foreach (RelicModel r in Util.TurnPlayer(side, participants)?.Relics ?? [])
            if (r is EmptyCage)
                r.Status = RelicStatus.Normal;
    }

    public override async Task AfterCombatEnd(CombatRoom room)
    {
        if (!BossedModConfig.EmptyCage) return;
        foreach (RelicModel r in Util.GetPlayer()?.Relics ?? [])
            if (r is EmptyCage)
                r.Status = RelicStatus.Normal;
    }

    public override async Task AfterShuffle(PlayerChoiceContext choiceContext, Player shuffler)
    {
        if (!BossedModConfig.EmptyCage) return;
        foreach (RelicModel r in Util.GetPlayer()?.Relics ?? [])
            if (r is EmptyCage && r.Status != RelicStatus.Disabled)
            {
                r.Status = RelicStatus.Disabled;
                r.Flash();
                await PlayerCmd.GainEnergy(1, r.Owner);
            }
    }
}
