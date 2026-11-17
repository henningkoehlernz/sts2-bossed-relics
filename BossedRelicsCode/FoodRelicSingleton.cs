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
        //LocString variable = new LocString("relics", this.Id.Entry + ".title");
        //StringHelper.Slugify(type.Name)
        foreach (RelicModel r in player.Relics)
            if (foodRelicTypes.Contains(r.GetType()))
            {
                r.Flash();
                await CreatureCmd.Heal(player.Creature, 1);
            }
    }
}
