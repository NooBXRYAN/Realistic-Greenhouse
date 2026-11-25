using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HarmonyLib;
using Vintagestory.API.Common;
using Vintagestory.GameContent;
using Vintagestory.API.MathTools;

namespace Realistic_Greenhouse.GreenhousePatch;

//[HarmonyPatch(typeof(BlockEntityFastForwardGrowth), "GetRoomness")]
public static class GreenhouseGetter
{
    //public static int Roomness;

    //[HarmonyPrefix]
    //public static bool Prefix(ref int __result, BlockEntityFastForwardGrowth __instance, ref ModSystemFarming ___msFarming, ref BlockPos ___upPos)
    //{
    //    Room room = ___msFarming.Roomreg?.GetRoomForPosition(___upPos);
    //    if (room == null || room.SkylightCount <= room.NonSkylightCount || room.ExitCount != 0)
    //    {
    //        __result = 0;
    //    }
    //    __result = 1;
    //    Roomness = __result;
    //    return false;
    //}

    public static IEnumerable<Room> GetRooms(RoomRegistry registry, string fieldName = "Room")
    {
        if (registry == null) return Enumerable.Empty<Room>();

        var dict = Traverse.Create(registry).Field(fieldName).GetValue() as System.Collections.IDictionary;
        if (dict == null) return Enumerable.Empty<Room>();

        var uniqueRooms = new HashSet<Room>();
        foreach (var value in dict.Values)
        {
            if (value is Room room)
            {
                uniqueRooms.Add(room);
            }
        }

        return uniqueRooms;
    }
}

