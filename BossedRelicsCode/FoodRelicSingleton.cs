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
        Player? player = Util.GetPlayer();
        if (player == null || player.Creature.IsDead)
            return;
        Dictionary<Type, int> foodRelicTypes = new Dictionary<Type, int>
        {
            [typeof(Strawberry)] = 1,
            [typeof(Mango)] = 1,
            [typeof(Pear)] = 1,
            [typeof(LoomingFruit)] = 3,
        };
        foreach (RelicModel r in player.Relics)
            if (foodRelicTypes.ContainsKey(r.GetType()) && BossedModConfig.IsBossed(r))
            {
                r.Flash();
                await CreatureCmd.Heal(player.Creature, foodRelicTypes[r.GetType()]);
            }
    }
}
