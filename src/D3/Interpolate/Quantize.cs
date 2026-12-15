// Port of d3-interpolate/src/quantize.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns n uniformly-spaced samples from the specified interpolator: <c>interpolator(i / (n - 1))</c> for i in
    /// [0, n). (With n = 1 the single sample is <c>interpolator(NaN)</c>, as in JS.) A negative n throws JS
    /// RangeError "Invalid array length". (JS <c>d3.quantize(interpolator, n)</c>.)
    /// </summary>
    public static T[] Quantize<T>(Func<double, T> interpolator, int n)
    {
        if (n < 0) throw new ArgumentOutOfRangeException(null, "Invalid array length");
        var samples = new T[n];
        for (var i = 0; i < n; ++i) samples[i] = interpolator((double)i / (n - 1));
        return samples;
    }
}
