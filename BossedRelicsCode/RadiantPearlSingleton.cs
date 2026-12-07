using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace BossedRelics.BossedRelicsCode;

public class RadiantPearlSingleton : CustomSingletonModel
{
    private const int Delay = 3;

    public RadiantPearlSingleton() : base(HookType.Combat)
    {
        RelicCounter.CreateStateless<RadiantPearl>(
            rc => CombatManager.Instance.IsInProgress,
            rc => DisplayAmount(rc.Relic));
    }

    private static int DisplayAmount(RelicModel relic)
    {
        int turnNumber = relic.Owner.PlayerCombatState?.TurnNumber ?? 1;
        return (turnNumber - 1) % Delay;
    }

    public override async Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        foreach (RadiantPearl r in Util.GetBossedRelics<RadiantPearl>(side, participants))
            r.InvokeDisplayAmountChanged();
    }

    public override async Task AfterCombatEnd(CombatRoom room)
    {
        foreach (RadiantPearl r in Util.GetBossedRelics<RadiantPearl>())
            r.InvokeDisplayAmountChanged();
    }

    public override async Task BeforeHandDraw(
        Player player,
        PlayerChoiceContext choiceContext,
        ICombatState combatState)
    {
        int turnNumber = player.PlayerCombatState!.TurnNumber;
        if (turnNumber == 1 || turnNumber % Delay != 1)
            return;
        foreach (RadiantPearl r in Util.GetBossedRelics<RadiantPearl>(player))
            await CardPileCmd.AddGeneratedCardToCombat(player.Creature.CombatState!.CreateCard<Luminesce>(player), PileType.Hand, player);
    }
}
