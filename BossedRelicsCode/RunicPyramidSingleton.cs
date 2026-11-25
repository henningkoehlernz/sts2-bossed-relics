using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BossedRelics.BossedRelicsCode;

public class RunicPyramidSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (!BossedModConfig.RunicPyramid) return;
        foreach (RelicModel r in Util.TurnPlayer(side, participants)?.Relics ?? [])
            if (r is RunicPyramid)
            {
                CardModel? leftmostStatus = PileType.Hand.GetPile(r.Owner).Cards.FirstOrDefault(c => c.Type == CardType.Status);
                if (leftmostStatus != null)
                {
                    r.Flash();
                    await CardCmd.Exhaust(choiceContext, leftmostStatus);
                }
            }
    }
}
