using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace BossedRelics.BossedRelicsCode;

public class KaleidoscopeSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Pool == cardPlay.Player.Character.CardPool)
            return;
        foreach (Kaleidoscope r in Util.GetBossedRelics<Kaleidoscope>(cardPlay.Player))
            if (r.Status != RelicStatus.Disabled)
            {
                if (r.Status == RelicStatus.Active)
                {
                    r.Flash();
                    await PlayerCmd.GainEnergy(1, r.Owner);
                    r.Status = RelicStatus.Disabled;
                }
                else
                    r.Status = RelicStatus.Active;
            }
    }

    public override async Task AfterCombatEnd(CombatRoom combatRoom)
    {
        foreach (Kaleidoscope r in Util.GetBossedRelics<Kaleidoscope>())
            r.Status = RelicStatus.Normal;
    }
}
