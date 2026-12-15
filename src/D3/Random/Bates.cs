// Port of d3-random/src/bates.js
namespace D3Net;

/// <summary>The <c>d3.randomBates</c> factory bound to a random source.</summary>
public sealed class RandomBatesFactory
{
    private readonly Func<double> source;
    private readonly RandomIrwinHallFactory I;

    internal RandomBatesFactory(Func<double> source)
    {
        this.source = source;
        I = new RandomIrwinHallFactory(source);
    }

    /// <summary>
    /// randomBates(n): numbers with a Bates distribution with n independent variables; n need not be an integer.
    /// n = 0 uses the limiting distribution and returns the source itself (uniform on [0, 1)).
    /// </summary>
    public Func<double> Invoke(double n)
    {
        // use limiting distribution at n === 0
        if (n == 0) return source;
        var randomIrwinHall = I.Invoke(n);
        return () => randomIrwinHall() / n;
    }

    /// <summary>Returns a randomBates factory that uses the specified random source instead of the default.</summary>
    public RandomBatesFactory Source(Func<double> source) => new(source);
}

internal static class RandomBatesDefault
{
    internal static readonly RandomBatesFactory Value = new(RandomDefaultSource.Value);
}

public static partial class D3
{
    /// <summary>
    /// d3.randomBates(n): <c>Invoke(n)</c> returns a function generating numbers with a Bates distribution;
    /// <c>.Source(random)</c> changes the source.
    /// </summary>
    public static RandomBatesFactory RandomBates => RandomBatesDefault.Value;
}
