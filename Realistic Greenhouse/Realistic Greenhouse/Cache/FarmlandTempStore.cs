using System.Runtime.CompilerServices;
using Vintagestory.GameContent;

namespace Realistic_Greenhouse.Cache;

public sealed class FarmlandTempData
{
    public float EquilibriumTemperature { get; set; }
    public float OutsideTemperatureCelsius { get; set; }
}

public static class FarmlandTempStore
{
    private static readonly ConditionalWeakTable<BlockEntityFarmland, FarmlandTempData> Data = new();

    public static void Set(BlockEntityFarmland farmland, FarmlandTempData data)
    {
        if (farmland == null)
        {
            CacheVariable.Api!.Logger.Error($"Original farmland data is null when setting into CachedData");
            CacheVariable.Api!.Logger.Error($"Instance data: {farmland}");
            return;
        }
        CacheVariable.Api!.Logger.Debug($"Successfully Set farmland data X: {farmland.Pos.X} Z: {farmland.Pos.Z}");
        Data.AddOrUpdate(farmland, data);
    }

    public static bool TryGet(BlockEntityFarmland farmland, out FarmlandTempData data)
    {
        data = new();
        if (farmland == null)
        {
            CacheVariable.Api!.Logger.Error("Original farmland is null");
            return false;
        }

        if (Data.TryGetValue(farmland, out FarmlandTempData? value))
        {
            data = value;
            return true;
        }

        CacheVariable.Api!.Logger.Error($"Unable to find corresponding farmland data: X: {farmland.Pos.X} Z: {farmland.Pos.Z}");
        return false;
    }

    public static void Remove(BlockEntityFarmland farmland)
    {
        if (farmland == null)
            return;

        Data.Remove(farmland);
    }
}