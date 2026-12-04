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
    private readonly Dictionary<BlockPos, FarmlandTempData> _data = new();

    public void Set(BlockEntityFarmland farmland, FarmlandTempData data, bool markDirty = true)
    {
        //if its the same, just return without setting
        if (TryGet(farmland, out var dataFromCache) && dataFromCache == data)
            return;

        _data[farmland.Pos.Copy()] = data;
        if (markDirty)
            farmland.MarkDirty();
    }

    public bool TryGet(BlockEntityFarmland? farmland, out FarmlandTempData data)
    {
        data = new();
        if (farmland == null)
            return false;

        if (_data.TryGetValue(farmland.Pos, out var value))
        {
            data = value;
            return true;
        }

        return false;
    }

    public void Remove(BlockEntityFarmland? farmland)
    {
        if (farmland == null)
            return;

        _data.Remove(farmland.Pos);
    }
}