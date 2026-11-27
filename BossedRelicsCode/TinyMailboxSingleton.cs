using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BossedRelics.BossedRelicsCode;

public class TinyMailboxSingleton() : CustomSingletonModel(HookType.Run)
{
    public override async Task AfterPotionDiscarded(PotionModel potion)
    {
        foreach (TinyMailbox r in Util.GetBossedRelics<TinyMailbox>())
        {
            r.Flash();
            await CreatureCmd.Heal(r.Owner.Creature, 5);
        }
    }
}
