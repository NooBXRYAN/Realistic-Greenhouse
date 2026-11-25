using HarmonyLib;
using Realistic_Greenhouse.Math;
using System;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.Server;
using Vintagestory.Server;

namespace Realistic_Greenhouse;

public class Realistic_GreenhouseModSystem : ModSystem
{
    private Harmony? _harmony;
    private SunEnergyMath? _mathTest;
    
    // Called on server and client
    // Useful for registering block/entity classes on both sides
    public override void Start(ICoreAPI api)
    {
        Mod.Logger.Notification("Hello from template mod: " + api.Side);
        api.RegisterItemClass($"{Mod.Info.ModID}.lightwand", typeof(Items.ItemLightWand));

        _harmony = new Harmony(Mod.Info.ModID);
        _harmony.PatchAll();
        api.Logger.Notification("--Realistic GreenHouse Mod Loaded--");
    }

    public override void StartServerSide(ICoreServerAPI api)
    {
        Mod.Logger.Notification("Hello from template mod server side: " + Lang.Get("realistic greenhouse:hello"));
        
        _mathTest = new SunEnergyMath();
        double result = _mathTest.Newton();
        Console.WriteLine($"Equilibrium Temperature: {result - 273.15}C");

        api.ChatCommands
            .Create("ghinfo")
            .WithDescription("Prints greenhouse thermal/light test info to chat")
            .RequiresPrivilege(Privilege.chat)
            .HandleWith(OnGreenhouseInfoCommand);

    }

    private TextCommandResult OnGreenhouseInfoCommand(TextCommandCallingArgs args)
    {
        if (_mathTest == null) return TextCommandResult.Error("Math test not initialized.");
        if (args.Caller.Player is not IServerPlayer player)
            return TextCommandResult.Error("Player required.");

        double result = _mathTest.Newton();
        string message = $"Equilibrium Temperature: {result - 273.15}C";
        player.SendMessage(
                GlobalConstants.GeneralChatGroup,
                message,
                EnumChatType.Notification
            );
        return TextCommandResult.Success();
    }

    public override void StartClientSide(ICoreClientAPI api)
    {
        Mod.Logger.Notification("Hello from template mod client side: " + Lang.Get("realistic greenhouse:hello"));
    }

    public override void Dispose()
    {
        _harmony?.UnpatchAll(Mod.Info.ModID);
        base.Dispose();
    }
}