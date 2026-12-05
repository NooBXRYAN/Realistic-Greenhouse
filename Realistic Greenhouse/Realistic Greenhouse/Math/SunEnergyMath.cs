using MathNet.Numerics;
using MathNet.Numerics.RootFinding;
using Realistic_Greenhouse.Cache;
using Vintagestory.API.MathTools;

namespace Realistic_Greenhouse.Math;

internal class SunEnergyMath
{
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

    public required Cuboidi Cuboidi
    {
        get;
        set
        {
            field = value;
            X = value.SizeX;
            Y = value.SizeY;
            Z = value.SizeZ;
        }
    }

    /// <summary>
    /// Coordinate X, of Cuboidi
    /// </summary>
    private int X { get; set; }

    /// <summary>
    /// Coordinate Y, of Cuboidi
    /// </summary>
    private int Y { get; set; }

    /// <summary>
    /// Coordinate Z, of Cuboidi
    /// </summary>
    private int Z { get; set; }

    /// <summary>
    /// Light level, required when calculate
    /// </summary>
    public required double LightLevel { private get; set; }

    /// <summary>
    /// Outside Temperature, set the temperature in Celsius, and automatically converted into Kelvin
    /// </summary>
    public double OutsideTemperature
    {
        private get;
        set => field = value + 273.15;
    }
    public double OutsideTemperatureCelsius => OutsideTemperature - 273.15;

    private double SurfA => X * Z;
    private double SunEnergy => ((double)1000 / 32) * LightLevel * SurfA * Shgc;

    private double WallXY => WallEmission * X * Y * SBcon;
    private double WallYZ => WallEmission * Y * Z * SBcon;
    private double IdkWhatIsThis => 0.9 * SBcon * SurfA + WallXY + WallYZ;
    
    private double XZ4_5 => 4.5 * X * Z;
    private double XY0_3 => 0.3 * X * Y;
    private double YZ0_3 => 0.3 * Y * Z;
    private double XYZPointDoubleCombine => XZ4_5 + XY0_3 + YZ0_3;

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
        try
        {
            Root = RobustNewtonRaphson.FindRoot(Ft, Fdt, -50, 500, accuracy: 1e-5, maxIterations: 150) - 273.15;
        }
        catch (NonConvergenceException ex)
        {
            CacheVariable.CoreApi.Logger.Error(ex.Message);
        }

        CacheVariable.SunEnergyMath = this;
        return Root.HasValue ? Root.Value : OutsideTemperatureCelsius;
    }
}