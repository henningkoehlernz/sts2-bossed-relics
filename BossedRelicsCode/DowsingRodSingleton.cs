using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace BossedRelics.BossedRelicsCode;

public class DowsingRodSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterCardDrawn(PlayerChoiceContext choiceContext, CardModel card, bool fromHandDraw)
    {
        if (!BossedModConfig.DowsingRod
            || !card.Keywords.Contains(CardKeyword.Unplayable)
            || !LocalContext.IsMe(card.Owner))
            return;
        foreach (RelicModel r in card.Owner.Relics)
            if (r is DowsingRod && r.Status != RelicStatus.Disabled)
            {
                r.Flash();
                r.Status = RelicStatus.Disabled;
                await CardCmd.Exhaust(choiceContext, card);
                await CardPileCmd.Draw(choiceContext, r.Owner);
            }
    }

    public override async Task AfterCombatEnd(CombatRoom room)
    {
        if (!BossedModConfig.DowsingRod) return;
        foreach (RelicModel r in Util.GetPlayer()?.Relics ?? [])
            if (r is DowsingRod)
                r.Status = RelicStatus.Normal;
    }
}
