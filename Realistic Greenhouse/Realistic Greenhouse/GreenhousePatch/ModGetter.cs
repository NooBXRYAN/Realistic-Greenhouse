using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using Vintagestory.API.Common;

namespace Realistic_Greenhouse.GreenhousePatch;

public static class ModGetter
{
    public static bool IsModEnabled(ICoreAPI api, string modId)
    {
        if (api?.ModLoader != null && !api!.ModLoader.IsModEnabled(modId))
        {
            api.Logger.Debug($"{modId} mod is enabled, proceeding with {modId} check.");
            return true;
        }
        return false;
    }

    public static void ApplyModPatches(ICoreAPI api, string modId)
    {
        if (IsModEnabled(api, modId))
        {
            switch (modId)
            {
                case IBMCompat.IBMModID:
                    api.Logger.Notification($"[Realistic Greenhouse] No compatibility patch found for mod 'IBM'.");
                    IBMCompat.TryApply(api);
                    break;
            }
        }
    }
}

