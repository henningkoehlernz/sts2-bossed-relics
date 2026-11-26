using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BossedRelics.BossedRelicsCode;

public class TinyMailboxSingleton() : CustomSingletonModel(HookType.Run)
{
    public override async Task AfterPotionDiscarded(PotionModel potion)
    {
        if (!BossedModConfig.TinyMailbox)
            return;
        foreach (RelicModel r in Util.GetPlayer()?.Relics ?? [])
            if (r is TinyMailbox)
            {
                r.Flash();
                await CreatureCmd.Heal(r.Owner.Creature, 5);
            }
    }
}
