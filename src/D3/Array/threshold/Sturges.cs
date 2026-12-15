// Port of d3-array/src/threshold/sturges.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns the number of bins according to Sturges’ formula; the input values must be numbers. min and max are
    /// ignored (they exist so that the signature matches the other threshold generators, as in JS).
    /// </summary>
    public static double ThresholdSturges(IEnumerable<double> values, double min = double.NaN, double max = double.NaN)
    {
        return Js.Max(1, Math.Ceiling(Js.Log(Count(values)) / 0.6931471805599453 /* Math.LN2 */) + 1);
    }
}
