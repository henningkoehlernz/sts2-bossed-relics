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
        if (currentCol - crossedCol != crossedCol - earlierCol)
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
