using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.Server;
using Realistic_Greenhouse.Cache;
using Realistic_Greenhouse.Math;
using System.Text;

namespace Realistic_Greenhouse;

public partial class RealisticGreenhouseModSystem
{
    private TextCommandResult OnGreenhouseInfoCommand(TextCommandCallingArgs args)
    {
        SunEnergyMath? sunEnergyMath = CacheVariable.SunEnergyMath;

        if (sunEnergyMath == null)
            return TextCommandResult.Error("No any math calculations has been initialized.");

        if (args.Caller.Player is not IServerPlayer player)
            return TextCommandResult.Error("Player required.");

        StringBuilder message = new();
        if (sunEnergyMath.Root == null)
            message.Append("Root is null");

        message.Append($"Equilibrium Temperature from last calculation: {sunEnergyMath.Root} C");
        message.Append($"Room values: X={sunEnergyMath.X}, Y={sunEnergyMath.Y}, Z={sunEnergyMath.Z}");
        player.SendMessage(
            GlobalConstants.GeneralChatGroup,
            message.ToString(),
            EnumChatType.Notification
        );

        return TextCommandResult.Success();
    }
}