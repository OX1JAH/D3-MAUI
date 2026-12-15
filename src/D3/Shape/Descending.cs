// Port of d3-shape/src/descending.js
namespace D3Net;

/// <summary>Internal helpers of d3-shape/src/descending.js.</summary>
internal static class ShapeDescending
{
    // export default function(a, b) { return b < a ? -1 : b > a ? 1 : b >= a ? 0 : NaN; }
    internal static double Descending(double a, double b) => b < a ? -1 : b > a ? 1 : b >= a ? 0 : double.NaN;

    /// <summary>The single shared delegate instance (so that <c>pie.sortValues() === descending</c> style identity holds).</summary>
    internal static readonly Func<double, double, double> Instance = Descending;
}
