// Port of d3-random/src/poisson.js
namespace D3Net;

/// <summary>The <c>d3.randomPoisson</c> factory bound to a random source.</summary>
public sealed class RandomPoissonFactory
{
    private readonly Func<double> source;
    private readonly RandomGammaFactory G;
    private readonly RandomBinomialFactory B;

    internal RandomPoissonFactory(Func<double> source)
    {
        this.source = source;
        G = new RandomGammaFactory(source);
        B = new RandomBinomialFactory(source);
    }

    /// <summary>randomPoisson(lambda): numbers with a Poisson distribution with mean lambda.</summary>
    public Func<double> Invoke(double lambda)
    {
        var source = this.source;
        var G = this.G;
        var B = this.B;
        return () =>
        {
            double acc = 0, l = lambda;
            while (l > 16)
            {
                double n = Math.Floor(0.875 * l),
                    t = G.Invoke(n)();
                if (t > l) return acc + B.Invoke(n - 1, l / t)();
                acc += n;
                l -= t;
            }
            double s, k;
            for (s = -Js.Log1p(-source()), k = 0; s <= l; ++k) s -= Js.Log1p(-source());
            return acc + k;
        };
    }

    /// <summary>Returns a randomPoisson factory that uses the specified random source instead of the default.</summary>
    public RandomPoissonFactory Source(Func<double> source) => new(source);
}

internal static class RandomPoissonDefault
{
    internal static readonly RandomPoissonFactory Value = new(RandomDefaultSource.Value);
}

public static partial class D3
{
    /// <summary>
    /// d3.randomPoisson(lambda): <c>Invoke(lambda)</c> returns a function generating numbers with a Poisson
    /// distribution; <c>.Source(random)</c> changes the source.
    /// </summary>
    public static RandomPoissonFactory RandomPoisson => RandomPoissonDefault.Value;
}
