using System;

using BepInEx;
using BepInEx.Configuration;

using DvergrWorkers.Core;
using DvergrWorkers.Finder;
using DvergrWorkers.Prefabs;

using HarmonyLib;

using Jotunn.Managers;
using Jotunn.Utils;

namespace DvergrWorkers;

[BepInPlugin(PluginGUID, PluginName, PluginVersion)]
[BepInDependency(Jotunn.Main.ModGuid)]
[NetworkCompatibility(CompatibilityLevel.EveryoneMustHaveMod, VersionStrictness.Minor)]
public class DvergrWorkersPlugin : BaseUnityPlugin
{
    public const string PluginGUID = "javidahmed64592.dvergrworkers";
    public const string PluginName = "Dvergr Workers";
    public const string PluginVersion = "0.18.0";

    internal static BepInEx.Logging.ManualLogSource Log { get; private set; }

    private Harmony _harmony;

    private void Awake()
    {
        Log = Logger;
        WorkerConfig.Bind(Config);
        Translations.Load();

        _harmony = new Harmony(PluginGUID);
        if (!SafePatcher.PatchAll(_harmony, Config, Logger))
        {
            return;
        }

        // Fires at the main menu once vanilla prefabs can be cloned.
        PrefabManager.OnVanillaPrefabsAvailable += RegisterPrefabs;

        ConfigReload.Watch(this, Logger);
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "CA1822", Justification = "Unity message")]
    private void LateUpdate()
    {
        if (!SafePatcher.ModEnabled)
        {
            return;
        }

        WorkerFinder.LateUpdate(UnityEngine.Time.deltaTime);
    }

    private void OnDestroy()
    {
        ConfigReload.Stop();
        WorkerFinder.Stop();
        _harmony?.UnpatchSelf();
    }

    private void RegisterPrefabs()
    {
        // The event fires on every menu start; only build once.
        PrefabManager.OnVanillaPrefabsAvailable -= RegisterPrefabs;

        try
        {
            WorkerPrefabs.RegisterAll();
        }
        catch (Exception e)
        {
            Logger.LogError("Failed to register Dvergr worker prefabs: " + e);
        }
    }
}

internal static class WorkerConfig
{
    public static ConfigEntry<float> JobRadius;
    public static ConfigEntry<float> RespawnDelay;
    public static ConfigEntry<float> ThreatRadius;
    public static ConfigEntry<float> ThreatRetryDelay;
    public static ConfigEntry<int> TreesPerRound;
    public static ConfigEntry<int> StumpsPerRound;
    public static ConfigEntry<bool> TakeFromOutputChests;
    public static ConfigEntry<float> GroundPickupRadius;
    public static ConfigEntry<bool> FarmerPlantsLooseSeeds;
    public static ConfigEntry<bool> TreeFarmerPlantsLooseSeeds;
    public static ConfigEntry<float> TreeLooseSeedRadius;
    public static ConfigEntry<float> RefuelBelow;
    public static ConfigEntry<int> SeedReserve;
    public static ConfigEntry<int> PlantsPerTrip;
    public static ConfigEntry<int> MaxTrees;
    public static ConfigEntry<int> TreesPerTrip;
    public static ConfigEntry<float> TreeBuildingClearance;
    public static ConfigEntry<bool> WorkAtNight;
    public static ConfigEntry<float> WanderRadius;
    public static ConfigEntry<float> WanderPauseMin;
    public static ConfigEntry<float> WanderPauseMax;
    public static ConfigEntry<float> PersonalSpace;
    public static ConfigEntry<int> InventoryWidth;
    public static ConfigEntry<int> InventoryHeight;
    public static ConfigEntry<float> FinderArriveDistance;
    public static ConfigEntry<float> FinderTimeout;
    public static ConfigEntry<bool> FinderTrail;
    public static ConfigEntry<bool> FinderGlow;

