using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.ValueProps;

namespace BossedRelics.BossedRelicsCode;

public class PaelsLegionSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature target,
        DamageResult result,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        int reflected = result.BlockedDamage / 2;
        if (reflected <= 0
            || !props.IsPoweredAttack()
            || dealer is null
            || target.Player is null)
            return;
        foreach (PaelsLegion r in Util.GetBossedRelics<PaelsLegion>(target.Player))
            if (r.TriggeredBlockLastTurn)
            {
                r.Flash();
                await CreatureCmd.Damage(choiceContext, dealer, reflected, ValueProp.Unpowered, target);
            }
    }
}
