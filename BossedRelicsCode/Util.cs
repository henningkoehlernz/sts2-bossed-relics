using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;

namespace BossedRelics.BossedRelicsCode;

public static class Util
{
    // get local player if it's their turn
    public static Player? TurnPlayer(CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player)
            return null;
        Player? player = MainFile.GetPlayer();
        if (player == null || !participants.Contains(player.Creature))
            return null;
        return player;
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

}
