using System.Reflection;
using HarmonyLib;
using Vintagestory.API.Common;
using Realistic_Greenhouse.Cache;
using VS_ImmersiveBodyTemperature.Modifiers;

namespace ImmersiveBodyTemperaturePatch;

public static class IBTCompatibility
{
    public const string IBTModName = "Immersive Body Temperature";
    public const string IBTModID = "warmweathereffects";

    private static readonly string HarmonyId = $"{CacheVariable.ModId}.{IBTModID}";
    private static readonly Harmony _compatHarmony = new(HarmonyId);

    public static void ApplyPatch()
    {
        ICoreAPI api = CacheVariable.CoreApi;
        MethodBase originalMethod = AccessTools.Method(typeof(GreenhouseModifier), "InternalCalculate");
        if (originalMethod == null)
        {
            api.Logger.Warning($"[Realistic Greenhouse] Enabled mod \"{IBTModName}\" found, but target method was not resolved.");
            return;
        }

        _compatHarmony.PatchAll(typeof(IBTPatch).Assembly);
        api.Logger.Notification($"[Realistic Greenhouse] Applied compatibility patch for {IBTModName}");
    }
}