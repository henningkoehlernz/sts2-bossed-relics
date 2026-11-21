using BaseLib.Abstracts;
using BaseLib.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BossedRelics.BossedRelicsCode;

public class NewLeafSingleton() : CustomSingletonModel(HookType.Run)
{
    // new persistent field to track relic charges, displayed as counter
    public static readonly SavedSpireField<NewLeaf, int> Charges = new(() => 0, MainFile.ModId + ".Charges");

    private static void ModifyCharges(NewLeaf relic, int amount)
    {
        Charges[relic] += amount;
        relic.InvokeDisplayAmountChanged();
    }

    [HarmonyPatch(typeof(RelicModel), nameof(RelicModel.DisplayAmount), MethodType.Getter)]
    static class DisplayAmountPatch
    {
        [HarmonyPrefix]
        internal static bool BeforeGetDisplayAmount(RelicModel __instance, ref int __result)
        {
            if (__instance is NewLeaf relic)
            {
                __result = Charges[relic];
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(RelicModel), nameof(RelicModel.ShowCounter), MethodType.Getter)]
    static class ShowCounterPatch
    {
        [HarmonyPrefix]
        internal static bool BeforeGetShowCounter(RelicModel __instance, ref bool __result)
        {
            if (__instance is NewLeaf && BossedModConfig.NewLeaf)
            {
                __result = true;
                return false;
            }
            return true;
        }
    }

    public override async Task BeforeCardRemoved(CardModel card)
    {
        if (!BossedModConfig.NewLeaf
            || card.Rarity != CardRarity.Basic
            || !LocalContext.IsMe(card.Owner))
            return;
        NewLeaf? relic = card.Owner.GetRelic<NewLeaf>();
        if (relic != null)
            ModifyCharges(relic, 1);
    }

    public override bool TryModifyCardBeingAddedToDeck(CardModel card, out CardModel? newCard)
    {
        if (BossedModConfig.NewLeaf && LocalContext.IsMe(card.Owner))
        {
            NewLeaf? relic = card.Owner.GetRelic<NewLeaf>();
            if (relic != null
                && Charges[relic] > 0
                && card.IsUpgradable
                && card.CurrentUpgradeLevel < 1)
            {
                relic.Flash();
                ModifyCharges(relic, -1);
                MainFile.Logger.Info("New Leaf upgraded " + card.Id);
                newCard = relic.Owner.RunState.CloneCard(card);
                CardCmd.Upgrade(newCard);
                return true;
            }
        }
        newCard = null;
        return false;
    }
}
