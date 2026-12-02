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
        if (!CacheVariable.FarmlandTempStore.TryGet(__instance, out var data))
        {
            dsc.Replace(Lang.Get("greenhousetempbonus"), Lang.Get("realistic greenhouse:greenhousewaiting"));
            return;
        }

        string original = Lang.Get("greenhousetempbonus");
        string modified = original.Replace("5", System.Math.Round(data.EquilibriumTemperature - data.OutsideTemperatureCelsius, 2).ToString());
        string farmlandPosition = $"Farmland X: {__instance.Pos.X} Z: {__instance.Pos.Z}";
        if (!dsc.ToString().Contains(farmlandPosition))
            dsc.Append(farmlandPosition);

        dsc.Replace(original, modified);
    }
}