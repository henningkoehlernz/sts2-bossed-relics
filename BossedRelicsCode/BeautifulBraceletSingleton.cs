using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.ValueProps;

namespace BossedRelics.BossedRelicsCode;

public class BeautifulBraceletSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterCardDrawn(PlayerChoiceContext choiceContext, CardModel card, bool fromHandDraw)
    {
        ICombatState? combatState = card.Owner.Creature.CombatState;
        if (fromHandDraw || combatState?.CurrentSide != CombatSide.Player)
            return;
        foreach (BeautifulBracelet r in Util.GetBossedRelics<BeautifulBracelet>(card.Owner))
        {
            await CreatureCmd.GainBlock(r.Owner.Creature, 1, ValueProp.Unpowered, null);
            VfxCmd.PlayOnCreatureCenters(combatState.HittableEnemies, "vfx/vfx_attack_slash");
            SfxCmd.Play("slash_attack.mp3");
            await CreatureCmd.Damage(choiceContext, combatState.HittableEnemies, 1, ValueProp.Unpowered, r.Owner.Creature);
        }
    }
}
