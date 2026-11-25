using BaseLib.Abstracts;
using BaseLib.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace BossedRelics.BossedRelicsCode;

public class PandorasBoxSingleton() : CustomSingletonModel(HookType.Combat)
{
    public static readonly SavedSpireField<PandorasBox, int> Transformed = new(() => 8, MainFile.ModId + ".Transformed");

    [HarmonyPatch(typeof(PandorasBox))]
    internal static class PandorasBoxPatch
    {
        [HarmonyPrefix]
        [HarmonyPatch(nameof(PandorasBox.AfterObtained))]
        public static bool BeforeAfterObtained(PandorasBox __instance)
        {
            // Set this even if relic is disabled, in case it's enabled later
            Transformed.Set(__instance, __instance.Owner.Deck.Cards.Count(c => c.IsBasicStrikeOrDefend));
            if (BossedModConfig.PandorasBox)
                __instance.InvokeDisplayAmountChanged();
            return true;
        }
    }

    [HarmonyPatch(typeof(RelicModel))]
    static class CounterPatch
    {
        [HarmonyPrefix]
        [HarmonyPatch(nameof(RelicModel.DisplayAmount), MethodType.Getter)]
        internal static bool BeforeGetDisplayAmount(RelicModel __instance, ref int __result)
        {
            if (__instance is PandorasBox relic)
            {
                // turn counting starts at 1
                if (CombatManager.Instance.IsInProgress)
                {
                    int turnNumber = relic.Owner.PlayerCombatState?.TurnNumber ?? 1;
                    __result = Math.Max(0, Transformed[relic] + 1 - turnNumber);
                }
                else
                    __result = Transformed[relic];
                return false;
            }
            return true;
        }

        [HarmonyPrefix]
        [HarmonyPatch(nameof(RelicModel.ShowCounter), MethodType.Getter)]
        internal static bool BeforeGetShowCounter(RelicModel __instance, ref bool __result)
        {
            if (__instance is PandorasBox && BossedModConfig.PandorasBox)
            {
                __result = true;
                return false;
            }
            return true;
        }
    }

    public override async Task AfterCombatEnd(CombatRoom room)
    {
        if (!BossedModConfig.PandorasBox) return;
        foreach (RelicModel r in Util.GetPlayer()?.Relics ?? [])
            if (r is PandorasBox)
                r.InvokeDisplayAmountChanged();
    }

    public override async Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (!BossedModConfig.PandorasBox) return;
        foreach (RelicModel r in Util.TurnPlayer(side, participants)?.Relics ?? [])
            if (r is PandorasBox)
            {
                r.InvokeDisplayAmountChanged();
                if (r.DisplayAmount == 0)
                {
                    r.Flash();
                    await CardPileCmd.AutoPlayFromDrawPile(choiceContext, r.Owner, 1, CardPilePosition.Top, false);
                }
            }
    }
}
