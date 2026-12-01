using System.Text;
using HarmonyLib;
using Realistic_Greenhouse.Cache;
using Vintagestory.API.Config;
using Vintagestory.GameContent;

namespace Realistic_Greenhouse.GreenhousePatch;

[HarmonyPatch(typeof(BlockEntityFarmland))]
public static class FarmlandTooltipPatch
{
    [HarmonyPostfix]
    [HarmonyPatch(nameof(BlockEntityFarmland.GetBlockInfo))]
    public static void PostfixGetBlockInfo(BlockEntityFarmland __instance, StringBuilder dsc)
    {
        if (!FarmlandTempStore.TryGet(__instance, out var data))
        {
            dsc.Replace(Lang.Get("greenhousetempbonus"), "No value from greenhouse");
            return;
        }

        string original = Lang.Get("greenhousetempbonus");
        string modified = original.Replace("5", (data.EquilibriumTemperature - data.OutsideTemperatureCelsius).ToString());
        string farmlandPosition = $"Farmland X: {__instance.Pos.X} Z: {__instance.Pos.Z}";
        dsc.Append(farmlandPosition);
        dsc.Replace(original, modified);
        __instance.MarkDirty();
    }
}