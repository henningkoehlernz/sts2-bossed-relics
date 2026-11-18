using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace BossedRelics.BossedRelicsCode;

public class PearlRelicSingleton() : CustomSingletonModel(HookType.Run)
{
    public override async Task AfterRoomEntered(AbstractRoom room)
    {
        Player? player = MainFile.GetPlayer();
        if (player is null || player.RunState.BaseRoom != room)
            return;
        Dictionary<Type, double> perls = new Dictionary<Type, double>
        {
            [typeof(CursedPearl)] = 0.03,
            [typeof(GoldenPearl)] = 0.01,
        };
        foreach (RelicModel r in player.Relics)
        {
            if (perls.TryGetValue(r.GetType(), out double interest) && BossedModConfig.IsBossed(r))
            {
                int gain = (int)(player.Gold * interest);
                if (gain > 0)
                {
                    r.Flash();
                    await PlayerCmd.GainGold(gain, player);
                }
            }
        }
    }
}
