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

    // get local player if it's their turn
    public static Player? TurnPlayer(CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player)
            return null;
        Player? player = GetPlayer();
        if (player == null || !participants.Contains(player.Creature))
            return null;
        return player;
    }

    public static IEnumerable<RelicModel> GetRelics<T>(RunState? runState = null) where T : RelicModel
    {
        return Util.GetPlayer(runState ?? GetRun())?.Relics.Where(r => r is T) ?? [];
    }

    public static IEnumerable<RelicModel> GetBossedRelics<T>(RunState? runState = null) where T : RelicModel
    {
        return BossedModConfig.IsBossed<T>() ? GetRelics<T>(runState) : [];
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
