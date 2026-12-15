// Port of d3-random/src/binomial.js
namespace D3Net;

/// <summary>The <c>d3.randomBinomial</c> factory bound to a random source.</summary>
public sealed class RandomBinomialFactory
{
    private readonly RandomGeometricFactory G;
    private readonly RandomBetaFactory B;

    internal RandomBinomialFactory(Func<double> source)
    {
        G = new RandomGeometricFactory(source);
        B = new RandomBetaFactory(source);
    }

    /// <summary>randomBinomial(n, p): numbers with a binomial distribution with n trials of success probability p.</summary>
    public Func<double> Invoke(double n, double p)
    {
        var G = this.G;
        var B = this.B;
        if (p >= 1) return () => n;
        if (p <= 0) return () => 0;
        return () =>
        {
            double acc = 0, nn = n, pp = p;
            while (nn * pp > 16 && nn * (1 - pp) > 16)
            {
                double i = Math.Floor((nn + 1) * pp),
                    y = B.Invoke(i, nn - i + 1)();
                if (y <= pp)
                {
                    acc += i;
                    nn -= i;
                    pp = (pp - y) / (1 - y);
                }
                else
                {
                    nn = i - 1;
                    pp /= y;
                }
            }
            bool sign = pp < 0.5;
            double pFinal = sign ? pp : 1 - pp;
            var g = G.Invoke(pFinal);
            double s, k;
            for (s = g(), k = 0; s <= nn; ++k) s += g();
            return acc + (sign ? k : nn - k);
        };
    }

    /// <summary>Returns a randomBinomial factory that uses the specified random source instead of the default.</summary>
    public RandomBinomialFactory Source(Func<double> source) => new(source);
}

internal static class RandomBinomialDefault
{
    internal static readonly RandomBinomialFactory Value = new(RandomDefaultSource.Value);
}

public static partial class D3
{
    /// <summary>
    /// d3.randomBinomial(n, p): <c>Invoke(n, p)</c> returns a function generating numbers with a binomial
    /// distribution; <c>.Source(random)</c> changes the source.
    /// </summary>
    public static RandomBinomialFactory RandomBinomial => RandomBinomialDefault.Value;
}
