using BaseLib.Abstracts;
using BaseLib.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace BossedRelics.BossedRelicsCode;

public class SeaGlassSingleton() : CustomSingletonModel(HookType.Combat)
{
    public static readonly SpireField<SeaGlass, List<string>> ColorsPlayed = new(() => []);

    [HarmonyPatch(typeof(RelicModel))]
    static class CounterPatch
    {
        [HarmonyPrefix]
        [HarmonyPatch(nameof(RelicModel.DisplayAmount), MethodType.Getter)]
        internal static bool BeforeGetDisplayAmount(RelicModel __instance, ref int __result)
        {
            if (__instance is SeaGlass relic && BossedModConfig.SeaGlass)
            {
                __result = ColorsPlayed[relic]?.Count ?? 0;
                return false;
            }
            return true;
        }

        [HarmonyPrefix]
        [HarmonyPatch(nameof(RelicModel.ShowCounter), MethodType.Getter)]
        internal static bool BeforeGetShowCounter(RelicModel __instance, ref bool __result)
        {
            if (__instance is SeaGlass && BossedModConfig.SeaGlass)
            {
                __result = CombatManager.Instance.IsInProgress;
                return false;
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
        if (!BossedModConfig.SeaGlass) return;
        foreach (RelicModel r in Util.TurnPlayer(side, participants)?.Relics ?? [])
            if (r is SeaGlass relic)
            {
                ColorsPlayed[relic]!.Clear();
                r.InvokeDisplayAmountChanged();
            }
    }

    public override async Task AfterCombatEnd(CombatRoom room)
    {
        if (!BossedModConfig.SeaGlass) return;
        foreach (RelicModel r in Util.GetPlayer()?.Relics ?? [])
            if (r is SeaGlass)
                r.InvokeDisplayAmountChanged();
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!BossedModConfig.SeaGlass
            || !LocalContext.IsMe(cardPlay.Player))
            return;
        foreach (RelicModel r in cardPlay.Player.Relics)
            if (r is SeaGlass relic)
            {
                string color = cardPlay.Card.Pool.EnergyColorName;
                List<string> colorsPlayed = ColorsPlayed[relic]!;
                if (!colorsPlayed.Contains(color))
                {
                    colorsPlayed.Add(color);
                    r.InvokeDisplayAmountChanged();
                    MainFile.Logger.Info("SeaGlass: played " + String.Join(",", colorsPlayed));
                    if (colorsPlayed.Count == 3)
                    {
                        r.Flash();
                        await PlayerCmd.GainEnergy(1, r.Owner);
                    }
                }
            }
    }
}
