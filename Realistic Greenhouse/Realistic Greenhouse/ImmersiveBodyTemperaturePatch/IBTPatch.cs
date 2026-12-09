using HarmonyLib;
using Realistic_Greenhouse.Cache;
using Realistic_Greenhouse.GreenhousePatch;
using Realistic_Greenhouse.Math;
using System;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;
using VS_ImmersiveBodyTemperature.Modifiers;

namespace ImmersiveBodyTemperaturePatch;

[HarmonyPatch(typeof(GreenhouseModifier))]
public static class IBTPatch
{
    [HarmonyPostfix]
    [HarmonyPatch("InternalCalculate")]
    public static void InternalCalculatePostfix(GreenhouseModifier __instance)
    {
        ICoreAPI api = CacheVariable.CoreApi;

        var property = AccessTools.Property(typeof(TemperatureModifier), "Temperature");
        Entity entity = (Entity)AccessTools.Property(typeof(TemperatureModifier), "Entity").GetValue(__instance)!;
        BlockPos entityPos = entity.Pos.AsBlockPos.UpCopy();

        Room room = api.ModLoader.GetModSystem<RoomRegistry>().GetRoomForPosition(entityPos);
        if (room == null || room.ExitCount > 0 || room.SkylightCount <= room.NonSkylightCount)
            return;

        double outsideTemperature = RoomAttributesGetter.AverageTemperature(api.World.BlockAccessor, room, entityPos.Y);
        SunEnergyMath sunEnergyMath = new()
        {
            LightLevel = RoomAttributesGetter.AverageSunlight(api.World.BlockAccessor, room, entityPos.Y),
            OutsideTemperature = outsideTemperature,
            Cuboidi = room.Location
        };

        property.SetValue(__instance, Convert.ToSingle(sunEnergyMath.Newton() - sunEnergyMath.OutsideTemperatureCelsius));
    }
}