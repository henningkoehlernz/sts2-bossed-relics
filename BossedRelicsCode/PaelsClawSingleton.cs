using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace BossedRelics.BossedRelicsCode;

public class PaelsClawSingleton() : CustomSingletonModel(HookType.Combat)
{
    public class PaelsClawRunSingleton() : CustomSingletonModel(HookType.Run)
    {
        public override async Task AfterRoomEntered(AbstractRoom room)
        {
            if (!BossedModConfig.PaelsClaw
                || room is not CombatRoom)
                return;
            foreach (RelicModel r in Util.GetPlayer()?.Relics ?? [])
                if (r is PaelsClaw)
                    await PowerCmd.Apply<StrengthPower>(new ThrowingPlayerChoiceContext(), r.Owner.Creature, 3, null,
                        null);
        }
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!BossedModConfig.PaelsClaw
            || cardPlay.Card.Enchantment is not Goopy
            || !LocalContext.IsMe(cardPlay.Player))
            return;
        foreach (RelicModel r in cardPlay.Player.Relics)
            if (r is PaelsClaw)
            {
                r.Flash();
                await PowerCmd.Apply<StrengthPower>(new ThrowingPlayerChoiceContext(), r.Owner.Creature, -1, null, null);
            }
    }
}
