using Realistic_Greenhouse.Math;
using Vintagestory.API.Common;
using Vintagestory.API.Server;

namespace Realistic_Greenhouse.Cache;

internal static class CacheVariable
{
    public static string ModId { get; set; } = string.Empty;
    internal static ICoreAPI CoreApi { get; set; } = null!;
    internal static ICoreServerAPI CoreServerApi { get; set; } = null!;
    internal static SunEnergyMath? SunEnergyMath { get; set; }
}