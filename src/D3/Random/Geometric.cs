// Port of d3-random/src/geometric.js
namespace D3Net;

/// <summary>The <c>d3.randomGeometric</c> factory bound to a random source.</summary>
public sealed class RandomGeometricFactory
{
    private readonly Func<double> source;

    internal RandomGeometricFactory(Func<double> source)
    {
        this.source = source;
    }

    /// <summary>
    /// randomGeometric(p): numbers with a geometric distribution with success probability p (the number of trials
    /// up to and including the first success). Throws <see cref="ArgumentOutOfRangeException"/> "invalid p"
    /// (JS RangeError) if p is outside [0, 1].
    /// </summary>
    public Func<double> Invoke(double p)
    {
        var source = this.source;
        if (p < 0 || p > 1) throw new ArgumentOutOfRangeException(null, "invalid p");
        if (p == 0) return () => double.PositiveInfinity;
        if (p == 1) return () => 1;
        p = Js.Log1p(-p);
        return () => 1 + Math.Floor(Js.Log1p(-source()) / p);
    }

    /// <summary>Returns a randomGeometric factory that uses the specified random source instead of the default.</summary>
    public RandomGeometricFactory Source(Func<double> source) => new(source);
}

internal static class RandomGeometricDefault
{
    internal static readonly RandomGeometricFactory Value = new(RandomDefaultSource.Value);
}

public static partial class D3
{
    /// <summary>
    /// d3.randomGeometric(p): <c>Invoke(p)</c> returns a function generating numbers with a geometric
    /// distribution; <c>.Source(random)</c> changes the source.
    /// </summary>
    public static RandomGeometricFactory RandomGeometric => RandomGeometricDefault.Value;
}
