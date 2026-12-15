// Port of d3-random/src/irwinHall.js
namespace D3Net;

/// <summary>The <c>d3.randomIrwinHall</c> factory bound to a random source.</summary>
public sealed class RandomIrwinHallFactory
{
    private readonly Func<double> source;

    internal RandomIrwinHallFactory(Func<double> source)
    {
        this.source = source;
    }

    /// <summary>
    /// randomIrwinHall(n): numbers with an Irwin–Hall distribution with n independent variables; n need not be an
    /// integer (the fractional part is a scaled extra variable); n ≤ 0 gives a constant 0.
    /// </summary>
    public Func<double> Invoke(double n)
    {
        var source = this.source;
        if (n <= 0) return () => 0;
        return () =>
        {
            double sum = 0, i;
            for (i = n; i > 1; --i) sum += source();
            return sum + i * source();
        };
    }

    /// <summary>Returns a randomIrwinHall factory that uses the specified random source instead of the default.</summary>
    public RandomIrwinHallFactory Source(Func<double> source) => new(source);
}

internal static class RandomIrwinHallDefault
{
    internal static readonly RandomIrwinHallFactory Value = new(RandomDefaultSource.Value);
}

public static partial class D3
{
    /// <summary>
    /// d3.randomIrwinHall(n): <c>Invoke(n)</c> returns a function generating numbers with an Irwin–Hall
    /// distribution; <c>.Source(random)</c> changes the source.
    /// </summary>
    public static RandomIrwinHallFactory RandomIrwinHall => RandomIrwinHallDefault.Value;
}
