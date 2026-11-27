using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Runs;

namespace BossedRelics.BossedRelicsCode;

public class TouchOfOrobasSingleton() : CustomSingletonModel(HookType.Run)
{
    public override bool TryModifyCardRewardOptions(Player player, List<CardCreationResult> rewardOptions, CardCreationOptions creationOptions)
    {
        if (creationOptions.Source != CardCreationSource.Encounter
            || !creationOptions.Flags.HasFlag(CardCreationFlags.IsCardReward))
            return false;
        bool modified = false;
        foreach (TouchOfOrobas r in Util.GetBossedRelics<TouchOfOrobas>(player))
        {
            List<CardPoolModel> foreignPools = player.UnlockState.CharacterCardPools.Where(c => c != player.Character.CardPool).ToList();
            CardCreationOptions foreignOptions = new(foreignPools, CardCreationSource.Other, creationOptions.RarityOdds);
            CardCreationResult? extraReward = CardFactory.CreateForReward(player, 1, foreignOptions).FirstOrDefault();
            if (extraReward != null)
            {
                extraReward.ModifyCard(extraReward.Card, r);
                rewardOptions.Add(extraReward);
                modified = true;
            }
        }
        return modified;
    }
}
