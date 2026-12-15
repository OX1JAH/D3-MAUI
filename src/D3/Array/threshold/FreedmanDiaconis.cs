// Port of d3-array/src/threshold/freedmanDiaconis.js
namespace D3Net;

public static partial class D3
{
    /// <summary>Returns the number of bins according to the Freedman–Diaconis rule; the input values must be numbers.</summary>
    public static double ThresholdFreedmanDiaconis(IEnumerable<double> values, double min, double max)
    {
        var c = Count(values);
        var d = (Quantile(values, 0.75) ?? double.NaN) - (Quantile(values, 0.25) ?? double.NaN);
        return c != 0 && ArrayJs.Truthy(d) ? Math.Ceiling((max - min) / (2 * d * Js.Pow(c, -1.0 / 3))) : 1;
    }
}
