using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace BossedRelics.BossedRelicsCode;

public class CauldronSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterPotionUsed(PotionModel potion, Creature? target)
    {
        foreach (Cauldron r in Util.GetBossedRelics<Cauldron>(potion.Owner))
            if (r.Status != RelicStatus.Disabled)
            {
                r.Flash();
                await PlayerCmd.GainEnergy(1, r.Owner);
                r.Status = RelicStatus.Disabled;
            }
    }

    public override async Task AfterCombatEnd(CombatRoom combatRoom)
    {
        foreach (Cauldron r in Util.GetBossedRelics<Cauldron>())
            r.Status = RelicStatus.Normal;
    }
}
