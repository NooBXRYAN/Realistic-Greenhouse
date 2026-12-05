using Realistic_Greenhouse.Cache;
using System.Collections.Generic;
using Vintagestory.API.Util;

namespace Realistic_Greenhouse.WorldSaving;

internal static class GreenhouseWorldSaving
{
    internal static void OnWorldLoading()
    {
        byte[] dataFromSave = CacheVariable.CoreServerApi.WorldManager.SaveGame.GetData("realistic greenhouse:farmlandTemperatureData");
        if (dataFromSave != null)
            FarmlandTempStore.ImportCache(SerializerUtil.Deserialize<List<FarmlandSaveEntry>>(dataFromSave));
    }

    internal static void OnWorldSaving()
    {
        CacheVariable.CoreServerApi.WorldManager.SaveGame.StoreData("realistic greenhouse:farmlandTemperatureData", SerializerUtil.Serialize(FarmlandTempStore.ExportCache()));
    }
}