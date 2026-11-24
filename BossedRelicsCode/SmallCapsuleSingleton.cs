using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace BossedRelics.BossedRelicsCode;

public class SmallCapsuleSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterCombatVictory(CombatRoom room)
    {
        if (!BossedModConfig.SmallCapsule)
            return;
        Player? player = Util.GetPlayer();
        if (player == null || player.Creature.IsDead)
            return;
        foreach (RelicModel r in player.Relics)
            if (r is SmallCapsule && player.Creature.CurrentHp < player.Relics.Count)
            {
                r.Flash();
                await CreatureCmd.Heal(player.Creature, 1);
            }
    }
}
