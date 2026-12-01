using System.ComponentModel.Design.Serialization;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.Server;
using Realistic_Greenhouse.Cache;

namespace Realistic_Greenhouse;

public partial class RealisticGreenhouseModSystem
{
    private TextCommandResult OnGreenhouseInfoCommand(TextCommandCallingArgs args)
    {

        if (CacheVariable.MathTest == null)
            return TextCommandResult.Error("Math test not initialized.");

        if (args.Caller.Player is not IServerPlayer player)
            return TextCommandResult.Error("Player required.");

        string message = "";
        if (CacheVariable.MathTest.Root == null)
            message += "Root is null\n";

        message += $"Equilibrium Temperature: {CacheVariable.MathTest.Root} C\n";
        message += $"Room values: X={CacheVariable.MathTest.X}, Y={CacheVariable.MathTest.Y}, Z={CacheVariable.MathTest.Z}";
        player.SendMessage(
            GlobalConstants.GeneralChatGroup,
            message,
            EnumChatType.Notification
        );

        return TextCommandResult.Success();
    }
}