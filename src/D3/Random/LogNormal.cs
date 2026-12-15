// Port of d3-random/src/logNormal.js
namespace D3Net;

/// <summary>The <c>d3.randomLogNormal</c> factory bound to a random source.</summary>
public sealed class RandomLogNormalFactory
{
    private readonly RandomNormalFactory N;

    internal RandomLogNormalFactory(Func<double> source)
    {
        N = new RandomNormalFactory(source);
    }

    /// <summary>
    /// randomLogNormal(mu, sigma): numbers with a log-normal distribution; mu (default 0) and sigma (default 1)
    /// are the mean and standard deviation of the random variable's natural logarithm.
    /// </summary>
    public Func<double> Invoke(double? mu = null, double? sigma = null)
    {
        var randomNormal = N.Invoke(mu, sigma);
        return () => Js.Exp(randomNormal());
    }

    /// <summary>Returns a randomLogNormal factory that uses the specified random source instead of the default.</summary>
    public RandomLogNormalFactory Source(Func<double> source) => new(source);
}

internal static class RandomLogNormalDefault
{
    internal static readonly RandomLogNormalFactory Value = new(RandomDefaultSource.Value);
}

public static partial class D3
{
    /// <summary>
    /// d3.randomLogNormal([mu][, sigma]): <c>Invoke(...)</c> returns a function generating numbers with a
    /// log-normal distribution; <c>.Source(random)</c> changes the source.
    /// </summary>
    public static RandomLogNormalFactory RandomLogNormal => RandomLogNormalDefault.Value;
}
