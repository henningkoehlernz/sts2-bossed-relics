using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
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
        if (!card.Keywords.Contains(CardKeyword.Unplayable))
            return;
        foreach (DowsingRod r in Util.GetBossedRelics<DowsingRod>(card.Owner))
            if (r.Status != RelicStatus.Disabled)
            {
                r.Flash();
                r.Status = RelicStatus.Disabled;
                await CardCmd.Exhaust(choiceContext, card);
                await CardPileCmd.Draw(choiceContext, r.Owner);
            }
    }

    public override async Task AfterCombatEnd(CombatRoom room)
    {
        foreach (DowsingRod r in Util.GetBossedRelics<DowsingRod>())
            r.Status = RelicStatus.Normal;
    }
}
