using System.Reflection;
using BaseLib.Config;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Runs;

namespace BossedRelics.BossedRelicsCode;

//You're recommended but not required to keep all your code in this package and all your assets in the BossedRelics folder.
[ModInitializer(nameof(Initialize))]
public partial class MainFile : Node
{
    public const string ModId = "BossedRelics"; //At the moment, this is used only for the Logger and harmony names.

    public static MegaCrit.Sts2.Core.Logging.Logger Logger { get; } =
        new(ModId, MegaCrit.Sts2.Core.Logging.LogType.Generic);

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

    public static void Initialize()
    {
        ModConfigRegistry.Register(ModId, new BossedModConfig());

        var assembly = Assembly.GetExecutingAssembly();
        //If you want to use scripts defined in your mod for Godot scenes, uncomment the following line.
        //Godot.Bridge.ScriptManagerBridge.LookupScriptsInAssembly(assembly);
        Harmony harmony = new(ModId);
        harmony.PatchAll(assembly);
    }
}
