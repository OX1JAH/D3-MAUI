// Port of d3-random/src/weibull.js
namespace D3Net;

/// <summary>The <c>d3.randomWeibull</c> factory bound to a random source.</summary>
public sealed class RandomWeibullFactory
{
    private readonly Func<double> source;

    internal RandomWeibullFactory(Func<double> source)
    {
        this.source = source;
    }

    /// <summary>
    /// randomWeibull(k[, a[, b]]): numbers with a generalized extreme value distribution: Weibull if k &gt; 0,
    /// Gumbel if k = 0, Fréchet if k &lt; 0; a is the location (default 0) and b the scale (default 1).
    /// </summary>
    public Func<double> Invoke(double k, double? a = null, double? b = null)
    {
        var source = this.source;
        Func<double, double> outerFunc;
        if (k == 0)
        {
            outerFunc = x => -Js.Log(x);
        }
        else
        {
            k = 1 / k;
            outerFunc = x => Js.Pow(x, k);
        }
        var aV = a ?? 0;
        var bV = b ?? 1;
        return () => aV + bV * outerFunc(-Js.Log1p(-source()));
    }

    /// <summary>Returns a randomWeibull factory that uses the specified random source instead of the default.</summary>
    public RandomWeibullFactory Source(Func<double> source) => new(source);
}

internal static class RandomWeibullDefault
{
    internal static readonly RandomWeibullFactory Value = new(RandomDefaultSource.Value);
}

public static partial class D3
{
    /// <summary>
    /// d3.randomWeibull(k[, a[, b]]): <c>Invoke(k, a, b)</c> returns a function generating numbers with a
    /// generalized extreme value distribution; <c>.Source(random)</c> changes the source.
    /// </summary>
    public static RandomWeibullFactory RandomWeibull => RandomWeibullDefault.Value;
}
