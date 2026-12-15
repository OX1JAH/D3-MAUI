// Port of d3-random/src/logistic.js
namespace D3Net;

/// <summary>The <c>d3.randomLogistic</c> factory bound to a random source.</summary>
public sealed class RandomLogisticFactory
{
    private readonly Func<double> source;

    internal RandomLogisticFactory(Func<double> source)
    {
        this.source = source;
    }

    /// <summary>randomLogistic(a, b): numbers with a logistic distribution with location a (default 0) and scale b (default 1).</summary>
    public Func<double> Invoke(double? a = null, double? b = null)
    {
        var source = this.source;
        var aV = a ?? 0;
        var bV = b ?? 1;
        return () =>
        {
            var u = source();
            return aV + bV * Js.Log(u / (1 - u));
        };
    }

    /// <summary>Returns a randomLogistic factory that uses the specified random source instead of the default.</summary>
    public RandomLogisticFactory Source(Func<double> source) => new(source);
}

internal static class RandomLogisticDefault
{
    internal static readonly RandomLogisticFactory Value = new(RandomDefaultSource.Value);
}

public static partial class D3
{
    /// <summary>
    /// d3.randomLogistic([a][, b]): <c>Invoke(a, b)</c> returns a function generating numbers with a logistic
    /// distribution; <c>.Source(random)</c> changes the source.
    /// </summary>
    public static RandomLogisticFactory RandomLogistic => RandomLogisticDefault.Value;
}
