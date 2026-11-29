using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BossedRelics.BossedRelicsCode;

public class GnarledHammerSingleton() : CustomSingletonModel(HookType.Run)
{
    public override async Task AfterRestSiteSmith(Player player)
    {
        foreach (GnarledHammer r in Util.GetBossedRelics<GnarledHammer>(player))
        {
            List<CardModel> sharpCards = player.Deck.Cards.Where(c => c.Enchantment is Sharp).ToList();
            if (sharpCards.Count > 0)
                r.Flash();
            foreach (CardModel card in sharpCards)
            {
                card.Enchantment!.Amount += 1;
                CardCmd.Preview(card);
            }
        }
    }
}
