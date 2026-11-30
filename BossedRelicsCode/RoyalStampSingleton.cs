using System.Runtime.InteropServices;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;

namespace BossedRelics.BossedRelicsCode;

public class RoyalStampSingleton() : CustomSingletonModel(HookType.Combat)
{
    private static readonly Dictionary<CardModel, int> TimesRetained = new();

    public override async Task AfterFlush(
        PlayerChoiceContext choiceContext,
        Player player,
        IReadOnlyCollection<CardModel> flushedCards,
        IReadOnlyCollection<CardModel> retainedCards)
    {
        foreach (RoyalStamp r in Util.GetBossedRelics<RoyalStamp>(player))
            if (retainedCards.Any())
            {
                r.Flash();
                foreach (CardModel card in retainedCards)
                    CollectionsMarshal.GetValueRefOrAddDefault(TimesRetained, card, out bool exists)++;
            }
    }

    public override async Task AfterCombatEnd(CombatRoom room)
    {
        TimesRetained.Clear();
    }

    public override Decimal ModifyDamageAdditive(
        Creature? target,
        Decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (cardSource is null)
            return 0;
        return TimesRetained.GetValueOrDefault(cardSource);
    }

    public override Decimal ModifyBlockAdditive(
        Creature target,
        Decimal block,
        ValueProp props,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (cardSource is null)
            return 0;
        return TimesRetained.GetValueOrDefault(cardSource);
    }
}
