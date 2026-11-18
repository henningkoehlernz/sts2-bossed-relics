using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace BossedRelics.BossedRelicsCode;

public class ArcaneScrollSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Rarity != CardRarity.Rare || cardPlay.Player != MainFile.GetPlayer())
            return;
        foreach (RelicModel r in cardPlay.Player.Relics)
            if (r is ArcaneScroll && BossedModConfig.IsBossed(r) && r.Status != RelicStatus.Disabled)
            {
                r.Flash();
                await PlayerCmd.GainEnergy(1, r.Owner);
                r.Status = RelicStatus.Disabled;
            }
    }

    public override async Task AfterCombatEnd(CombatRoom combatRoom)
    {
        Player? player = MainFile.GetPlayer();
        foreach (RelicModel r in player.Relics)
            if (r is ArcaneScroll)
                r.Status = RelicStatus.Normal;
    }
}
