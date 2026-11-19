using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace BossedRelics.BossedRelicsCode;

public class FoodRelicSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterCombatVictory(CombatRoom room)
    {
        Player? player = MainFile.GetPlayer();
        if (player == null || player.Creature.IsDead)
            return;
        Type[] foodRelicTypes = { typeof(Strawberry), typeof(Pear), typeof(Mango) };
        foreach (RelicModel r in player.Relics)
            if (foodRelicTypes.Contains(r.GetType()) && BossedModConfig.IsBossed(r))
            {
                r.Flash();
                await CreatureCmd.Heal(player.Creature, 1);
            }
    }
}
