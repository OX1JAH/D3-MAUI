// Port of d3-force/src/lcg.js
namespace D3Net;

internal static class ForceLcg
{
    // https://en.wikipedia.org/wiki/Linear_congruential_generator#Parameters_in_common_use
    private const double a = 1664525;
    private const double c = 1013904223;
    private const double m = 4294967296; // 2^32

    /// <summary>A new LCG returning numbers in [0, 1); a * s + c is below 2^53, so double arithmetic is exact as in JS.</summary>
    public static Func<double> Create()
    {
        double s = 1;
        return () => (s = (a * s + c) % m) / m;
    }
}
