using System.ComponentModel.Design.Serialization;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.Server;

namespace Realistic_Greenhouse;

public partial class RealisticGreenhouseModSystem
{
    private TextCommandResult OnGreenhouseInfoCommand(TextCommandCallingArgs args)
    {
        if (_mathTest == null)
            return TextCommandResult.Error("Math test not initialized.");

        if (args.Caller.Player is not IServerPlayer player)
            return TextCommandResult.Error("Player required.");

        string message = "";
        if (_mathTest.Root == null)
            message += "Root is null\n";

        message += $"Equilibrium Temperature: {_mathTest.Root} C\n";
        message += $"Room values: X={_mathTest.X}, Y={_mathTest.Y}, Z={_mathTest.Z}";
        player.SendMessage(
            GlobalConstants.GeneralChatGroup,
            message,
            EnumChatType.Notification
        );

        return TextCommandResult.Success();
    }
}