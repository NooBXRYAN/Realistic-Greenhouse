using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.Server;

namespace Realistic_Greenhouse;

public partial class RealisticGreenhouseModSystem
{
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
}