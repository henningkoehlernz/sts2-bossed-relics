using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BossedRelics.BossedRelicsCode;

public class PhialHolsterSingleton() : CustomSingletonModel(HookType.Run)
{
    public override async Task AfterPotionUsed(PotionModel potion, Creature? target)
    {
        foreach (PhialHolster r in Util.GetBossedRelics<PhialHolster>(potion.Owner))
        {
            r.Flash();
            await CreatureCmd.Heal(potion.Owner.Creature, 2);
        }
    }
}
