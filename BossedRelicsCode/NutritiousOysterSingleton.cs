using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;

namespace BossedRelics.BossedRelicsCode;

public class NutritiousOysterSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Type != CardType.Attack || cardPlay.Player != MainFile.GetPlayer())
            return;
        foreach (RelicModel r in cardPlay.Player.Relics)
            if (r is NutritiousOyster && BossedModConfig.IsBossed(r))
                r.Status = RelicStatus.Disabled;
    }

    // get local player if it's their turn
    private static Player? TurnPlayer(CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player)
            return null;
        Player? player = MainFile.GetPlayer();
        if (player == null || !participants.Contains(player.Creature))
            return null;
        return player;
    }

    public override async Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        foreach (RelicModel r in TurnPlayer(side, participants)?.Relics ?? [])
            if (r is NutritiousOyster && BossedModConfig.IsBossed(r))
                r.Status = RelicStatus.Active;
    }

    public override async Task AfterCombatEnd(CombatRoom room)
    {
        foreach (RelicModel r in MainFile.GetPlayer()?.Relics ?? [])
            if (r is NutritiousOyster && BossedModConfig.IsBossed(r))
                r.Status = RelicStatus.Normal;
    }

    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        foreach (RelicModel r in TurnPlayer(side, participants)?.Relics ?? [])
            if (r is NutritiousOyster && r.Status != RelicStatus.Disabled && BossedModConfig.IsBossed(r))
            {
                r.Flash();
                await CreatureCmd.GainBlock(r.Owner.Creature, 2, ValueProp.Unpowered, null);
            }
    }
}
