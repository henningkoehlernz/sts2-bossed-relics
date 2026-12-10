using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace BossedRelics.BossedRelicsCode;

public class PaelsEyeSingleton : CustomSingletonModel
{
    const int ChargesPerCombat = 5;
    private static int Charges = ChargesPerCombat;

    public PaelsEyeSingleton() : base(HookType.Combat)
    {
        RelicCounter.CreateStateless<PaelsEye>(
            rc => CombatManager.Instance.IsInProgress,
            rc => Charges
            );
    }

    public override async Task BeforeCombatStart()
    {
        Charges = ChargesPerCombat;
        foreach (PaelsEye r in Util.GetBossedRelics<PaelsEye>())
            r.InvokeDisplayAmountChanged();
    }

    public override async Task AfterCombatEnd(CombatRoom room)
    {
        foreach (PaelsEye r in Util.GetBossedRelics<PaelsEye>())
            r.InvokeDisplayAmountChanged();
    }

    public override async Task AfterCardExhausted(
        PlayerChoiceContext choiceContext,
        CardModel card,
        bool causedByEthereal)
    {
        if (card.Type != CardType.Attack
            && card.Type != CardType.Skill
            && card.Type != CardType.Power)
            return;
        foreach (PaelsEye r in Util.GetBossedRelics<PaelsEye>(card.Owner))
            if (Charges > 0)
            {
                Charges--;
                r.InvokeDisplayAmountChanged();
                r.Flash();
                if (card.Type == CardType.Attack)
                    await PowerCmd.Apply<StrengthPower>(choiceContext, r.Owner.Creature, 1, r.Owner.Creature, null);
                else if (card.Type == CardType.Skill)
                    await PowerCmd.Apply<DexterityPower>(choiceContext, r.Owner.Creature, 1, r.Owner.Creature, null);
                else
                    await PowerCmd.Apply<FocusPower>(choiceContext, r.Owner.Creature, 1, r.Owner.Creature, null);
            }
    }
}
