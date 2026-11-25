using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace BossedRelics.BossedRelicsCode;

public class LeadPaperweightSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!BossedModConfig.LeadPaperweight
            || !cardPlay.Card.Pool.IsColorless
            || !LocalContext.IsMe(cardPlay.Player))
            return;
        foreach (RelicModel r in cardPlay.Player.Relics)
            if (r is LeadPaperweight && r.Status != RelicStatus.Disabled)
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
        if (!BossedModConfig.LeadPaperweight) return;
        foreach (RelicModel r in Util.GetPlayer()?.Relics ?? [])
            if (r is LeadPaperweight)
                r.Status = RelicStatus.Normal;
    }
}
