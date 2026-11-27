using BaseLib.Abstracts;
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
        if (room is null
            || !room.RoomType.IsCombatRoom()
            || room.RoomType == RoomType.Boss && player.RunState.CurrentActIndex >= player.RunState.Acts.Count - 1)
            return false;
        int relicCount = Util.GetBossedRelics<NeowsSacrifice>(player).Count();
        if (relicCount > 0)
        {
            int baseChance = room.RoomType == RoomType.Boss ? 15 : room.RoomType == RoomType.Elite ? 10 : 5;
            int chance = Math.Min(baseChance * relicCount, 100);
            int roll = player.PlayerRng.Rewards.NextInt() % 100;
            MainFile.Logger.Info("Neow's Sacrifice: roll=" + roll + " (" + chance + "% chance)");
            if (roll < chance)
            {
                rewards.Add(new PotionReward(ModelDb.Potion<Ambergris>().ToMutable(), player));
                return true;
            }
        }
        return false;
    }
}
