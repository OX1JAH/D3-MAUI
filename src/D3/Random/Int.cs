// Port of d3-random/src/int.js
namespace D3Net;

/// <summary>The <c>d3.randomInt</c> factory bound to a random source.</summary>
public sealed class RandomIntFactory
{
    private readonly Func<double> source;

    internal RandomIntFactory(Func<double> source)
    {
        this.source = source;
    }

    /// <summary>randomInt(): as in JS, the maximum is undefined, so the generator returns NaN.</summary>
    public Func<double> Invoke() => Create(0, double.NaN);

    /// <summary>randomInt(max): integers uniformly distributed in [0, max).</summary>
    public Func<double> Invoke(double max) => Create(0, max);

    /// <summary>randomInt(min, max): integers uniformly distributed in [min, max).</summary>
    public Func<double> Invoke(double min, double max) => Create(min, max);

    private Func<double> Create(double min, double max)
    {
        var source = this.source;
        min = Math.Floor(min);
        max = Math.Floor(max) - min;
        return () => Math.Floor(source() * max + min);
    }

    /// <summary>Returns a randomInt factory that uses the specified random source instead of the default.</summary>
    public RandomIntFactory Source(Func<double> source) => new(source);
}

internal static class RandomIntDefault
{
    internal static readonly RandomIntFactory Value = new(RandomDefaultSource.Value);
}

public static partial class D3
{
    /// <summary>
    /// d3.randomInt([min, ][max]): <c>Invoke(...)</c> returns a function generating integers uniformly distributed
    /// in [min, max) (min defaults to 0); <c>.Source(random)</c> changes the source.
    /// </summary>
    public static RandomIntFactory RandomInt => RandomIntDefault.Value;
}
