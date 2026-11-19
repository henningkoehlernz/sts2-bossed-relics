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
        foreach (RelicModel r in card.Owner.Relics)
            if (r is DowsingRod && r.Status != RelicStatus.Disabled && BossedModConfig.IsBossed(r))
            {
                r.Flash();
                r.Status = RelicStatus.Disabled;
                await CardPileCmd.Draw(choiceContext, r.Owner);
            }
    }

    public override async Task AfterCombatEnd(CombatRoom room)
    {
        foreach (RelicModel r in MainFile.GetPlayer()?.Relics ?? [])
            if (r is DowsingRod && BossedModConfig.IsBossed(r))
                r.Status = RelicStatus.Normal;
    }
}
