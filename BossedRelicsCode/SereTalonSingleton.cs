using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace BossedRelics.BossedRelicsCode;

public class SereTalonSingleton() : CustomSingletonModel(HookType.Combat)
{
    // When AfterCombatVictory triggers, combat card piles are no longer available, so need to track unused wishes the hard way
    private static int _unusedWishes = 0;

    private static void UpdateUnusedWishes(Player? player = null)
    {
        if (player is null)
        {
            player = Util.GetPlayer();
            if (player is null)
                return;
        }
        else if (!LocalContext.IsMe(player))
            return;
        _unusedWishes = Util.CombatPile(player).Count(c => c is Wish);
        MainFile.Logger.Info($"Sere Talon: {_unusedWishes} unused wishes");
    }

    public override async Task BeforeCombatStart()
    {
        UpdateUnusedWishes();
    }

    public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        if (card is Wish)
            UpdateUnusedWishes(card.Owner);
    }

    public override async Task AfterCardGeneratedForCombat(CardModel card, Player? creator)
    {
        if (card is Wish)
            UpdateUnusedWishes(card.Owner);
    }

    public override async Task AfterCardEnteredCombat(CardModel card)
    {
        if (card is Wish)
            UpdateUnusedWishes(card.Owner);
    }

    public override async Task AfterCombatVictory(CombatRoom room)
    {
        Player? player = Util.GetPlayer();
        if (player == null
            || player.Creature.IsDead
            || !BossedModConfig.SereTalon)
            return;
        foreach (SereTalon r in player.Relics.OfType<SereTalon>())
            if (_unusedWishes > 0)
            {
                r.Flash();
                await CreatureCmd.Heal(player.Creature, 3 * _unusedWishes);
            }
    }
}
