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
        if (__instance == null || __instance.Api == null || __instance.Api.Side != EnumAppSide.Server)
            return;
        
        ICoreAPI api = __instance.Api;
        if (CacheVariable.FarmlandTempStore.TryGet(__instance, out _))
            return;

        BlockPos cropPos = Traverse.Create(__instance).Field("upPos").GetValue<BlockPos>() ?? __instance.Pos.UpCopy();
        Room? room = api.ModLoader.GetModSystem<RoomRegistry>()?.GetRoomForPosition(cropPos);
        if (room == null || room.ExitCount > 0 || room.SkylightCount <= room.NonSkylightCount)
            return;

        if (CacheVariable.FarmlandTempStore.TryGet(__instance, out _))
            return;

        double outTemp = RoomAttributesGetter.AverageSunlight(api, room, cropPos.Y);
        SunEnergyMath sunEnergyMath = new()
        {
            LightLevel = RoomAttributesGetter.AverageTemperature(api, room, cropPos.Y),
            OutsideTemperature = outTemp,
            X = room.Location.SizeX,
            Y = room.Location.SizeY,
            Z = room.Location.SizeZ
        };
        
        double equilibriumTemperature = sunEnergyMath.Newton();
        CacheVariable.FarmlandTempStore.Set(__instance, new FarmlandTempData
        {
            EquilibriumTemperature = (float)equilibriumTemperature,
            OutsideTemperatureCelsius = (float)outTemp
        });

        __instance.MarkDirty(true);
    }
}