using HarmonyLib;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace BossedRelics.BossedRelicsCode;

/*
MegaCrit.Sts2.Core.Models.RelicModel:
public LocString Description => new LocString("relics", this.Id.Entry + ".description");
public LocString EventDescription
{
 get => LocString.GetIfExists("relics", this.Id.Entry + ".eventDescription") ?? this.Description;
}
public HoverTip HoverTip
{
 get
 {
   LocString description = this.DynamicDescription;
   if (this.IsMelted)
   {
     description = new LocString("gameplay_ui", "RELIC_IS_MELTED");
     description.Add("description", this.DynamicDescription);
   }
   else if (this.IsUsedUp && this.IsMutable)
   {
     description = new LocString("gameplay_ui", "RELIC_USED_UP");
     description.Add("description", this.DynamicDescription);
   }
   HoverTip hoverTip = new HoverTip(this.Title, description);
   hoverTip.SetCanonicalModel((AbstractModel) this.CanonicalInstance);
   return hoverTip;
 }
}
*/

[HarmonyPatch(typeof(RelicModel))]
internal static class RelicModelPatch
{
    private static bool BossedDescription(RelicModel __instance, ref LocString __result)
    {
        if (BossedModConfig.IsBossed(__instance, false))
        {
            LocString? description = LocString.GetIfExists("relics", __instance.Id.Entry + ".bossed");
            if (description != null)
            {
                __result = description;
                return false;
            }
        }
        return true;
    }

    [HarmonyPrefix]
    [HarmonyPatch(nameof(RelicModel.Description), MethodType.Getter)]
    internal static bool BeforeDescription(RelicModel __instance, ref LocString __result)
    {
        return BossedDescription(__instance, ref __result);
    }

    [HarmonyPrefix]
    [HarmonyPatch(nameof(RelicModel.EventDescription), MethodType.Getter)]
    internal static bool BeforeEventDescription(RelicModel __instance, ref LocString __result)
    {
        return BossedDescription(__instance, ref __result);
    }

    [HarmonyPrefix]
    [HarmonyPatch(nameof(RelicModel.HoverTip), MethodType.Getter)]
    internal static bool BeforeHoverTip(RelicModel __instance, ref HoverTip __result)
    {
        if (__instance.IsUsedUp && __instance.IsMutable && BossedModConfig.IsBossed(__instance, false))
        {
            LocString? description = LocString.GetIfExists("relics", __instance.Id.Entry + ".bossed_used");
            if (description != null)
            {
                __result = new HoverTip(__instance.Title, description);
                __result.SetCanonicalModel(__instance.CanonicalInstance);
                return false;
            }
        }
        return true;
    }
}
