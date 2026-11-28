using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace BossedRelics.BossedRelicsCode;

public class NutritiousSoupSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterCombatVictory(CombatRoom room)
    {
        Player? player = Util.GetPlayer();
        if (player == null
            || player.Creature.IsDead
            || !BossedModConfig.NutritiousSoup)
            return;
        foreach (NutritiousSoup r in player.Relics.OfType<NutritiousSoup>())
        {
            int x = player.Deck.Cards.Count(c => c.Enchantment is TezcatarasEmber);
            int healing = 7 - x;
            if (healing > 0)
            {
                r.Flash();
                await CreatureCmd.Heal(player.Creature, healing);
            }
        }
    }
}
