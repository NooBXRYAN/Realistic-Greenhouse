using HarmonyLib;
using Realistic_Greenhouse.Cache;
using Realistic_Greenhouse.Math;
using System;
using Vintagestory.API.Common;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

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

        //double outsideTemperature = api.World.BlockAccessor.GetClimateAt(cropPos).Temperature;
        //int sunLight = api.World.BlockAccessor.GetLightLevel(cropPos, EnumLightLevelType.Sunbrightness);
        double outsideTemperature = RoomAttributesGetter.AverageTemperature(api, room, cropPos.Y);
        double sunLight = RoomAttributesGetter.AverageSunlight(api, room, cropPos.Y);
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
        //CacheVariable.Api!.Logger.Notification($"[Realistic Greenhouse] Equilibrium Temperature: {equilibriumTemperature} C, Outside Temperature: {sunEnergyMath.OutsideTemperatureCelsius} C, Sunlight: {sunLight}, Room Size: X={sunEnergyMath.X}, Y={sunEnergyMath.Y}, Z={sunEnergyMath.Z}");
        //Store the corresponding crop +temperature
        CacheVariable.FarmlandTempStore.Set(__instance, new()
        {
            EquilibriumTemperature = equilibriumTemperature,
            OutsideTemperatureCelsius = (float)sunEnergyMath.OutsideTemperatureCelsius
        });
    }

    [HarmonyPrefix]
    [HarmonyPatch(nameof(BlockEntityFarmland.OnBlockRemoved))]
    public static void PrefixOnBlockRemoved(BlockEntityFarmland __instance)
    {
        CacheVariable.FarmlandTempStore.Remove(__instance);
    }

    [HarmonyPrefix]
    [HarmonyPatch(nameof(BlockEntityFarmland.OnBlockUnloaded))]
    public static void PrefixOnBlockUnloaded(BlockEntityFarmland __instance)
    {
        CacheVariable.FarmlandTempStore.Remove(__instance);
    }

    [HarmonyPostfix]
    [HarmonyPatch(nameof(BlockEntityFarmland.ToTreeAttributes))]
    public static void PostfixToTreeAttributes(BlockEntityFarmland __instance, ITreeAttribute tree)
    {
        if (CacheVariable.FarmlandTempStore.TryGet(__instance, out FarmlandTempData data))
        {
            tree.SetFloat("EquilibriumTemperature", data.EquilibriumTemperature);
            tree.SetFloat("OutsideTemperatureCelsius", data.OutsideTemperatureCelsius);
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(nameof(BlockEntityFarmland.FromTreeAttributes))]
    public static void PostfixFromTreeAttributes(BlockEntityFarmland __instance, ITreeAttribute tree)
    {
        float? eqTemp = tree.TryGetFloat("EquilibriumTemperature");
        float? outTemp = tree.TryGetFloat("OutsideTemperatureCelsius");
        int counter = 0;
        if (eqTemp == null)
        {
            CacheVariable.Api!.Logger.Error($"Unable to restore value: eqTemp");
            counter += 1;
        }
        if (outTemp == null)
        {
            CacheVariable.Api!.Logger.Error($"Unable to restore value: outTemp");
            counter += 1;
        }
        if (counter > 0)
            return;

        CacheVariable.FarmlandTempStore.Set(__instance, new FarmlandTempData
        {
            EquilibriumTemperature = eqTemp.Value,
            OutsideTemperatureCelsius = outTemp.Value
        });
    }
}