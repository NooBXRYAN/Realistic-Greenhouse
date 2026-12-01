using HarmonyLib;
using Realistic_Greenhouse.Cache;
using Realistic_Greenhouse.Math;
using Vintagestory.API.Common;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Realistic_Greenhouse.GreenhousePatch;

[HarmonyPatch(typeof(BlockEntityFarmland))]
public static class FarmlandPatch
{
    [HarmonyPrefix]
    [HarmonyPatch("updateCropDamage")]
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

        double outsideTemperature = api.World.BlockAccessor.GetClimateAt(cropPos).Temperature;
        int sunLight = api.World.BlockAccessor.GetLightLevel(cropPos, EnumLightLevelType.Sunbrightness);
        SunEnergyMath sunEnergyMath = new()
        {
            LightLevel = sunLight,
            OutsideTemperature = outsideTemperature,
            X = room.Location.SizeX,
            Y = room.Location.SizeY,
            Z = room.Location.SizeZ
        };

        float equilibriumTemperature = (float)sunEnergyMath.Newton();
        // Replace outside temperature in ClimateCondition with your thermodynamic equilibrium temp
        conds.Temperature = equilibriumTemperature;

        //Store the corresponding crop +temperature
        FarmlandTempStore.Set(__instance, new()
        {
            EquilibriumTemperature = equilibriumTemperature,
            OutsideTemperatureCelsius = (float)sunEnergyMath.OutsideTemperatureCelsius
        });
    }

    [HarmonyPrefix]
    [HarmonyPatch(nameof(BlockEntityFarmland.OnBlockRemoved))]
    public static void PrefixOnBlockRemoved(BlockEntityFarmland __instance)
    {
        CacheVariable.Api!.Logger.Debug($"Executed OnBlockRemoved");
        FarmlandTempStore.Remove(__instance);
    }

    [HarmonyPrefix]
    [HarmonyPatch(nameof(BlockEntityFarmland.OnBlockUnloaded))]
    public static void PrefixOnBlockUnloaded(BlockEntityFarmland __instance)
    {
        CacheVariable.Api!.Logger.Debug($"Executed OnBlockUnloaded");
        FarmlandTempStore.Remove(__instance);
    }

    [HarmonyPostfix]
    [HarmonyPatch(nameof(BlockEntityFarmland.ToTreeAttributes))]
    public static void PostfixToTreeAttributes(BlockEntityFarmland __instance, ITreeAttribute tree)
    {
        if (FarmlandTempStore.TryGet(__instance, out FarmlandTempData data))
        {
            tree.SetFloat(nameof(FarmlandTempData.EquilibriumTemperature), data.EquilibriumTemperature);
            tree.SetFloat(nameof(FarmlandTempData.OutsideTemperatureCelsius), data.OutsideTemperatureCelsius);
            CacheVariable.Api!.Logger.Debug($"Successfully set tree attributes X: {__instance.Pos.X} Z: {__instance.Pos.Z}");
            CacheVariable.Api!.Logger.Debug($"Value is Eq.Temp: {data.EquilibriumTemperature} Out.Temp: {data.OutsideTemperatureCelsius}");
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(nameof(BlockEntityFarmland.FromTreeAttributes))]
    public static void PostfixFromTreeAttributes(BlockEntityFarmland __instance, ITreeAttribute tree)
    {
        float eqTemp = tree.GetFloat(nameof(FarmlandTempData.EquilibriumTemperature), -1);
        float outTemp = tree.GetFloat(nameof(FarmlandTempData.OutsideTemperatureCelsius), -1);
        if (eqTemp == -1 || outTemp == -1)
        {
            CacheVariable.Api!.Logger.Error($"Unable to restore value");
            return;
        }

        FarmlandTempStore.Set(__instance, new FarmlandTempData
        {
            EquilibriumTemperature = eqTemp,
            OutsideTemperatureCelsius = outTemp
        });
    }
}