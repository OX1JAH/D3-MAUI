// Port of d3-array/src/threshold/scott.js
namespace D3Net;

public static partial class D3
{
    /// <summary>Returns the number of bins according to Scott’s normal reference rule; the input values must be numbers.</summary>
    public static double ThresholdScott(IEnumerable<double> values, double min, double max)
    {
        var c = Count(values);
        var d = Deviation(values);
        return c != 0 && d is { } dd && ArrayJs.Truthy(dd) ? Math.Ceiling((max - min) * Js.Cbrt(c) / (3.49 * dd)) : 1;
    }
}
