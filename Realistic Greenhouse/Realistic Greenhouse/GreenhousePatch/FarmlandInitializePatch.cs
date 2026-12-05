using HarmonyLib;
using Vintagestory.API.Common;
using Vintagestory.GameContent;
using Vintagestory.API.MathTools;
using Realistic_Greenhouse.Cache;
using Realistic_Greenhouse.Math;

namespace Realistic_Greenhouse.GreenhousePatch;

[HarmonyPatch(typeof(BlockEntityFarmland))]
public static class FarmlandInitializePatch
{
    [HarmonyPostfix]
    [HarmonyPatch(nameof(BlockEntityFarmland.Initialize))]
    public static void PostfixInitialize(BlockEntityFarmland __instance)
    {
        ICoreAPI api = __instance.Api;
        if (__instance == null || api == null || api.Side != EnumAppSide.Server)
            return;

        // If value exists, no need calculate temperature
        if (FarmlandTempStore.TryGet(__instance, out _))
            return;

        BlockPos cropPos = Traverse.Create(__instance).Field("upPos").GetValue<BlockPos>() ?? __instance.Pos.UpCopy();
        Room? room = api.ModLoader.GetModSystem<RoomRegistry>()?.GetRoomForPosition(cropPos);
        if (room == null || room.ExitCount > 0 || room.SkylightCount <= room.NonSkylightCount)
            return;

        double outTemp = RoomAttributesGetter.AverageSunlight(api.World.BlockAccessor, room, cropPos.Y);
        SunEnergyMath sunEnergyMath = new()
        {
            LightLevel = RoomAttributesGetter.AverageTemperature(api.World.BlockAccessor, room, cropPos.Y),
            OutsideTemperature = outTemp,
            Cuboidi = room.Location
        };

        FarmlandTempStore.Set(__instance, new FarmlandTempData
        {
            EquilibriumTemperature = (float)sunEnergyMath.Newton(),
            OutsideTemperatureCelsius = (float)outTemp
        });

        __instance.MarkDirty(true);
    }
}