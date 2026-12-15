// Port of d3-scale-chromatic/src/sequential-multi/cubehelix.js
namespace D3Net;

internal static class ScaleChromaticCubehelix
{
    // export default interpolateCubehelixLong(cubehelix(300, 0.5, 0.0), cubehelix(-240, 0.5, 1.0));
    internal static readonly Func<double, string> Interpolator =
        D3.InterpolateCubehelixLong(D3.Cubehelix(300, 0.5, 0.0), D3.Cubehelix(-240, 0.5, 1.0));
}

public static partial class D3
{
    /// <summary>Given a number t in the range [0,1], returns the corresponding color from Green’s default Cubehelix represented as an RGB string.</summary>
    public static Func<double, string> InterpolateCubehelixDefault => ScaleChromaticCubehelix.Interpolator;
}
