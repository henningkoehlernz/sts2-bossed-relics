using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace BossedRelics.BossedRelicsCode;

public class GoldenCompassSingleton : CustomSingletonModel
{
    public GoldenCompassSingleton() : base(HookType.Run)
    {
        RelicCounter.Create<GoldenCompass>(13);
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
        // boss rooms are big and mess up "exactly straight" checks, so we allow some flexibility here
        bool straight = currentCol < crossedCol == crossedCol < earlierCol
                        && currentCol > crossedCol == crossedCol > earlierCol;
        MainFile.Logger.Info($"Golden Compass: {earlierCol} -> {crossedCol} -> {currentCol} ({(straight ? "" : "not ")}straight enough)");
        if (!straight)
            return;
        foreach (RelicModel r in player.Relics)
            if (r is GoldenCompass relic)
            {
                r.Flash();
                int goldGain = RelicCounter.Get(relic);
                await PlayerCmd.GainGold(goldGain, player);
                RelicCounter.Set(relic, goldGain + 1);
            }
    }
}
