//using HarmonyLib;
//using System;
//using System.Collections.Generic;
//using System.Reflection;
//using System.Reflection.Emit;
//using Vintagestory.API.Common;
//using Vintagestory.GameContent;

//namespace Realistic_Greenhouse.GreenhousePatch;

//[HarmonyPatch(typeof(BlockEntityFastForwardGrowth))]
//public static class GreenhouseTempPatch
//{
//    [HarmonyTranspiler]
//    [HarmonyPatch("Update")]
//    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
//    {
//        var codes = new List<CodeInstruction>(instructions);
//        int replaced = 0;
//        int alreadyPatched = 0;

//        for (int i = 0; i < codes.Count - 3; i++)
//        {
//            bool isTemperatureLoad =
//                codes[i].opcode == OpCodes.Ldfld &&
//                codes[i].operand is FieldInfo loadField &&
//                loadField.Name == "Temperature" &&
//                loadField.DeclaringType == typeof(ClimateCondition);

//            bool isTemperatureValue =
//                codes[i + 1].opcode == OpCodes.Ldc_R4 &&
//                codes[i + 1].operand is float value &&
//                (value == 5f || value == 4f);

//            bool isAdd =
//                codes[i + 2].opcode == OpCodes.Add;

//            bool isTemperatureStore =
//                codes[i + 3].opcode == OpCodes.Stfld &&
//                codes[i + 3].operand is FieldInfo storeField &&
//                storeField.Name == "Temperature" &&
//                storeField.DeclaringType == typeof(ClimateCondition);

//            if (isTemperatureLoad &&
//                isTemperatureValue &&
//                isAdd &&
//                isTemperatureStore)
//            {
//                if ((float)codes[i + 1].operand == 5f)
//                {
//                    codes[i + 1].operand = 4f;
//                    replaced++;
//                }
//                else
//                {
//                    alreadyPatched++;
//                }
//            }
//        }

//        if (replaced + alreadyPatched != 1)
//            throw new Exception($"[RG] Expected exactly 1 temperature modification, " + $"found {replaced + alreadyPatched}.");

//        if (replaced == 1)
//            Console.WriteLine("[RG] Temperature bonus patched: 5 -> 4");
//        else
//            Console.WriteLine("[RG] Temperature bonus was already patched.");
        
//        return codes;
//    }
//}