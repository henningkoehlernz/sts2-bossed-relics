using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace BossedRelics.BossedRelicsCode;

public class YummyCookieSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterCombatVictory(CombatRoom room)
    {
        if (!BossedModConfig.YummyCookie)
            return;
        Player? player = Util.GetPlayer();
        if (player == null || player.Creature.IsDead)
            return;
        foreach (RelicModel r in player.Relics)
            if (r is YummyCookie)
            {
                int upgradedCards = player.Deck.Cards.Count(c => c.IsUpgraded);
                int healAmount = upgradedCards / Math.Max(1, r.DynamicVars.Cards.IntValue);
                if (healAmount > 0)
                {
                    r.Flash();
                    await CreatureCmd.Heal(player.Creature, healAmount);
                }
            }
    }
}
