using Realistic_Greenhouse.Math;
using Vintagestory.API.Common;

namespace Realistic_Greenhouse.Cache;

public class CacheVariable
{
    public static ICoreAPI? Api;
    public static SunEnergyMath? SunEnergyMath;
    public static FarmlandTempStore FarmlandTempStore { get; set; } = null!;
}