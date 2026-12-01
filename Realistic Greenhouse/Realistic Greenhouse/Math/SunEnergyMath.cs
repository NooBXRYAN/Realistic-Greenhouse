using MathNet.Numerics;
using MathNet.Numerics.RootFinding;
using Realistic_Greenhouse.Cache;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;

namespace Realistic_Greenhouse.Math;

public class SunEnergyMath
{
    public required ICoreAPI Api { private get; set; }

    /// <summary>
    /// Constant SHGC = 0.8
    /// </summary>
    private const double Shgc = 0.8;
    
    /// <summary>
    /// Constant SBcon = 5.67 x 10(-8)
    /// </summary>
    private const double SBcon = 5.67e-8;
    
    /// <summary>
    /// Constant WallEmission = 1.7
    /// </summary>
    private const double WallEmission = 1.7;

    /// <summary>
    /// BlockPos for the calculate block
    /// </summary>
    public required BlockPos BlockPosition
    {
        get;
        set
        {
            field = value;
            X = value.X;
            Y = value.Y;
            Z = value.Z;
        }
    }

    /// <summary>
    /// Coordinate X, of BlockPosition
    /// </summary>
    public int X { get; set; }

    /// <summary>
    /// Coordinate Y, of BlockPosition
    /// </summary>
    public int Y { get; set; }

    /// <summary>
    /// Coordinate Z, of BlockPosition
    /// </summary>
    public int Z { get; set; }

    /// <summary>
    /// Light level, I assume 15.7
    /// </summary>
    public required int LightLevel { private get; set; }

    /// <summary>
    /// Room Temperature, set the temperature in Celsius, and automatically converted into Kelvin
    /// </summary>
    //public double RoomTemperature
    //{
    //    private get;
    //    set => field = value + 273.15;
    //}

    /// <summary>
    /// Outside Temperature, set the temperature in Celsius, and automatically converted into Kelvin
    /// </summary>
    public double OutsideTemperature
    {
        get;
        set => field = value + 273.15;
    }

    private double SurfA => X * Y;
    private double SunEnergy => ((double)1000 / 32) * LightLevel * SurfA * Shgc;

    private double WallXZ => WallEmission * X * Z * SBcon;
    private double WallYZ => WallEmission * Y * Z * SBcon;
    private double IdkWhatIsThis => 0.9 * SBcon * SurfA + WallXZ + WallYZ;
    
    private double XY4_5 => 4.5 * X * Y;
    private double XZ0_3 => 0.3 * X * Z;
    private double YZ0_3 => 0.3 * Y * Z;
    private double XYZPointDoubleCombine => XY4_5 + XZ0_3 + YZ0_3;

    public double? Root { get; private set; }
    
    private double Fdt(double roomTemperature) => XYZPointDoubleCombine + 4 * IdkWhatIsThis * System.Math.Pow(roomTemperature, 3);

    private double Ft(double roomTemperature) =>
        XYZPointDoubleCombine *
        (roomTemperature - OutsideTemperature) +
        IdkWhatIsThis *
        (System.Math.Pow(roomTemperature, 4) - System.Math.Pow(OutsideTemperature, 4)) -
        SunEnergy;

    public double Newton()
    {
        Api.Logger.Debug($"FindRoot Value: LightLevel: {LightLevel}, OutsideTemperature: {OutsideTemperature}K");
        try
        {
            Root = RobustNewtonRaphson.FindRoot(Ft, Fdt, -50, 500, accuracy: 1e-5, maxIterations: 150) - 273.15;
        }
        catch (NonConvergenceException ex)
        {
            Api.Logger.Error(ex.Message);
        }

        Api.Logger.Debug($"FindRoot Executed, Root: {Root}");
        CacheVariable.MathTest = this;
        if (Root != null)
            return (double)Root;

        return OutsideTemperature - 273.15;
    }
}