// Port of d3-random/src/bernoulli.js
namespace D3Net;

/// <summary>The <c>d3.randomBernoulli</c> factory bound to a random source.</summary>
public sealed class RandomBernoulliFactory
{
    private readonly Func<double> source;

    internal RandomBernoulliFactory(Func<double> source)
    {
        this.source = source;
    }

    /// <summary>
    /// randomBernoulli(p): returns 1 with probability p and 0 otherwise. Throws
    /// <see cref="ArgumentOutOfRangeException"/> "invalid p" (JS RangeError) if p is outside [0, 1].
    /// </summary>
    public Func<double> Invoke(double p)
    {
        var source = this.source;
        if (p < 0 || p > 1) throw new ArgumentOutOfRangeException(null, "invalid p");
        return () => Math.Floor(source() + p);
    }

    /// <summary>Returns a randomBernoulli factory that uses the specified random source instead of the default.</summary>
    public RandomBernoulliFactory Source(Func<double> source) => new(source);
}

internal static class RandomBernoulliDefault
{
    internal static readonly RandomBernoulliFactory Value = new(RandomDefaultSource.Value);
}

public static partial class D3
{
    /// <summary>
    /// d3.randomBernoulli(p): <c>Invoke(p)</c> returns a function generating 1 with probability p and 0 otherwise;
    /// <c>.Source(random)</c> changes the source.
    /// </summary>
    public static RandomBernoulliFactory RandomBernoulli => RandomBernoulliDefault.Value;
}
