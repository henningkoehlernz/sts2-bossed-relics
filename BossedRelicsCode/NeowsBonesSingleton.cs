using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;

namespace BossedRelics.BossedRelicsCode;

public class NeowsBonesSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        if (!BossedModConfig.NeowsBones
            || card.Type != CardType.Curse
            || !CombatManager.Instance.IsInProgress
            || !LocalContext.IsMe(card.Owner))
            return;
        foreach (RelicModel r in card.Owner.Relics)
            if (r is NeowsBones)
            {
                r.Flash();
                RunRngSet rng = r.Owner.RunState.Rng;
                int damage = 2 + rng.Niche.NextInt(6) + rng.Niche.NextInt(6);
                DamageVar damageVar = new DamageVar(damage, ValueProp.Unpowered);
                IEnumerable<Creature> targets = r.Owner.Creature.CombatState!.Creatures.Where(c => c.IsHittable);
                await CreatureCmd.Damage(choiceContext, targets, damageVar, r.Owner.Creature);
            }
    }
}
