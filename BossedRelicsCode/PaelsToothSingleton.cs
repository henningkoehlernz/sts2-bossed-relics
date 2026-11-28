using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BossedRelics.BossedRelicsCode;

public class PaelsToothSingleton() : CustomSingletonModel(HookType.Run)
{
    private static async Task HandleDeckChange(Player player)
    {
        foreach (PaelsTooth r in Util.GetBossedRelics<PaelsTooth>(player))
        {
            r.Flash();
            await CreatureCmd.GainMaxHp(player.Creature, 1);
        }
    }

    public override async Task AfterCardChangedPiles(
        CardModel card,
        PileType oldPileType,
        AbstractModel? clonedBy)
    {
        if (card.Pile?.Type == PileType.Deck)
            await HandleDeckChange(card.Owner);
    }

    public override async Task BeforeCardRemoved(CardModel card)
    {
        await HandleDeckChange(card.Owner);
    }
}
