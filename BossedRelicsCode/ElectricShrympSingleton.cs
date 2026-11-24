using BaseLib.Abstracts;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Orbs;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace BossedRelics.BossedRelicsCode;

public class ElectricShrympSingleton() : CustomSingletonModel(HookType.Combat)
{
    [HarmonyPatch(typeof(ElectricShrymp), "ExtraHoverTips", MethodType.Getter)]
    internal static class HoverTipPatch
    {
        [HarmonyPostfix]
        internal static void AfterGetExtraHoverTips(ref IEnumerable<IHoverTip> __result)
        {
            if (BossedModConfig.ElectricShrymp)
                __result = [
                    ..__result,
                    HoverTipFactory.Static(StaticHoverTip.Channeling),
                    HoverTipFactory.FromOrb<LightningOrb>()
                ];
        }
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!BossedModConfig.ElectricShrymp
            || cardPlay.Card.Type != CardType.Skill
            || cardPlay.Card.Enchantment == null
            || !LocalContext.IsMe(cardPlay.Player))
            return;
        foreach (RelicModel r in cardPlay.Player.Relics)
            if (r is ElectricShrymp)
            {
                if (r.Status == RelicStatus.Active)
                {
                    r.Flash();
                    r.Status = RelicStatus.Normal;
                    await OrbCmd.Channel<LightningOrb>(choiceContext, r.Owner);
                }
                else
                    r.Status = RelicStatus.Active;
            }
    }

    public override async Task AfterCombatEnd(CombatRoom room)
    {
        if (!BossedModConfig.ElectricShrymp) return;
        foreach (RelicModel r in Util.GetPlayer()?.Relics ?? [])
            if (r is ElectricShrymp)
                r.Status = RelicStatus.Normal;
    }
}
