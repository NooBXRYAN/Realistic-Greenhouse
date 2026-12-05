using HarmonyLib;
using Realistic_Greenhouse.Cache;
using Realistic_Greenhouse.Math;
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

        double outsideTemperature = RoomAttributesGetter.AverageTemperature(api.World.BlockAccessor, room, cropPos.Y);
        double sunLight = RoomAttributesGetter.AverageSunlight(api.World.BlockAccessor, room, cropPos.Y);
        SunEnergyMath sunEnergyMath = new()
        {
            LightLevel = sunLight,
            OutsideTemperature = outsideTemperature,
            Cuboidi = room.Location
        };

        float equilibriumTemperature = (float)sunEnergyMath.Newton();
        conds.Temperature = equilibriumTemperature;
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
        FarmlandTempStore.Remove(__instance);
    }

    [HarmonyPrefix]
    [HarmonyPatch(nameof(BlockEntityFarmland.OnBlockUnloaded))]
    public static void PrefixOnBlockUnloaded(BlockEntityFarmland __instance)
    {
        FarmlandTempStore.Remove(__instance);
    }

    // For Client Tooltip syncing
    [HarmonyPostfix]
    [HarmonyPatch(nameof(BlockEntityFarmland.ToTreeAttributes))]
    public static void PostfixToTreeAttributes(BlockEntityFarmland __instance, ITreeAttribute tree)
    {
        if (FarmlandTempStore.TryGet(__instance, out FarmlandTempData data))
        {
            tree.SetFloat("realistic greenhouse:EquilibriumTemperature", data.EquilibriumTemperature);
            tree.SetFloat("realistic greenhouse:OutsideTemperatureCelsius", data.OutsideTemperatureCelsius);
        }
    }

    // For Client Tooltip syncing
    [HarmonyPostfix]
    [HarmonyPatch(nameof(BlockEntityFarmland.FromTreeAttributes))]
    public static void PostfixFromTreeAttributes(BlockEntityFarmland __instance, ITreeAttribute tree)
    {
        float? eqTemp = tree.TryGetFloat("realistic greenhouse:EquilibriumTemperature");
        float? outTemp = tree.TryGetFloat("realistic greenhouse:OutsideTemperatureCelsius");
        if (eqTemp == null || outTemp == null)
            return;

        FarmlandTempStore.Set(__instance, new FarmlandTempData
        {
            EquilibriumTemperature = eqTemp!.Value,
            OutsideTemperatureCelsius = outTemp!.Value
        });
    }
}