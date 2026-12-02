using System.Collections.Generic;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace Realistic_Greenhouse.Cache;

public sealed class FarmlandTempData
{
    public float EquilibriumTemperature { get; set; }
    public float OutsideTemperatureCelsius { get; set; }
}

public class FarmlandTempStore
{
    private readonly Dictionary<BlockPos, FarmlandTempData> Data = new();

    public void Set(BlockEntityFarmland farmland, FarmlandTempData data, bool markDirty = true)
    {
        //if its the same, just return without setting
        if (TryGet(farmland, out FarmlandTempData dataFromCache) && dataFromCache == data)
            return;

        Data[farmland.Pos.Copy()] = data;
        if (markDirty)
            farmland.MarkDirty();
    }

    public bool TryGet(BlockEntityFarmland farmland, out FarmlandTempData data)
    {
        data = new();
        if (farmland == null)
            return false;

        if (Data.TryGetValue(farmland.Pos, out FarmlandTempData? value))
        {
            data = value;
            return true;
        }

        return false;
    }

    public void Remove(BlockEntityFarmland farmland)
    {
        if (farmland == null)
            return;

        Data.Remove(farmland.Pos);
    }
}