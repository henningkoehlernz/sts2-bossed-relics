using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace BossedRelics.BossedRelicsCode;

public class ArchaicToothSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        foreach (ArchaicTooth r in Util.GetBossedRelics<ArchaicTooth>(side, participants))
            r.Status = RelicStatus.Normal;
    }

    public override async Task AfterCombatEnd(CombatRoom room)
    {
        foreach (ArchaicTooth r in Util.GetBossedRelics<ArchaicTooth>())
            r.Status = RelicStatus.Normal;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Rarity != CardRarity.Ancient)
            return;
        foreach (ArchaicTooth r in Util.GetBossedRelics<ArchaicTooth>(cardPlay.Player))
            if (r.Status != RelicStatus.Disabled)
            {
                r.Flash();
                r.Status = RelicStatus.Disabled;
                await PlayerCmd.GainEnergy(1, cardPlay.Player);
            }
    }
}
