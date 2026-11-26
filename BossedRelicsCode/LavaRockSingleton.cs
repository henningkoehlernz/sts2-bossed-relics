using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace BossedRelics.BossedRelicsCode;

public class LavaRockSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterRoomEntered(AbstractRoom room)
    {
        if (!BossedModConfig.LavaRock
            || room.RoomType != RoomType.Boss)
            return;
        foreach (RelicModel r in Util.GetPlayer()?.Relics ?? [])
            if (r is LavaRock)
            {
                r.Flash();
                await PowerCmd.Apply<StrengthPower>(new ThrowingPlayerChoiceContext(), r.Owner.Creature, 1, r.Owner.Creature, null);
            }
    }
}
