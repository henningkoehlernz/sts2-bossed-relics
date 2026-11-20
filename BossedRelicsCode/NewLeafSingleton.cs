using BaseLib.Abstracts;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Random;

namespace BossedRelics.BossedRelicsCode;

/*
MegaCrit.Sts2.Core.Commands.CardPileCmd.RemoveFromDeck:
await Hook.BeforeCardRemoved(card.Owner.RunState, card);
MegaCrit.Sts2.Core.Commands.CardCmd.Transform:
cardTransformation.Original.RemoveFromCurrentPile(); <-- No Hook called
replacement = Hook.ModifyCardBeingAddedToDeck(runState, replacement, out modifyingModels);
*/

public class NewLeafSingleton() : CustomSingletonModel(HookType.Run)
{
    // needed for both card removal and transform
    private static void HandleCardRemoval(CardModel card)
    {
        if (card.Rarity != CardRarity.Basic || card.Owner != MainFile.GetPlayer())
            return;
        NewLeaf? relic = card.Owner.GetRelic<NewLeaf>();
        if (relic != null && BossedModConfig.IsBossed(relic))
            relic.Status = RelicStatus.Active;
    }

    [HarmonyPatch(typeof(CardCmd), nameof(CardCmd.Transform),
        typeof(IEnumerable<CardTransformation>), typeof(Rng), typeof(CardPreviewStyle))]
    static class CardTransformPatch
    {
        [HarmonyPrefix]
        internal static bool BeforeCardTransform(IEnumerable<CardTransformation> transformations, Rng? rng, CardPreviewStyle style)
        {
            if (!CombatManager.Instance.IsEnding)
            {
                foreach (CardTransformation cardTransformation in transformations)
                    if (cardTransformation.Original.Pile?.Type == PileType.Deck)
                        HandleCardRemoval(cardTransformation.Original);
            }
            return true;
        }
    }

    public override async Task BeforeCardRemoved(CardModel card)
    {
        HandleCardRemoval(card);
    }

    public override bool TryModifyCardBeingAddedToDeck(CardModel card, out CardModel? newCard)
    {
        MainFile.Logger.Info("NewLeafSingleton.TryModifyCardBeingAddedToDeck: " + card.Id);
        if (card.Owner == MainFile.GetPlayer())
        {
            NewLeaf? relic = card.Owner.GetRelic<NewLeaf>();
            if (relic?.Status == RelicStatus.Active && BossedModConfig.IsBossed(relic))
            {
                relic.Flash();
                relic.Status = RelicStatus.Normal;
                MainFile.Logger.Info("Upgrading " + card.Id);
                if (card.IsUpgradable && card.CurrentUpgradeLevel < 1)
                {
                    newCard = relic.Owner.RunState.CloneCard(card);
                    CardCmd.Upgrade(newCard);
                    return true;
                }
            }
        }
        newCard = null;
        return false;
    }
}
