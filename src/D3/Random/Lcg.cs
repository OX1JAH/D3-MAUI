// Port of d3-random/src/lcg.js
namespace D3Net;

// https://en.wikipedia.org/wiki/Linear_congruential_generator#Parameters_in_common_use
internal static class RandomLcgConstants
{
    internal const double Mul = 0x19660D;
    internal const double Inc = 0x3C6EF35F;
    internal const double Eps = 1.0 / 0x100000000;
}

public static partial class D3
{
    /// <summary>
    /// Returns a linear congruential generator; this function can be called repeatedly to obtain pseudorandom
    /// values well-distributed on the interval [0, 1) and with a long period (up to 1 billion numbers), similar
    /// to <c>Math.random</c>. The seed defaults to a random value (<c>Math.random()</c>).
    /// </summary>
    public static Func<double> RandomLcg() => RandomLcg(RandomDefaultSource.Value());

    /// <summary>
    /// Returns a linear congruential generator seeded with <paramref name="seed"/>: a seed in [0, 1) is scaled to a
    /// 32-bit integer, any other seed is taken as <c>Math.abs(seed) | 0</c>. Two generators with the same seed
    /// produce the same sequence (identical to JS d3-random).
    /// </summary>
    public static Func<double> RandomLcg(double seed)
    {
        const double mul = RandomLcgConstants.Mul, inc = RandomLcgConstants.Inc, eps = RandomLcgConstants.Eps;
        var state = Js.ToInt32(0 <= seed && seed < 1 ? seed / eps : Math.Abs(seed));
        return () =>
        {
            state = Js.ToInt32(mul * state + inc);
            return eps * Js.ToUint32(state);
        };
    }
}
