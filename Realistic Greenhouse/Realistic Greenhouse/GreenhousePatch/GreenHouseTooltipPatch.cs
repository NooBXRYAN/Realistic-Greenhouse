using System.Text;
using HarmonyLib;
using Vintagestory.API.Config;
using Vintagestory.GameContent;

namespace Realistic_Greenhouse.GreenhousePatch;

[HarmonyPatch(typeof(BlockEntityFarmland), "GetBlockInfo")]
public static class GreenhouseTooltipPatch
{
    [HarmonyPostfix]
    public static void Postfix(StringBuilder dsc)
    {
        string original = Lang.Get("greenhousetempbonus");
        string modified = original.Replace("5", "4");

        dsc.Replace(original, modified);
    }
}