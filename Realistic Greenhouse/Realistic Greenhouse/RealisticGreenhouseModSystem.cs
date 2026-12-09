using HarmonyLib;
using Vintagestory.API.Common;
using Vintagestory.API.Server;
using Realistic_Greenhouse.Cache;
using Realistic_Greenhouse.GreenhousePatch;
using Realistic_Greenhouse.WorldSaving;
using ImmersiveBodyTemperaturePatch;

namespace Realistic_Greenhouse;

public partial class RealisticGreenhouseModSystem : ModSystem
{
    private Harmony _harmony = null!;

    public override double ExecuteOrder() => 0.2;

    // Called on server and client
    // Useful for registering block/entity classes on both sides
    public override void Start(ICoreAPI api)
    {
        CacheVariable.CoreApi = api;
        CacheVariable.ModId = Mod.Info.ModID;

        _harmony = new Harmony(CacheVariable.ModId);
        _harmony.PatchAll(typeof(FarmlandPatch).Assembly);

        ModGetter.ModGetter.ApplyModPatches(IBTCompatibility.IBTModID);

        Mod.Logger.Notification("--Realistic GreenHouse Mod Loaded--");
    }

    public override void StartServerSide(ICoreServerAPI api)
    {
        CacheVariable.CoreServerApi = api;

        api.Event.SaveGameLoaded += GreenhouseWorldSaving.OnWorldLoading;
        api.Event.GameWorldSave += GreenhouseWorldSaving.OnWorldSaving;
        
        api.ChatCommands
            .Create("ghinfo")
            .WithDescription("Prints greenhouse thermal/light test info to chat")
            .RequiresPrivilege(Privilege.chat)
            .HandleWith(OnGreenhouseInfoCommand);
    }

    public override void Dispose()
    {
        _harmony.UnpatchAll(Mod.Info.ModID);
        base.Dispose();
    }
}