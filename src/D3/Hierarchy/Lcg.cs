// Port of d3-hierarchy/src/lcg.js
namespace D3Net;

/// <summary>d3-hierarchy's deterministic linear congruential generator (used by pack for shuffling).</summary>
internal static class HierarchyLcg
{
    // https://en.wikipedia.org/wiki/Linear_congruential_generator#Parameters_in_common_use
    private const double a = 1664525;
    private const double c = 1013904223;
    private const double m = 4294967296; // 2^32

    public static Func<double> Create()
    {
        double s = 1;
        // a * s + c < 2^53, so the double arithmetic is exact, as in JS.
        return () => (s = (a * s + c) % m) / m;
    }
}
