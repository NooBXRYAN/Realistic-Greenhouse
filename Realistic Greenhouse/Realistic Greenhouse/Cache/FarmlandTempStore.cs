using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;
using ProtoBuf;

namespace Realistic_Greenhouse.Cache;

[ProtoContract]
internal sealed class FarmlandSaveEntry
{
    [ProtoMember(1)]
    internal required int PositionX { get; set; }
    [ProtoMember(2)]
    internal required int PositionY { get; set; }
    [ProtoMember(3)]
    internal required int PositionZ { get; set; }
    [ProtoMember(4)]
    internal required FarmlandTempData Data { get; set; }
}

[ProtoContract]
internal sealed class FarmlandTempData
{
    [ProtoMember(1)]
    internal float EquilibriumTemperature { get; set; }
    [ProtoMember(2)]
    internal float OutsideTemperatureCelsius { get; set; }
}

internal static class FarmlandTempStore
{
    private static readonly ConditionalWeakTable<BlockEntityFarmland, FarmlandTempData> _dataCache = new();
    private static Dictionary<BlockPos, FarmlandTempData> _fromWorldSave = null!;

    internal static void Set(BlockEntityFarmland farmland, FarmlandTempData data, bool markDirty = true)
    {
        _dataCache.AddOrUpdate(farmland, data);
        if (markDirty)
            farmland.MarkDirty();
    }

    internal static bool TryGet(BlockEntityFarmland? farmland, out FarmlandTempData data)
    {
        data = new();
        if (farmland == null)
            return false;

        // Check is the data from WorldSave exists
        if (_fromWorldSave != null && _fromWorldSave.TryGetValue(farmland.Pos, out var dataFromSave))
        {
            data = dataFromSave;
            // Use the new BlockEntityFarmland key from VS and set its associated data from WorldSave
            Set(farmland, data);
            _fromWorldSave.Remove(farmland.Pos);
            return true;
        }

        if (_dataCache.TryGetValue(farmland, out var value))
        {
            data = value;
            return true;
        }

        return false;
    }

    internal static void Remove(BlockEntityFarmland? farmland)
    {
        if (farmland == null)
            return;

        _dataCache.Remove(farmland);
    }

    internal static void ImportCache(List<FarmlandSaveEntry> dataFromSave)
    {
        Dictionary<BlockPos, FarmlandTempData> dict = new();
        foreach (var item in dataFromSave)
        {
            BlockPos pos = new(item.PositionX, item.PositionY, item.PositionZ);
            dict[pos] = item.Data;
        }

        _fromWorldSave = dict;
    }

    internal static List<FarmlandSaveEntry> ExportCache()
    {
        List<FarmlandSaveEntry> exported = new();
        foreach (var item in _dataCache)
        {
            BlockPos pos = item.Key.Pos.Copy();
            FarmlandSaveEntry entry = new()
            {
                PositionX = pos.X,
                PositionY = pos.Y,
                PositionZ = pos.Z,
                Data = item.Value
            };
            exported.Add(entry);
        }

        return exported;
    }
}