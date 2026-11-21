using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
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
        if (!BossedModConfig.NutritiousOyster
            || cardPlay.Card.Type != CardType.Attack
            || !LocalContext.IsMe(cardPlay.Player))
            return;
        foreach (RelicModel r in cardPlay.Player.Relics)
            if (r is NutritiousOyster)
                r.Status = RelicStatus.Disabled;
    }

    public override async Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (!BossedModConfig.NutritiousOyster) return;
        foreach (RelicModel r in Util.TurnPlayer(side, participants)?.Relics ?? [])
            if (r is NutritiousOyster)
                r.Status = RelicStatus.Active;
    }

    public override async Task AfterCombatEnd(CombatRoom room)
    {
        if (!BossedModConfig.NutritiousOyster) return;
        foreach (RelicModel r in MainFile.GetPlayer()?.Relics ?? [])
            if (r is NutritiousOyster)
                r.Status = RelicStatus.Normal;
    }

    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (!BossedModConfig.NutritiousOyster) return;
        foreach (RelicModel r in Util.TurnPlayer(side, participants)?.Relics ?? [])
            if (r is NutritiousOyster && r.Status != RelicStatus.Disabled)
            {
                r.Flash();
                await CreatureCmd.GainBlock(r.Owner.Creature, 2, ValueProp.Unpowered, null);
            }
    }
}
