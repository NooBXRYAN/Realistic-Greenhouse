using System.Text;
using HarmonyLib;
using Realistic_Greenhouse.Cache;
using Realistic_Greenhouse.Math;
using Vintagestory.API.Config;
using Vintagestory.GameContent;

namespace Realistic_Greenhouse.GreenhousePatch;


[HarmonyPatch(typeof(BlockEntityFarmland), "GetBlockInfo")]
public static class GreenhouseTooltipPatch
{
    [HarmonyPostfix]
    public static void Postfix(StringBuilder dsc)
    {
        double calculatedTemperature = CacheVariable.MathTest.Root.Value - (CacheVariable.MathTest.OutsideTemperature - 273.15);
        string original = Lang.Get("greenhousetempbonus");
        string modified = original.Replace("5", ((int)calculatedTemperature).ToString());


        dsc.Replace(original, modified);
    }
}