using MathNet.Numerics.RootFinding;
using Vintagestory.GameContent;

namespace Realistic_Greenhouse.Math;

public class SunEnergyMath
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
    
    /// <summary>
    /// Coordinate X, i assume 1
    /// </summary>
    private double X { get; set; } = 1;
    
    /// <summary>
    /// Coordinate Y, I assume 2
    /// </summary>
    private double Y { get; set; } = 2;
    
    /// <summary>
    /// Coordinate Z, I assume 3
    /// </summary>
    private double Z { get; set; } = 3;

    /// <summary>
    /// Light level, I assume 15.7
    /// </summary>
    private double Light { get; set; } = 15.7;
    
    /// <summary>
    /// Room Temperature, I assume 25 Celsius > Convert into Kelvin
    /// </summary>
    private double RoomTemperature { get; set; } = 25 + 273.15;
    
    /// <summary>
    /// Outside Temperature, I assume 16 Celsius > Convert into Kelvin
    /// </summary>
    private double OutsideTemperature { get; set; } = 16 + 273.15;

    private double SurfA => X * Y;
    private double SunEnergy => ((double)1000 / 32) * Light * SurfA * Shgc;

    private double WallXZ => WallEmission * X * Z * SBcon;
    private double WallYZ => WallEmission * Y * Z * SBcon;
    private double IdkWhatIsThis => 0.9 * SBcon * SurfA + WallXZ + WallYZ;
    
    private double XY4_5 => 4.5 * X * Y;
    private double XZ0_3 => 0.3 * X * Z;
    private double YZ0_3 => 0.3 * Y * Z;
    private double XYZPointDoubleCombine => XY4_5 + XZ0_3 + YZ0_3;
    
    private double Fdt(double RoomTemperature)
    {
        return XYZPointDoubleCombine + 4 * IdkWhatIsThis * System.Math.Pow(RoomTemperature, 3);
    }

    private double Ft(double RoomTemperature)
    {
        return XYZPointDoubleCombine *
               (RoomTemperature - OutsideTemperature) +
               IdkWhatIsThis *
               (System.Math.Pow(RoomTemperature, 4) - System.Math.Pow(OutsideTemperature, 4)) -
               SunEnergy;
    }

    public double Newton()
    {
        return RobustNewtonRaphson.FindRoot(Ft, Fdt, -50, 1000, accuracy: 1e-5, maxIterations: 30);
    }
}