using BaseLib.Config;
using HarmonyLib;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization;

namespace BossedRelics.BossedRelicsCode;

/*
BaseLib.Config.ModConfig:
------------------------
protected string GetLabelText(string labelName, bool slugify = true)
{
   var key = slugify ? StringHelper.Slugify(labelName) : labelName;
   var loc = LocString.GetIfExists("settings_ui", $"{ModPrefix}{key}.title");
   return loc != null ? loc.GetFormattedText() : labelName;
}
*/

[HarmonyPatch(typeof(ModConfig), "GetLabelText", typeof(string), typeof(bool))]
internal static class ModConfigPatch
{
    [HarmonyPrefix]
    internal static bool BeforeGetLabelText(ModConfig __instance, string labelName, bool slugify, ref string __result)
    {
        if (__instance.GetType() == typeof(BossedModConfig))
        {
            var key = slugify ? StringHelper.Slugify(labelName) : labelName;
            var loc = LocString.GetIfExists("relics", $"{key}.title");
            __result = loc != null ? loc.GetFormattedText() : labelName;
            return false;
        }
        return true;
    }
}
