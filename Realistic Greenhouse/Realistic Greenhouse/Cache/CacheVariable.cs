using Realistic_Greenhouse.Math;
using System;
using System.Collections.Generic;
using System.Text;
using Vintagestory.API;
using Vintagestory.API.Common;

namespace Realistic_Greenhouse.Cache;

public class CacheVariable
{
    public static ICoreAPI? Api { get; set; }
    public static int CacheTemperature;
    public static SunEnergyMath? MathTest;
    public static string? RoomValues;
}

