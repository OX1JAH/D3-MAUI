// Port of d3-random/src/beta.js
namespace D3Net;

/// <summary>The <c>d3.randomBeta</c> factory bound to a random source.</summary>
public sealed class RandomBetaFactory
{
    private readonly RandomGammaFactory G;

    internal RandomBetaFactory(Func<double> source)
    {
        G = new RandomGammaFactory(source);
    }

    /// <summary>randomBeta(alpha, beta): numbers with a beta distribution with shape parameters alpha and beta.</summary>
    public Func<double> Invoke(double alpha, double beta)
    {
        Func<double> X = G.Invoke(alpha),
            Y = G.Invoke(beta);
        return () =>
        {
            var x = X();
            return x == 0 ? 0 : x / (x + Y());
        };
    }

    /// <summary>Returns a randomBeta factory that uses the specified random source instead of the default.</summary>
    public RandomBetaFactory Source(Func<double> source) => new(source);
}

internal static class RandomBetaDefault
{
    internal static readonly RandomBetaFactory Value = new(RandomDefaultSource.Value);
}

public static partial class D3
{
    /// <summary>
    /// d3.randomBeta(alpha, beta): <c>Invoke(alpha, beta)</c> returns a function generating numbers with a beta
    /// distribution; <c>.Source(random)</c> changes the source.
    /// </summary>
    public static RandomBetaFactory RandomBeta => RandomBetaDefault.Value;
}
