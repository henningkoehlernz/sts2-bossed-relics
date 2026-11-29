using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BossedRelics.BossedRelicsCode;

public class SilkenTressSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        foreach (SilkenTress r in Util.GetBossedRelics<SilkenTress>(side, participants))
        {
            int turnNumber = r.Owner.PlayerCombatState?.TurnNumber ?? 1;
            if (turnNumber > 2)
                return;
            Glam glam = ModelDb.Enchantment<Glam>();
            List<CardModel> choices = Util.CombatPile(r.Owner).Where(glam.CanEnchant).ToList();
            if (choices.Count > 0)
            {
                r.Flash();
                CardModel pick = choices[r.Owner.RunState.Rng.CombatCardSelection.NextInt(choices.Count)];
                CardCmd.Enchant<Glam>(pick, 1);
            }
        }
    }
}
