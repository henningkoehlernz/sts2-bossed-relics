using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Random;

namespace BossedRelics.BossedRelicsCode;

/*
MegaCrit.Sts2.Core.Commands.CardPileCmd.RemoveFromDeck:
await Hook.BeforeCardRemoved(card.Owner.RunState, card);
MegaCrit.Sts2.Core.Commands.CardCmd.Transform:
cardTransformation.Original.RemoveFromCurrentPile(); <-- No Hook called
*/

[HarmonyPatch(typeof(CardCmd), nameof(CardCmd.Transform), typeof(IEnumerable<CardTransformation>), typeof(Rng), typeof(CardPreviewStyle))]
public static class CardTransformPatch
{
    private static async Task HandleCardTransforms(IEnumerable<CardTransformation> transformations)
    {
        if (CombatManager.Instance.IsEnding)
            return;
        foreach (CardTransformation cardTransformation in transformations)
        {
            CardModel card = cardTransformation.Original;
            if (card.Pile?.Type == PileType.Deck)
                await Hook.BeforeCardRemoved(card.Owner.RunState, card);
        }
    }

    [HarmonyPrefix]
    internal static bool BeforeCardTransform(IEnumerable<CardTransformation> transformations, Rng? rng, CardPreviewStyle style, ref Task __result)
    {
        __result = HandleCardTransforms(transformations);
        return true;
    }
}
