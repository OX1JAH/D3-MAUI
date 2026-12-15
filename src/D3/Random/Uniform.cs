// Port of d3-random/src/uniform.js
namespace D3Net;

/// <summary>
/// The <c>d3.randomUniform</c> factory bound to a random source: <see cref="Invoke()"/> returns a generator of
/// uniformly distributed numbers, <see cref="Source"/> returns the same factory bound to another source.
/// </summary>
public sealed class RandomUniformFactory
{
    private readonly Func<double> source;

    internal RandomUniformFactory(Func<double> source)
    {
        this.source = source;
    }

    /// <summary>randomUniform(): numbers uniformly distributed in [0, 1).</summary>
    public Func<double> Invoke() => Create(null, null, 0);

    /// <summary>
    /// randomUniform(max): numbers uniformly distributed in [0, max). As in JS, a single argument is always the
    /// maximum; a null (JS undefined/null) maximum gives 0.
    /// </summary>
    public Func<double> Invoke(double? max) => Create(max, null, 1);

    /// <summary>randomUniform(min, max): numbers uniformly distributed in [min, max). Null min = 0, null max = 1.</summary>
    public Func<double> Invoke(double? min, double? max) => Create(min, max, 2);

    // function randomUniform(min, max) with arguments.length = argc
    private Func<double> Create(double? minArg, double? maxArg, int argc)
    {
        var source = this.source;
        double min = minArg ?? 0;
        double max = maxArg ?? 1;
        if (argc == 1) { max = min; min = 0; }
        else max -= min;
        return () => source() * max + min;
    }

    /// <summary>Returns a randomUniform factory that uses the specified random source instead of the default.</summary>
    public RandomUniformFactory Source(Func<double> source) => new(source);
}

internal static class RandomUniformDefault
{
    internal static readonly RandomUniformFactory Value = new(RandomDefaultSource.Value);
}

public static partial class D3
{
    /// <summary>
    /// d3.randomUniform([min, ][max]): call <c>Invoke(...)</c> to get a function generating numbers with a
    /// uniform distribution in [min, max) (min defaults to 0, max to 1); <c>.Source(random)</c> changes the source.
    /// </summary>
    public static RandomUniformFactory RandomUniform => RandomUniformDefault.Value;
}
