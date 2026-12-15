// No JS counterpart: the read-only view through which the contour generator reads its grid of values, so that it
// can take double[] / IReadOnlyList<double>, IReadOnlyList<double?> and float[] (Float32Array) without copying.
// It reproduces the three ways contours.js reads `values[i]`:
//   - above(values[i], value)   : null, undefined (out of range) and NaN are "below"
//   - valid(values[i])          : null, undefined and NaN become -Infinity
//   - values[i] >= value        : (last row, first column) JS coerces null to 0 and undefined to NaN
namespace D3Net;

internal abstract class ContourValues : IReadOnlyList<double?>
{
    public abstract int Count { get; }

    /// <summary>values[i] for an in-range index; null is JS null.</summary>
    public abstract double? this[int index] { get; }

    /// <summary>above(values[i], value): <c>x == null ? false : +x >= value</c>; an out-of-range index is undefined.</summary>
    public bool Above(long i, double value)
    {
        if (i < 0 || i >= Count) return false;
        var x = this[(int)i];
        return x is { } v && v >= value;
    }

    /// <summary>valid(values[i]): <c>v == null || isNaN(v = +v) ? -Infinity : v</c>.</summary>
    public double Valid(long i)
    {
        if (i < 0 || i >= Count) return double.NegativeInfinity;
        var x = this[(int)i];
        return x is { } v && !double.IsNaN(v) ? v : double.NegativeInfinity;
    }

    /// <summary><c>values[i] >= value</c> with plain JS coercion: null → 0, undefined → NaN.</summary>
    public bool GreaterOrEqual(long i, double value)
    {
        if (i < 0 || i >= Count) return false;
        return (this[(int)i] ?? 0) >= value;
    }

    public IEnumerator<double?> GetEnumerator()
    {
        for (int i = 0, n = Count; i < n; ++i) yield return this[i];
    }

    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();

    public static ContourValues Of(IReadOnlyList<double> values) => new DoubleValues(values);

    public static ContourValues Of(IReadOnlyList<double?> values) => values as ContourValues ?? new NullableValues(values);

    public static ContourValues Of(IReadOnlyList<float> values) => new FloatValues(values);

    private sealed class DoubleValues(IReadOnlyList<double> values) : ContourValues
    {
        public override int Count => values.Count;
        public override double? this[int index] => values[index];
    }

    private sealed class NullableValues(IReadOnlyList<double?> values) : ContourValues
    {
        public override int Count => values.Count;
        public override double? this[int index] => values[index];
    }

    private sealed class FloatValues(IReadOnlyList<float> values) : ContourValues
    {
        public override int Count => values.Count;
        public override double? this[int index] => values[index];
    }
}
