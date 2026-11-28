using HarmonyLib;
using Realistic_Greenhouse.Math;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace Realistic_Greenhouse.GreenhousePatch;

[HarmonyPatch(typeof(BlockEntityFarmland), "updateCropDamage")]
public static class FarmlandUpdateCropDamagePatch
{
    [HarmonyPrefix]
    public static void PrefixUpdateCropDamage(BlockEntityFarmland __instance, ClimateCondition conds)
    {
        if (conds == null || __instance.Api == null || __instance.Api.Side != EnumAppSide.Server)
            return;
        
        ICoreAPI api = __instance.Api;
        BlockPos cropPos = Traverse.Create(__instance).Field("upPos").GetValue<BlockPos>() ?? __instance.Pos.UpCopy();

        var roomRegistry = api.ModLoader.GetModSystem<RoomRegistry>();
        Room room = roomRegistry?.GetRoomForPosition(cropPos)!;

        if (room == null || room.ExitCount > 0 || room.SkylightCount <= room.NonSkylightCount)
            return;

        //var modSystem = api.ModLoader.GetModSystem<RealisticGreenhouseModSystem>();
        //GreenhouseThermalState state = modSystem?.ThermalCache.GetOrUpdate(api, room, cropPos);
        //if (state == null)
        //    return;

        double conditionOutsideTemperature = api.World.BlockAccessor.GetClimateAt(cropPos).Temperature;
        int sunLight = api.World.BlockAccessor.GetLightLevel(cropPos, EnumLightLevelType.Sunbrightness);
        SunEnergyMath sunEnergyMath = new()
        {
            Api = api,
            BlockPosition = cropPos,
            LightLevel = sunLight,
            OutsideTemperature = conditionOutsideTemperature
        };

        double equilibriumTemperature = sunEnergyMath.Newton();

        // Replace outside temperature in ClimateCondition with your thermodynamic equilibrium temp
        conds.Temperature = (float)equilibriumTemperature;
    }
}