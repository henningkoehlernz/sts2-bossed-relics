using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BossedRelics.BossedRelicsCode;

public class ChoicesParadoxSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterFlush(
        PlayerChoiceContext choiceContext,
        Player player,
        IReadOnlyCollection<CardModel> flushedCards,
        IReadOnlyCollection<CardModel> retainedCards)
    {
        foreach (ChoicesParadox r in Util.GetBossedRelics<ChoicesParadox>(player))
        {
            List<CardModel> choices = retainedCards.Where(c => c.IsUpgradable).ToList();
            if (choices.Count > 0)
            {
                r.Flash();
                CardModel card = player.RunState.Rng.CombatCardSelection.NextItem(choices)!;
                CardCmd.Upgrade(card);
            }
        }
    }
}
