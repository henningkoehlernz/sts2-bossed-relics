using BaseLib.Abstracts;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Potions;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes.Relics;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace BossedRelics.BossedRelicsCode;

/*
MegaCrit.Sts2.Core.Nodes.Relics.NRelicInventoryHolder:
-----------------------------------------------------
public void RefreshAmount()
{
    if (this._relic.Model.ShowCounter && RunManager.Instance.IsInProgress)
    {
        this._amountLabel.Visible = true;
        this._amountLabel.SetTextAutoSize(this._relic.Model.DisplayAmount.ToString());
    }
    else
        this._amountLabel.Visible = false;
}
*/

public class NeowsSacrificeSingleton : CustomSingletonModel
{
    const int BaseChance = 2;

    public NeowsSacrificeSingleton() : base(HookType.Run)
    {
        RelicCounter.Create<NeowsSacrifice>(BaseChance);
    }

    [HarmonyPatch(typeof(NRelicInventoryHolder), nameof(NRelicInventoryHolder.RefreshAmount))]
    public static class RefreshAmountPatch
    {
        public static void Postfix(NRelicInventoryHolder __instance)
        {
            RelicModel? relic = __instance._relic._model;
            if (!BossedModConfig.NeowsSacrifice || relic is not NeowsSacrifice)
                return;
            if (relic.ShowCounter && RunManager.Instance.IsInProgress)
                __instance._amountLabel.SetTextAutoSize(relic.DisplayAmount + "%");
        }
    }

    public override bool TryModifyRewards(Player player, List<Reward> rewards, AbstractRoom? room)
    {
        if (room is null
            || !room.RoomType.IsCombatRoom()
            || room.RoomType == RoomType.Boss && player.RunState.CurrentActIndex >= player.RunState.Acts.Count - 1)
            return false;
        bool modified = false;
        foreach (NeowsSacrifice r in Util.GetBossedRelics<NeowsSacrifice>(player))
        {
            int chance = RelicCounter.Get(r);
            int roll = player.PlayerRng.Rewards.NextInt() % 100;
            MainFile.Logger.Info("Neow's Sacrifice: roll=" + roll + " (" + chance + "% chance)");
            if (roll < chance)
            {
                RelicCounter.Set(r, BaseChance);
                rewards.Add(new PotionReward(ModelDb.Potion<Ambergris>().ToMutable(), player));
                modified = true;
            }
            else
                RelicCounter.Add(r, BaseChance);
        }
        return modified;
    }
}
