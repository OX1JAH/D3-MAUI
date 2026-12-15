// Port of d3-array/src/number.js
namespace D3Net;

internal static class ArrayNumber
{
    /// <summary>JS <c>x === null ? NaN : +x</c> (C# null → NaN).</summary>
    public static double Number<T>(T x) => ArrayJs.ToNumber(x);

    /// <summary>Yields the values coerced to numbers, skipping null (undefined) and NaN.</summary>
    public static IEnumerable<double> Numbers<T>(IEnumerable<T> values)
    {
        foreach (var value in values)
        {
            double v;
            if (value is not null && (v = ArrayJs.ToNumber(value)) >= v)
            {
                yield return v;
            }
        }
    }

    /// <summary>Yields valueof(d, i, values) coerced to numbers, skipping null (undefined) and NaN.</summary>
    public static IEnumerable<double> Numbers<T, TValue>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, TValue> valueof)
    {
        var index = -1;
        foreach (var d in values)
        {
            var value = valueof(d, ++index, values);
            double v;
            if (value is not null && (v = ArrayJs.ToNumber(value)) >= v)
            {
                yield return v;
            }
        }
    }
}
