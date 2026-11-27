using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Runs;

namespace BossedRelics.BossedRelicsCode;

public static class Util
{
    public static RunState? GetRun()
    {
        return NGame.Instance?.CurrentRunNode?._state;
    }

    public static Player? GetPlayer(RunState? runState)
    {
        if (runState is null)
            return null;
        // Safety net against LocalContext not being initialized yet
        if (runState._players.Count == 1)
            return runState._players[0];
        return LocalContext.GetMe(runState);
    }

    public static Player? GetPlayer()
    {
        return GetPlayer(GetRun());
    }

    public static IEnumerable<T> GetBossedRelics<T>(CombatSide side, IEnumerable<Creature> participants) where T : RelicModel
    {
        if (side != CombatSide.Player || !BossedModConfig.IsBossed<T>())
            return [];
        Player? player = participants.Select(c => c.Player).Where(LocalContext.IsMe).FirstOrDefault();
        return player?.Relics.OfType<T>() ?? [];
    }

    public static IEnumerable<T> GetBossedRelics<T>(Player player) where T : RelicModel
    {
        return BossedModConfig.IsBossed<T>() && LocalContext.IsMe(player) ? player.Relics.OfType<T>() : [];
    }

    public static IEnumerable<T> GetBossedRelics<T>() where T : RelicModel
    {
        return BossedModConfig.IsBossed<T>() ? GetPlayer()?.Relics.OfType<T>() ?? [] : [];
    }

    public static List<CardModel> CombatPile(Player player)
    {
        return [
            ..PileType.Draw.GetPile(player).Cards,
            ..PileType.Hand.GetPile(player).Cards,
            ..PileType.Discard.GetPile(player).Cards,
            ..PileType.Play.GetPile(player).Cards,
        ];
    }

    public static void UpgradeRandomCardInDeck(RelicModel relic, CardType cardType)
    {
        List<CardModel> choices = relic.Owner.Deck.Cards.Where(c => c.Type == cardType && c.IsUpgradable).ToList();
        if (choices.Count > 0)
        {
            relic.Flash();
            CardModel pick = choices[relic.Owner.RunState.Rng.CombatCardSelection.NextInt(choices.Count)];
            CardCmd.Upgrade(pick);
            MainFile.Logger.Info(relic.Id + " upgraded " + pick.Id);
        }
    }
}
