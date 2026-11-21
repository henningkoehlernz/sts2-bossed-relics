using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes.CommonUi;

namespace BossedRelics.BossedRelicsCode;

[HarmonyPatch(typeof(CardCmd), nameof(CardCmd.Upgrade), typeof(IEnumerable<CardModel>), typeof(CardPreviewStyle))]
public static class PaelsGrowthPatch
{
    [HarmonyPrefix]
    internal static bool BeforeUpgrade(ref IEnumerable<CardModel> cards, CardPreviewStyle style)
    {
        if (!BossedModConfig.PaelsGrowth)
            return true;
        Player? player = Util.GetPlayer();
        if (player is null)
            return true;
        PaelsGrowth? relic = player.GetRelic<PaelsGrowth>();
        if (relic is null)
            return true;
        // pick up all cards matching a card in cards (player deck only)
        List<CardModel> externalCards = new();
        List<Type> internalTypes = new();
        foreach (CardModel c in cards)
            if (c.Pile == player.Deck)
                internalTypes.Add(c.GetType());
            else
                externalCards.Add(c);
        if (internalTypes.Count > 0)
        {
            List<CardModel> internalCards = player.Deck.Cards.Where(
                c => c.IsUpgradable && internalTypes.Contains(c.GetType())).ToList();
            cards = externalCards.Concat(internalCards);
        }
        return true;
    }
}
