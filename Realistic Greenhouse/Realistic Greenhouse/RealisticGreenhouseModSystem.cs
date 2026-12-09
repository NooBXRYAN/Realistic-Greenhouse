using HarmonyLib;
using Realistic_Greenhouse.Cache;
using Realistic_Greenhouse.GreenhousePatch;
using Realistic_Greenhouse.WorldSaving;
using Vintagestory.API.Common;
using Vintagestory.API.Server;

namespace Realistic_Greenhouse;

public partial class RealisticGreenhouseModSystem : ModSystem
{
    private Harmony? _harmony;
    
    // Called on server and client
    // Useful for registering block/entity classes on both sides
    public override void Start(ICoreAPI api)
    {
        CacheVariable.CoreApi = api;

        _harmony = new Harmony(Mod.Info.ModID);
        _harmony.PatchAll();
        
        Mod.Logger.Notification("--Realistic GreenHouse Mod Loaded--");
    }

    public override void StartServerSide(ICoreServerAPI api)
    {
        base.StartServerSide(api);
        IBMCompat.TryApply(api);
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
        _harmony?.UnpatchAll(Mod.Info.ModID);
        IBMCompat.Unapply();
        base.Dispose();
    }
}