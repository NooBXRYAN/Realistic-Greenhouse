using Vintagestory.API.Common;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace Realistic_Greenhouse.GreenhousePatch;

public static class RoomAttributesGetter
{
    public static double AverageSunlight(ICoreAPI api, Room room, int dimension, int step = 1)
    {
        //if (room == null || room.ExitCount > 0 || room.SkylightCount <= room.NonSkylightCount)
        //{
        //    return 0.0;
        //}
        step = System.Math.Max(1, step);
        int x1 = room.Location.X1;
        int x2 = room.Location.X2;
        int z1 = room.Location.Z1;
        int z2 = room.Location.Z2;
        int y = room.Location.Y2;

        double sumLight = 0.0;
        int sampleCount = 0;
        
        BlockPos cursor = new(dimension);
        IBlockAccessor blockAccessor = api.World.BlockAccessor;
        for (int x = x1; x <= x2; x += step)
        {
            for (int z = z1; z <= z2; z += step)
            {
                cursor.Set(x, y, z);
                if (blockAccessor.GetBlock(cursor).SideSolid[BlockFacing.UP.Index])
                {
                    cursor.Set(x, System.Math.Max(room.Location.Y1, y - 1), z);
                }
                int sunlight = blockAccessor.GetLightLevel(cursor, EnumLightLevelType.OnlySunLight);
                sumLight += sunlight;
                sampleCount++;
            }
        }
        if (sampleCount == 0)
        {
            return 0.0;
        }
        return sumLight / sampleCount;
    }

    public static double AverageTemperature(ICoreAPI api, Room room,int dimension, int step = 1)
    {
        step = System.Math.Max(1, step);
        int x1 = room.Location.X1;
        int x2 = room.Location.X2;
        int z1 = room.Location.Z1;
        int z2 = room.Location.Z2;
        int y = room.Location.Y2;
        double sumTemperature = 0.0;
        int sampleCount = 0;
        BlockPos cursor = new(dimension);
        IBlockAccessor blockAccessor = api.World.BlockAccessor;
        for (int x = x1; x <= x2; x += step)
        {
            for (int z = z1; z <= z2; z += step)
            {
                cursor.Set(x, y, z);
                if (blockAccessor.GetBlock(cursor).SideSolid[BlockFacing.UP.Index])
                {
                    cursor.Set(x, System.Math.Max(room.Location.Y1, y - 1), z);
                }
                double temperature = blockAccessor.GetClimateAt(cursor).Temperature;
                sumTemperature += temperature;
                sampleCount++;
            }
        }
        if (sampleCount == 0)
        {
            return 0.0;
        }
        return sumTemperature / sampleCount;
    }
}
