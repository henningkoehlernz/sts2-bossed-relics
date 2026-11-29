using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace BossedRelics.BossedRelicsCode;

public class PunchDaggerSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Type != CardType.Attack
            || cardPlay.Card.Enchantment is null)
            return;
        foreach (PunchDagger r in Util.GetBossedRelics<PunchDagger>(cardPlay.Player))
            if (r.Status != RelicStatus.Disabled)
            {
                r.Status = RelicStatus.Disabled;
                r.Flash();
                await CardPileCmd.Add(cardPlay.Card, PileType.Draw, CardPilePosition.Top);
                break;
            }
    }

    public override async Task AfterCombatEnd(CombatRoom combatRoom)
    {
        foreach (PunchDagger r in Util.GetBossedRelics<PunchDagger>())
            r.Status = RelicStatus.Normal;
    }
}
