using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace BossedRelics.BossedRelicsCode;

public class GlassEyeSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!BossedModConfig.GlassEye
            || !LocalContext.IsMe(cardPlay.Player))
            return;
        foreach (RelicModel r in cardPlay.Player.Relics)
            if (r is GlassEye)
            {
                if (cardPlay.Card.Rarity == CardRarity.Common && r.Status == RelicStatus.Disabled)
                    r.Status = RelicStatus.Normal;
                else if (cardPlay.Card.Rarity == CardRarity.Uncommon && r.Status == RelicStatus.Normal)
                    r.Status = RelicStatus.Active;
                else if (cardPlay.Card.Rarity == CardRarity.Rare && r.Status == RelicStatus.Active)
                {
                    r.Status = RelicStatus.Disabled;
                    r.Flash();
                    await PlayerCmd.GainEnergy(1, cardPlay.Player);
                }
            }
    }

    public override async Task AfterCombatEnd(CombatRoom room)
    {
        if (!BossedModConfig.GlassEye) return;
        foreach (RelicModel r in Util.GetPlayer()?.Relics ?? [])
            if (r is GlassEye)
                r.Status = RelicStatus.Normal;
    }

    public override async Task BeforeCombatStart()
    {
        if (!BossedModConfig.GlassEye) return;
        foreach (RelicModel r in Util.GetPlayer()?.Relics ?? [])
            if (r is GlassEye)
                r.Status = RelicStatus.Disabled;
    }
}
