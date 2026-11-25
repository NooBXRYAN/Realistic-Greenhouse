using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using Vintagestory.API.Common;
using Vintagestory.GameContent;

namespace Realistic_Greenhouse.patches;

[HarmonyPatch(typeof(BlockEntityFastForwardGrowth))]
public static class GreenhouseTempPatch
{
    [HarmonyPatch("Update")]
    [HarmonyTranspiler]
    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        List<CodeInstruction> list = instructions.ToList();
        var tempField = AccessTools.Field(typeof(ClimateCondition), "Temperature");
        bool modified = false;

        for (int i = 0; i < list.Count - 4; i++)
        {
            // Look for instructions loading ClimateCondition.Temperature followed immediately by the 5f constant and an add instruction
            if (list[i].opcode == OpCodes.Ldfld &&
                (list[i].operand as FieldInfo) == tempField &&
                list[i + 1].opcode == OpCodes.Ldc_R4 &&
                (float)list[i + 1].operand == 5f &&
                list[i + 2].opcode == OpCodes.Add &&
                list[i + 3].opcode == OpCodes.Stfld)
            {
                // Surgically change the 5f constant operand to 4f
                list[i + 1].operand = 4f;
                modified = true;
                break;
            }
        }

        //if (!modified)
        //{
        //    throw new System.Exception("RealisticGreenhouse: Failed to find ClimateCondition.Temperature + 5f sequence in Update().");
        //}

        return list;
    }
}