using BaseLib.Abstracts;
using BaseLib.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace BossedRelics.BossedRelicsCode;

public class GoldenCompassSingleton() : CustomSingletonModel(HookType.Run)
{
    public static readonly SavedSpireField<GoldenCompass, int> Gold = new(() => 13, MainFile.ModId + ".Gold");

    [HarmonyPatch(typeof(RelicModel))]
    static class CounterPatch
    {
        [HarmonyPrefix]
        [HarmonyPatch(nameof(RelicModel.DisplayAmount), MethodType.Getter)]
        internal static bool BeforeGetDisplayAmount(RelicModel __instance, ref int __result)
        {
            if (__instance is GoldenCompass relic && BossedModConfig.GoldenCompass)
            {
                __result = Gold[relic];
                return false;
            }
            return true;
        }

        [HarmonyPrefix]
        [HarmonyPatch(nameof(RelicModel.ShowCounter), MethodType.Getter)]
        internal static bool BeforeGetShowCounter(RelicModel __instance, ref bool __result)
        {
            if (__instance is GoldenCompass && BossedModConfig.GoldenCompass)
            {
                __result = true;
                return false;
            }
            return true;
        }
    }

    public override async Task AfterRoomEntered(AbstractRoom room)
    {
        RunState? runState = Util.GetRun();
        Player? player = Util.GetPlayer(runState);
        if (!BossedModConfig.GoldenCompass
            || runState is null
            || player is null
            || runState.CurrentRoomCount > 1
            || runState.VisitedMapCoords.Count < 3)
            return;
        IReadOnlyList<MapCoord> visitedMapCoords = runState.VisitedMapCoords;
        int currentCol = visitedMapCoords[^1].col;
        int crossedCol = visitedMapCoords[^2].col;
        int earlierCol = visitedMapCoords[^3].col;
        bool straight = currentCol < crossedCol == crossedCol < earlierCol
                        && currentCol > crossedCol == crossedCol > earlierCol;
        if (!straight)
            return;
        foreach (RelicModel r in player.Relics)
            if (r is GoldenCompass relic)
            {
                r.Flash();
                await PlayerCmd.GainGold(Gold[relic]++, player);
                r.InvokeDisplayAmountChanged();
            }
    }
}
