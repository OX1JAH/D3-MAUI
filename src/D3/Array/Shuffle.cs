// Port of d3-array/src/shuffle.js
namespace D3Net;

/// <summary>A shuffle function bound to a random source (the result of <c>d3.shuffler(random)</c>).</summary>
public sealed class Shuffler
{
    private readonly Func<double> _random;

    internal Shuffler(Func<double> random)
    {
        _random = random;
    }

    /// <summary>
    /// Randomizes the order of the specified array in-place using the Fisher–Yates shuffle and returns the array.
    /// If i0 and/or i1 are given, only the subarray array[i0..i1) is shuffled.
    /// </summary>
    public IList<T> Invoke<T>(IList<T> array, double i0 = 0, double? i1 = null)
    {
        var m = (i1 ?? array.Count) - i0;
        while (m != 0)
        {
            var i = Js.ToInt32(_random() * m--);
            var t = array[(int)(m + i0)];
            array[(int)(m + i0)] = array[(int)(i + i0)];
            array[(int)(i + i0)] = t;
        }
        return array;
    }

    /// <summary>Same as <see cref="Invoke{T}(IList{T}, double, double?)"/> keeping the array type.</summary>
    public T[] Invoke<T>(T[] array, double i0 = 0, double? i1 = null)
    {
        Invoke((IList<T>)array, i0, i1);
        return array;
    }
}

public static partial class D3
{
    private static readonly Shuffler DefaultShuffler = Shuffler(System.Random.Shared.NextDouble);

    /// <summary>
    /// Randomizes the order of the specified array in-place using the Fisher–Yates shuffle (with
    /// <c>Random.Shared</c>) and returns the array; optionally only the subarray [i0, i1).
    /// </summary>
    public static IList<T> Shuffle<T>(IList<T> array, double i0 = 0, double? i1 = null) => DefaultShuffler.Invoke(array, i0, i1);

    /// <summary>Same as <see cref="Shuffle{T}(IList{T}, double, double?)"/> keeping the array type.</summary>
    public static T[] Shuffle<T>(T[] array, double i0 = 0, double? i1 = null) => DefaultShuffler.Invoke(array, i0, i1);

    /// <summary>Returns a shuffle function given the specified random source (a function returning numbers in [0, 1)).</summary>
    public static Shuffler Shuffler(Func<double> random) => new(random);
}
