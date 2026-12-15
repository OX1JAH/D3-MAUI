// Port of d3-random/src/defaultSource.js
namespace D3Net;

/// <summary>The default random source of every distribution: JS <c>Math.random</c> → <c>System.Random.Shared</c>.</summary>
internal static class RandomDefaultSource
{
    /// <summary>Returns a uniform pseudo-random number in [0, 1).</summary>
    internal static readonly Func<double> Value = () => System.Random.Shared.NextDouble();
}
