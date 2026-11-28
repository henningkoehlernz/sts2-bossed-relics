using BaseLib.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;

namespace BossedRelics.BossedRelicsCode;

using Input = (RelicModel Relic, int Counter);

// utility class for counter tracking on relics
public static class RelicCounter
{
    private record CounterProperties
    {
        public required Predicate<Input> ShowCounter;
        public required Func<Input, int> DisplayAmount;
        public SavedSpireField<RelicModel, int>? Counter;
    }
    private static readonly Dictionary<Type, CounterProperties> CounterPropertiesMap = new();

    [HarmonyPatch(typeof(RelicModel))]
    static class CounterPatch
    {
        [HarmonyPrefix]
        [HarmonyPatch(nameof(RelicModel.DisplayAmount), MethodType.Getter)]
        internal static bool BeforeGetDisplayAmount(RelicModel __instance, ref int __result)
        {
            if (CounterPropertiesMap.TryGetValue(__instance.GetType(), out var cp) && BossedModConfig.IsBossed(__instance))
            {
                __result = cp.DisplayAmount((__instance, cp.Counter?[__instance] ?? 0));
                return false;
            }
            return true;
        }

        [HarmonyPrefix]
        [HarmonyPatch(nameof(RelicModel.ShowCounter), MethodType.Getter)]
        internal static bool BeforeGetShowCounter(RelicModel __instance, ref bool __result)
        {
            if (CounterPropertiesMap.TryGetValue(__instance.GetType(), out var cp) && BossedModConfig.IsBossed(__instance))
            {
                __result = cp.ShowCounter((__instance, cp.Counter?[__instance] ?? 0));
                return false;
            }
            return true;
        }
    }

    private static string Name<T>() where T : RelicModel
    {
        return MainFile.ModId + "." + typeof(T).Name + ".Counter";
    }

    public static void Create<T>(Predicate<Input> showCounter, Func<Input, int> displayAmount, int defaultVal = 0) where T : RelicModel
    {
        var cp = new CounterProperties
        {
            ShowCounter = showCounter,
            DisplayAmount = displayAmount,
            Counter = new(() => defaultVal, Name<T>())
        };
        CounterPropertiesMap.Add(typeof(T), cp);
    }

    public static void CreateStateless<T>(Predicate<Input> showCounter, Func<Input, int> displayAmount) where T : RelicModel
    {
        var cp = new CounterProperties
        {
            ShowCounter = showCounter,
            DisplayAmount = displayAmount
        };
        CounterPropertiesMap.Add(typeof(T), cp);
    }

    public static void Create<T>(int defaultVal = 0) where T : RelicModel
    {
        var cp = new CounterProperties
        {
            ShowCounter = rc => true,
            DisplayAmount = rc => rc.Counter,
            Counter = new(() => defaultVal, Name<T>())
        };
        CounterPropertiesMap.Add(typeof(T), cp);
    }

    public static int Get(RelicModel r)
    {
        if (CounterPropertiesMap.TryGetValue(r.GetType(), out var cp))
        {
            if (cp.Counter is null)
            {
                MainFile.Logger.Error($"RelicCounter.Get: {r.GetType()} is stateless");
                return 0;
            }
            return cp.Counter[r];
        }
        MainFile.Logger.Error($"RelicCounter.Get: {r.GetType()} not found");
        return 0;
    }

    public static void Set(RelicModel r, int value)
    {
        if (CounterPropertiesMap.TryGetValue(r.GetType(), out var cp))
        {
            if (cp.Counter is null)
                MainFile.Logger.Error($"RelicCounter.Set: {r.GetType()} is stateless");
            else
                cp.Counter[r] = value;
            r.InvokeDisplayAmountChanged();
        }
        else
            MainFile.Logger.Error($"RelicCounter.Set: {r.GetType()} not found");
    }

    public static void Add(RelicModel r, int value)
    {
        if (CounterPropertiesMap.TryGetValue(r.GetType(), out var cp))
        {
            if (cp.Counter is null)
                MainFile.Logger.Error($"RelicCounter.Add: {r.GetType()} is stateless");
            else
                cp.Counter[r] += value;
            r.InvokeDisplayAmountChanged();
        }
        else
            MainFile.Logger.Error($"RelicCounter.Add: {r.GetType()} not found");
    }
}
