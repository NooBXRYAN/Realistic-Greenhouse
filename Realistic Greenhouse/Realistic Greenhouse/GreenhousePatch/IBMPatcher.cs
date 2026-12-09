using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Vintagestory.API.Common;
using VS_ImmersiveBodyTemperature;

namespace Realistic_Greenhouse.GreenhousePatch;

public static class IBMCompat
{
    public const string IBMModID = "warmweathereffects";
    public const string HarmonyId = "realisticgreenhouse.warmweathereffects";

    public static Harmony? _compatHarmony;
    public static void TryApply(ICoreAPI api)
    {
        if (api?.ModLoader == null || !api.ModLoader.IsModEnabled(IBMModID))
        {
            api?.Logger.Debug("WarmWeatherEffects mod is not enabled, skipping Realistic Body Temperature compatibility patch.");
            return;
        }
        if (_compatHarmony != null)
        {
            api?.Logger.Debug("Realistic Body Temperature compatibility patch has already been applied, skipping.");
            return;
        }
        Type targetType = typeof(VS_ImmersiveBodyTemperature.Modifiers.GreenhouseModifier);
        MethodBase originalMethod = targetType != null
            ? AccessTools.Method(targetType, "TargetMethodName") : null!;
            

        if (originalMethod == null)
        {
            api.Logger.Warning("[Realistic Greenhouse] Enabled mod '{0}' found, but target method was not resolved.", IBMModID);
            return;
        }

        MethodInfo postfixMethod = AccessTools.Method(typeof(IBMCompat), nameof(TargetPostfix));
        _compatHarmony = new Harmony(HarmonyId);
        _compatHarmony.Patch(originalMethod, postfix: new HarmonyMethod(postfixMethod));

        api.Logger.Notification("[Realistic Greenhouse] Applied compatibility patch for '{0}'.", IBMModID);
    }

    public static void Unapply()
    {
        _compatHarmony?.UnpatchAll(HarmonyId);
        _compatHarmony = null;
    }

    private static void TargetPostfix(object __instance)
    {
        
    }
    
}

