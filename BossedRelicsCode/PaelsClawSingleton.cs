using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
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
            if (room is not CombatRoom)
                return;
            foreach (PaelsClaw r in Util.GetBossedRelics<PaelsClaw>())
                await PowerCmd.Apply<StrengthPower>(new ThrowingPlayerChoiceContext(), r.Owner.Creature, 3, null, null);
        }
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Enchantment is not Goopy)
            return;
        foreach (PaelsClaw r in Util.GetBossedRelics<PaelsClaw>(cardPlay.Player))
        {
            r.Flash();
            await PowerCmd.Apply<StrengthPower>(new ThrowingPlayerChoiceContext(), r.Owner.Creature, -1, null, null);
        }
    }
}
