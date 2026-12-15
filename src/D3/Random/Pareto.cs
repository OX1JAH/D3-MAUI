// Port of d3-random/src/pareto.js
namespace D3Net;

/// <summary>The <c>d3.randomPareto</c> factory bound to a random source.</summary>
public sealed class RandomParetoFactory
{
    private readonly Func<double> source;

    internal RandomParetoFactory(Func<double> source)
    {
        this.source = source;
    }

    /// <summary>
    /// randomPareto(alpha): numbers with a Pareto distribution with shape alpha (minimum 1).
    /// Throws <see cref="ArgumentOutOfRangeException"/> "invalid alpha" (JS RangeError) if alpha &lt; 0.
    /// </summary>
    public Func<double> Invoke(double alpha)
    {
        var source = this.source;
        if (alpha < 0) throw new ArgumentOutOfRangeException(null, "invalid alpha");
        alpha = 1 / -alpha;
        return () => Js.Pow(1 - source(), alpha);
    }

    /// <summary>Returns a randomPareto factory that uses the specified random source instead of the default.</summary>
    public RandomParetoFactory Source(Func<double> source) => new(source);
}

internal static class RandomParetoDefault
{
    internal static readonly RandomParetoFactory Value = new(RandomDefaultSource.Value);
}

public static partial class D3
{
    /// <summary>
    /// d3.randomPareto(alpha): <c>Invoke(alpha)</c> returns a function generating numbers with a Pareto
    /// distribution; <c>.Source(random)</c> changes the source.
    /// </summary>
    public static RandomParetoFactory RandomPareto => RandomParetoDefault.Value;
}
