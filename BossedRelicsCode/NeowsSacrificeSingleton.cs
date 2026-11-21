using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Potions;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;

namespace BossedRelics.BossedRelicsCode;

public class NeowsSacrificeSingleton() : CustomSingletonModel(HookType.Run)
{
    public override bool TryModifyRewards(Player player, List<Reward> rewards, AbstractRoom? room)
    {
        if (!BossedModConfig.NeowsSacrifice
            || room is null
            || !room.RoomType.IsCombatRoom()
            || room.RoomType == RoomType.Boss && player.RunState.CurrentActIndex >= player.RunState.Acts.Count - 1
            || !LocalContext.IsMe(player))
            return false;
        NeowsSacrifice? relic = player.GetRelic<NeowsSacrifice>();
        if (relic is not null)
        {
            int chance = room.RoomType == RoomType.Boss ? 15 : room.RoomType == RoomType.Elite ? 10 : 5;
            int roll = player.PlayerRng.Rewards.NextInt() % 100;
            MainFile.Logger.Info("Neow's Sacrifice: roll=" + roll + " (" + chance + "% chance)");
            if (roll < chance)
            {
                rewards.Add(new PotionReward(ModelDb.Potion<Ambergris>().ToMutable(), player));
                relic.Flash();
                return true;
            }
        }
        return false;
    }
}
