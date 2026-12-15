// Port of d3-random/src/cauchy.js
namespace D3Net;

/// <summary>The <c>d3.randomCauchy</c> factory bound to a random source.</summary>
public sealed class RandomCauchyFactory
{
    private readonly Func<double> source;

    internal RandomCauchyFactory(Func<double> source)
    {
        this.source = source;
    }

    /// <summary>randomCauchy(a, b): numbers with a Cauchy distribution with location a (default 0) and scale b (default 1).</summary>
    public Func<double> Invoke(double? a = null, double? b = null)
    {
        var source = this.source;
        var aV = a ?? 0;
        var bV = b ?? 1;
        return () => aV + bV * Js.Tan(Math.PI * source());
    }

    /// <summary>Returns a randomCauchy factory that uses the specified random source instead of the default.</summary>
    public RandomCauchyFactory Source(Func<double> source) => new(source);
}

internal static class RandomCauchyDefault
{
    internal static readonly RandomCauchyFactory Value = new(RandomDefaultSource.Value);
}

public static partial class D3
{
    /// <summary>
    /// d3.randomCauchy([a][, b]): <c>Invoke(a, b)</c> returns a function generating numbers with a Cauchy
    /// distribution; <c>.Source(random)</c> changes the source.
    /// </summary>
    public static RandomCauchyFactory RandomCauchy => RandomCauchyDefault.Value;
}
