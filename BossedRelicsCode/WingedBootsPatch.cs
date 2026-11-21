using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace BossedRelics.BossedRelicsCode;

[HarmonyPatch(typeof(WingedBoots))]
public static class WingedBootsPatch
{
    [HarmonyPostfix]
    [HarmonyPatch(nameof(WingedBoots.AfterRoomEntered))]
    internal static async Task AfterAfterRoomEntered(Task __result, WingedBoots __instance, AbstractRoom room)
    {
        await __result;
        if (BossedModConfig.WingedBoots && room.RoomType == RoomType.RestSite && __instance.TimesUsed > 0)
        {
            __instance.TimesUsed--;
            __instance.Status = RelicStatus.Normal;
        }
    }
}
