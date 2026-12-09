using Vintagestory.API.Common;
using Realistic_Greenhouse.Cache;
using ImmersiveBodyTemperaturePatch;

namespace Realistic_Greenhouse.ModGetter;

public static class ModGetter
{
    public static void ApplyModPatches(string modId)
    {
        ICoreAPI api = CacheVariable.CoreApi;
        if (api.ModLoader != null && api.ModLoader.IsModEnabled(modId))
            IBTCompatibility.ApplyPatch();
    }
}