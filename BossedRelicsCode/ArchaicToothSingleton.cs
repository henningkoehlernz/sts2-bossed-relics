using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BossedRelics.BossedRelicsCode;

public class ArchaicToothSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Rarity != CardRarity.Ancient)
            return;
        foreach (ArchaicTooth r in Util.GetBossedRelics<ArchaicTooth>(cardPlay.Player))
        {
            r.Flash();
            await PlayerCmd.GainEnergy(1, cardPlay.Player);
        }
    }
}
