using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Vfx;

namespace BossedRelics.BossedRelicsCode;

public sealed class SharpenRestSiteOption(Player owner) : CustomRestSiteOption(owner)
{
    public override string OptionId => "BOSSED_SHARPEN";
    public override string? CustomIconPath => $"{MainFile.ModId}/images/option_sharpen.png";

    public override LocString Description
    {
        get
        {
            if (!IsEnabled)
                return new LocString("rest_site_ui", $"OPTION_{OptionId}.descriptionDisabled");
            LocString description = new LocString("rest_site_ui", $"OPTION_{OptionId}.description");
            return description;
        }
    }

    public override bool IsEnabled => GetSharpCards(Owner).Any();

    public override async Task<bool> OnSelect()
    {
        List<CardModel> sharpCards = GetSharpCards(Owner).ToList();
        foreach (CardModel card in sharpCards)
        {
            card.Enchantment!.Amount += 1;
            //CardCmd.Preview(card);
        }
        if (NRun.Instance != null)
            NRun.Instance.GlobalUi.CardPreviewContainer.AddChildSafely(NCardSmithVfx.Create(sharpCards));
        return true;
    }

    private static IEnumerable<CardModel> GetSharpCards(Player player)
    {
        return PileType.Deck.GetPile(player).Cards.Where(c => c.Enchantment is Sharp);
    }
}
