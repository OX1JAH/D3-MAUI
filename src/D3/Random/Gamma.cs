// Port of d3-random/src/gamma.js
namespace D3Net;

/// <summary>The <c>d3.randomGamma</c> factory bound to a random source.</summary>
public sealed class RandomGammaFactory
{
    private readonly Func<double> source;
    // One normal generator per factory, shared by every generator it returns (as in JS).
    private readonly Func<double> randomNormal;

    internal RandomGammaFactory(Func<double> source)
    {
        this.source = source;
        randomNormal = new RandomNormalFactory(source).Invoke();
    }

    /// <summary>
    /// randomGamma(k[, theta]): numbers with a gamma distribution with shape k and scale theta (default 1).
    /// Throws <see cref="ArgumentOutOfRangeException"/> "invalid k" (JS RangeError) if k &lt; 0.
    /// </summary>
    public Func<double> Invoke(double k, double? theta = null)
    {
        var source = this.source;
        var randomNormal = this.randomNormal;
        if (k < 0) throw new ArgumentOutOfRangeException(null, "invalid k");
        // degenerate distribution if k === 0
        if (k == 0) return () => 0;
        var thetaV = theta ?? 1;
        // exponential distribution if k === 1
        if (k == 1) return () => -Js.Log1p(-source()) * thetaV;

        double d = (k < 1 ? k + 1 : k) - 1.0 / 3,
            c = 1 / (3 * Math.Sqrt(d));
        Func<double> multiplier = k < 1 ? () => Js.Pow(source(), 1 / k) : () => 1;
        return () =>
        {
            double x, v, u;
            do
            {
                do
                {
                    x = randomNormal();
                    v = 1 + c * x;
                } while (v <= 0);
                v *= v * v;
                u = 1 - source();
            } while (u >= 1 - 0.0331 * x * x * x * x && Js.Log(u) >= 0.5 * x * x + d * (1 - v + Js.Log(v)));
            return d * v * multiplier() * thetaV;
        };
    }

    /// <summary>Returns a randomGamma factory that uses the specified random source instead of the default.</summary>
    public RandomGammaFactory Source(Func<double> source) => new(source);
}

internal static class RandomGammaDefault
{
    internal static readonly RandomGammaFactory Value = new(RandomDefaultSource.Value);
}

public static partial class D3
{
    /// <summary>
    /// d3.randomGamma(k[, theta]): <c>Invoke(k, theta)</c> returns a function generating numbers with a gamma
    /// distribution; <c>.Source(random)</c> changes the source.
    /// </summary>
    public static RandomGammaFactory RandomGamma => RandomGammaDefault.Value;
}
