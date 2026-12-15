// Port of d3-random/src/normal.js
namespace D3Net;

/// <summary>The <c>d3.randomNormal</c> factory bound to a random source.</summary>
public sealed class RandomNormalFactory
{
    private readonly Func<double> source;

    internal RandomNormalFactory(Func<double> source)
    {
        this.source = source;
    }

    /// <summary>
    /// randomNormal(mu, sigma): numbers with a normal (Gaussian) distribution; mu defaults to 0 and sigma to 1
    /// (null stands for JS undefined/null).
    /// </summary>
    public Func<double> Invoke(double? mu = null, double? sigma = null)
    {
        var source = this.source;
        double? x = null;
        double r = 0;
        var muV = mu ?? 0;
        var sigmaV = sigma ?? 1;
        return () =>
        {
            double y;

            // If available, use the second previously-generated uniform random.
            if (x != null) { y = x.Value; x = null; }

            // Otherwise, generate a new x and y.
            else
            {
                double xv;
                do
                {
                    xv = source() * 2 - 1;
                    y = source() * 2 - 1;
                    r = xv * xv + y * y;
                } while (r == 0 || double.IsNaN(r) || r > 1);
                x = xv;
            }

            return muV + sigmaV * y * Math.Sqrt(-2 * Js.Log(r) / r);
        };
    }

    /// <summary>Returns a randomNormal factory that uses the specified random source instead of the default.</summary>
    public RandomNormalFactory Source(Func<double> source) => new(source);
}

internal static class RandomNormalDefault
{
    internal static readonly RandomNormalFactory Value = new(RandomDefaultSource.Value);
}

public static partial class D3
{
    /// <summary>
    /// d3.randomNormal([mu][, sigma]): <c>Invoke(...)</c> returns a function generating numbers with a normal
    /// distribution (mean mu = 0, standard deviation sigma = 1 by default); <c>.Source(random)</c> changes the source.
    /// </summary>
    public static RandomNormalFactory RandomNormal => RandomNormalDefault.Value;
}