    /// <summary>A setting that uses the server's value when the server has the mod.</summary>
    public static ConfigDescription Synced(string description, AcceptableValueBase range = null)
    {
        return new ConfigDescription(description + " (Synced with server)", range,
            new ConfigurationManagerAttributes { IsAdminOnly = true });
    }

    public static void Bind(ConfigFile config)
    {
        JobRadius = config.Bind("Workers", "JobRadius", 30f,
            Synced("Workers wander and perform tasks within this distance (metres) of their bed. A small tolerance is added for tasks.", new AcceptableValueRange<float>(5f, 100f)));
        RespawnDelay = config.Bind("Workers", "RespawnDelay", 30f,
            Synced("Seconds after a worker is lost before its bed spawns a replacement.", new AcceptableValueRange<float>(1f, 600f)));
        ThreatRadius = config.Bind("Workers", "ThreatRadius", 25f,
            Synced("Workers drop their task and defend the base when an enemy hurts a player or worker within this distance (metres). Enemies that have not attacked anyone are ignored.", new AcceptableValueRange<float>(5f, 80f)));
        ThreatRetryDelay = config.Bind("Workers", "ThreatRetryDelay", 10f,
            Synced("Seconds after being interrupted before a worker goes back to work (once no one nearby has been hurt for a few seconds), instead of waiting for the next task interval.", new AcceptableValueRange<float>(1f, 120f)));
        WorkAtNight = config.Bind("Workers", "WorkAtNight", false,
            Synced("If false, workers rest at night and only work in daylight."));

        WanderRadius = config.Bind("Idle", "WanderRadius", 12f,
            Synced("Idle workers stroll within this distance (metres) of their bed, favouring spots close to it. Never more than JobRadius.", new AcceptableValueRange<float>(3f, 100f)));
        WanderPauseMin = config.Bind("Idle", "PauseMin", 4f,
            Synced("Shortest time (seconds) an idle worker stands still between strolls.", new AcceptableValueRange<float>(0f, 120f)));
        WanderPauseMax = config.Bind("Idle", "PauseMax", 12f,
            Synced("Longest time (seconds) an idle worker stands still between strolls.", new AcceptableValueRange<float>(0f, 120f)));
        PersonalSpace = config.Bind("Idle", "PersonalSpace", 2.5f,
            Synced("An idle worker that a player stands closer to than this (metres) steps out of their way.", new AcceptableValueRange<float>(0.5f, 10f)));

        TakeFromOutputChests = config.Bind("Workers", "TakeFromOutputChests", true,
            Synced("Let workers take items from output chests when another worker nearby produces them, e.g. the blacksmith taking the woodcutter's wood. Other items in output chests are never touched."));
        GroundPickupRadius = config.Bind("Workers", "GroundPickupRadius", 4f,
            Synced("Workers that tend machines (blacksmith, barley, flax, eitr and frost) and the refueler also use items lying on the ground within this distance (metres) of the machine or fire they are tending, e.g. ore dropped next to a smelter or wood next to a hearth. Items on the ground are used before those in chests. Keep it small so they leave alone items dropped for other reasons, like wood while building. 0 turns this off.", new AcceptableValueRange<float>(0f, 8f)));
        InventoryWidth = config.Bind("Workers", "InventoryWidth", 8,
            Synced("Columns in a worker's own inventory.", new AcceptableValueRange<int>(1, 12)));
        InventoryHeight = config.Bind("Workers", "InventoryHeight", 4,
            Synced("Rows in a worker's own inventory.", new AcceptableValueRange<int>(1, 8)));

        FinderArriveDistance = config.Bind("Finder", "ArriveDistance", 3f,
            new ConfigDescription("Pressing E on a worker's bed shows the way to its worker. It stops once you are this close (metres) to the worker.",
                new AcceptableValueRange<float>(1f, 15f)));
        FinderTimeout = config.Bind("Finder", "Timeout", 180f,
            new ConfigDescription("Seconds after which the way to a worker stops being shown if you have not reached it. 0 keeps showing it until you get there or press E on the bed again.",
                new AcceptableValueRange<float>(0f, 1800f)));
        FinderTrail = config.Bind("Finder", "ShowTrail", true,
            "While showing the way to a worker, lay a trail of green arrows on the ground from you to the worker, along the path you would walk.");
        FinderGlow = config.Bind("Finder", "Glow", true,
            "While showing the way to a worker, make the worker glow green.");

        foreach (WorkerRole role in WorkerRoles.All)
        {
            role.BindConfig(config);
        }

        RefuelBelow = config.Bind(WorkerRoles.Refueler.Name, "RefuelBelow", 0.6f,
            Synced("A fire is topped up once its fuel falls to this fraction of its maximum.", new AcceptableValueRange<float>(0.1f, 1f)));
        SeedReserve = config.Bind(WorkerRoles.Farmer.Name, "SeedReserve", 4,
            Synced("The farmer plants raw ingredients (a carrot, a turnip...) to make more seeds once a crop's seeds fall to this many or fewer.", new AcceptableValueRange<int>(0, 50)));
        PlantsPerTrip = config.Bind(WorkerRoles.Farmer.Name, "PlantsPerTrip", 8,
            Synced("How many of one crop the farmer plants before moving on to the next, which keeps the crops evenly mixed.", new AcceptableValueRange<int>(1, 50)));
        FarmerPlantsLooseSeeds = config.Bind(WorkerRoles.Farmer.Name, "PlantLooseSeeds", true,
            Synced("The farmer tidies up seeds and crops lying on tilled soil in its job area. Seeds are planted before anything else and spares go to the input chest; crops such as carrots are planted when their seeds run low and otherwise go to the output chest."));
        TreeFarmerPlantsLooseSeeds = config.Bind(WorkerRoles.TreeFarmer.Name, "PlantLooseSeeds", true,
            Synced("The tree farmer picks up tree seeds, cones and acorns lying on the ground in its job area near somewhere it would plant a tree itself (see LooseSeedRadius). It plants as many as it can, nearest where they lay first, and returns the rest to the input chest."));
        TreeLooseSeedRadius = config.Bind(WorkerRoles.TreeFarmer.Name, "LooseSeedRadius", 10f,
            Synced("Loose tree seeds are picked up if there is somewhere to plant them within this distance (metres), e.g. a stack dropped on a path next to open ground.", new AcceptableValueRange<float>(1f, 30f)));
        MaxTrees = config.Bind(WorkerRoles.TreeFarmer.Name, "MaxTrees", 40,
            Synced("The tree farmer stops planting once the job area holds this many trees and saplings, wild ones included.", new AcceptableValueRange<int>(1, 500)));
        TreesPerTrip = config.Bind(WorkerRoles.TreeFarmer.Name, "TreesPerTrip", 5,
            Synced("How many of one species the tree farmer plants before moving on to the next.", new AcceptableValueRange<int>(1, 50)));
        TreeBuildingClearance = config.Bind(WorkerRoles.TreeFarmer.Name, "BuildingClearance", 8f,
            Synced("Trees are never planted closer than this (metres) to any building piece.", new AcceptableValueRange<float>(1f, 40f)));
        TreesPerRound = config.Bind(WorkerRoles.Woodcutter.Name, "TreesPerRound", 3,
            Synced("How many standing trees a woodcutter fells per round.", new AcceptableValueRange<int>(1, 20)));
        StumpsPerRound = config.Bind(WorkerRoles.Woodcutter.Name, "StumpsPerRound", 10,
            Synced("How many leftover tree stumps a woodcutter clears per round. 0 leaves stumps alone.", new AcceptableValueRange<int>(0, 50)));

        JobRadius.SettingChanged += (_, _) => WorkerBrain.ApplyJobRadius();

        // A worker's inventory is sized when it loads; resizing a full one in place could leave items outside it.
        ConfigReload.NeedsRestart(InventoryWidth, InventoryHeight);
    }
}
