using BaseLib.Abstracts;
using BaseLib.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace BossedRelics.BossedRelicsCode;

public class PandorasBoxSingleton : CustomSingletonModel
{
    public PandorasBoxSingleton() : base(HookType.Combat)
    {
        RelicCounter.Create<PandorasBox>(
            rc => true,
            rc => DisplayAmount(rc.Relic, rc.Counter),
            8);
    }

    private static int DisplayAmount(RelicModel relic, int counter)
    {
        // turn counting starts at 1
        if (CombatManager.Instance.IsInProgress)
        {
            int turnNumber = relic.Owner.PlayerCombatState?.TurnNumber ?? 1;
                return Math.Max(0, counter + 1 - turnNumber);
        }
        return counter;
    }

    [HarmonyPatch(typeof(PandorasBox))]
    internal static class PandorasBoxPatch
    {
        [HarmonyPrefix]
        [HarmonyPatch(nameof(PandorasBox.AfterObtained))]
        public static bool BeforeAfterObtained(PandorasBox __instance)
        {
            // Set this even if relic is disabled, in case it's enabled later
            RelicCounter.Set(__instance, __instance.Owner.Deck.Cards.Count(c => c.IsBasicStrikeOrDefend));
            return true;
        }
    }

    public override async Task AfterCombatEnd(CombatRoom room)
    {
        if (!BossedModConfig.PandorasBox) return;
        foreach (RelicModel r in Util.GetPlayer()?.Relics ?? [])
            if (r is PandorasBox)
                r.InvokeDisplayAmountChanged();
    }

    public override async Task AfterAutoPrePlayPhaseEntered(PlayerChoiceContext choiceContext, Player player)
    {
        if (!BossedModConfig.PandorasBox
            || !LocalContext.IsMe(player))
            return;
        foreach (RelicModel r in player.Relics)
            if (r is PandorasBox)
            {
                r.InvokeDisplayAmountChanged();
                if (r.DisplayAmount == 0)
                {
                    r.Flash();
                    await CardPileCmd.AutoPlayFromDrawPile(choiceContext, r.Owner, 1, CardPilePosition.Top, false);
                }
            }
    }
}
