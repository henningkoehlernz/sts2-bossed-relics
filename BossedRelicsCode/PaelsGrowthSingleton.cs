using BaseLib.Abstracts;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes.CommonUi;

namespace BossedRelics.BossedRelicsCode;

public class PaelsGrowthSingleton() : CustomSingletonModel(HookType.Combat)
{
    private static readonly List<CardModel> CostReductions = [];

    [HarmonyPatch(typeof(CardCmd), nameof(CardCmd.Upgrade), typeof(IEnumerable<CardModel>), typeof(CardPreviewStyle))]
    internal static class UpgradePatch
    {
        [HarmonyPrefix]
        internal static bool BeforeUpgrade(ref IEnumerable<CardModel> cards)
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
                List<CardModel> internalCards = player.Deck.Cards
                    .Where(c => c.IsUpgradable && internalTypes.Contains(c.GetType())).ToList();
                cards = externalCards.Concat(internalCards);
            }

            return true;
        }
    }

    public override async Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        CostReductions.Clear();
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        foreach (PaelsGrowth r in Util.GetBossedRelics<PaelsGrowth>(cardPlay.Player))
            CostReductions.Add(cardPlay.Card);
    }

    public override bool TryModifyEnergyCostInCombat(
        CardModel card,
        Decimal originalCost,
        out Decimal modifiedCost)
    {
        modifiedCost = originalCost;
        if (originalCost == 0 || !LocalContext.IsMe(card.Owner))
            return false;
        foreach (CardModel c in CostReductions)
            if (card.Id == c.Id && --modifiedCost == 0)
                return true;
        return modifiedCost != originalCost;
    }
}
