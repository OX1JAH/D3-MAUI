// Port of d3-random/src/exponential.js
namespace D3Net;

/// <summary>The <c>d3.randomExponential</c> factory bound to a random source.</summary>
public sealed class RandomExponentialFactory
{
    private readonly Func<double> source;

    internal RandomExponentialFactory(Func<double> source)
    {
        this.source = source;
    }

    /// <summary>randomExponential(lambda): numbers with an exponential distribution with rate lambda (mean 1 / lambda).</summary>
    public Func<double> Invoke(double lambda)
    {
        var source = this.source;
        return () => -Js.Log1p(-source()) / lambda;
    }

    /// <summary>Returns a randomExponential factory that uses the specified random source instead of the default.</summary>
    public RandomExponentialFactory Source(Func<double> source) => new(source);
}

internal static class RandomExponentialDefault
{
    internal static readonly RandomExponentialFactory Value = new(RandomDefaultSource.Value);
}

public static partial class D3
{
    /// <summary>
    /// d3.randomExponential(lambda): <c>Invoke(lambda)</c> returns a function generating numbers with an
    /// exponential distribution; <c>.Source(random)</c> changes the source.
    /// </summary>
    public static RandomExponentialFactory RandomExponential => RandomExponentialDefault.Value;
}
