using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.ValueProps;

namespace BossedRelics.BossedRelicsCode;

public class LordsParasolSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        foreach (LordsParasol r in Util.GetBossedRelics<LordsParasol>(side, participants))
        {
            int block = r.Owner.Gold / 100;
            if (block > 0)
            {
                r.Flash();
                await PlayerCmd.LoseGold(block, r.Owner);
                await CreatureCmd.GainBlock(r.Owner.Creature, block, ValueProp.Unpowered, null);
            }
        }
    }
}
