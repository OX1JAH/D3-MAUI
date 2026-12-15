// Port of d3-contour/src/array.js
namespace D3Net;

internal static class ContourArray
{
    /// <summary><c>Array.prototype.slice</c> with no arguments: a shallow copy.</summary>
    public static double[] Slice(IEnumerable<double> array) => array.ToArray();
}
