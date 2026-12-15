// Port of d3-array/src/fsum.js
namespace D3Net;

/// <summary>
/// A full-precision adder for IEEE 754 floating point numbers (Shewchuk's algorithm, after Python's math.fsum).
/// https://github.com/python/cpython/blob/a74eea238f5baba15797e2e8b570d153bc8690a7/Modules/mathmodule.c#L1423
/// </summary>
public sealed class Adder : IValueOf
{
    private readonly double[] _partials;
    private int _n;

    /// <summary>Creates a new adder with an initial value of 0.</summary>
    public Adder()
    {
        _partials = new double[32];
        _n = 0;
    }

    /// <summary>Adds the specified number x to the adder’s current value and returns the adder.</summary>
    public Adder Add(double x)
    {
        var p = _partials;
        var i = 0;
        for (var j = 0; j < _n && j < 32; j++)
        {
            double y = p[j],
                hi = x + y,
                lo = Math.Abs(x) < Math.Abs(y) ? x - (hi - y) : y - (hi - x);
            if (ArrayJs.Truthy(lo)) p[i++] = lo;
            x = hi;
        }
        p[i] = x;
        _n = i + 1;
        return this;
    }

    /// <summary>Returns the IEEE 754 double-precision representation of the adder’s current value (JS <c>+adder</c>).</summary>
    public double ValueOf()
    {
        var p = _partials;
        int n = _n;
        double x, y, lo = 0, hi = 0;
        if (n > 0)
        {
            hi = p[--n];
            while (n > 0)
            {
                x = hi;
                y = p[--n];
                hi = x + y;
                lo = y - (hi - x);
                if (ArrayJs.Truthy(lo)) break;
            }
            if (n > 0 && ((lo < 0 && p[n - 1] < 0) || (lo > 0 && p[n - 1] > 0)))
            {
                y = lo * 2;
                x = hi + y;
                if (y == x - hi) hi = x;
            }
        }
        return hi;
    }

    object? IValueOf.ValueOf() => ValueOf();

    /// <summary>JS <c>+adder</c>.</summary>
    public static implicit operator double(Adder adder) => adder.ValueOf();
}

public static partial class D3
{
    /// <summary>
    /// Returns a full-precision summation of the given values (coerced to numbers; null, NaN and non-numeric values
    /// are ignored). Slower than <see cref="Sum{T}(IEnumerable{T})"/> but avoids accumulated rounding error.
    /// </summary>
    public static double Fsum<T>(IEnumerable<T> values)
    {
        var adder = new Adder();
        foreach (var d in values)
        {
            var value = ArrayJs.ToNumber(d);
            if (ArrayJs.Truthy(value))
            {
                adder.Add(value);
            }
        }
        return +adder.ValueOf();
    }

    /// <summary>Returns a full-precision summation of valueof(d) over the given iterable.</summary>
    public static double Fsum<T, TValue>(IEnumerable<T> values, Func<T, TValue> valueof) => Fsum(values, ArrayJs.A(valueof));

    /// <summary>Returns a full-precision summation of valueof(d, i) over the given iterable.</summary>
    public static double Fsum<T, TValue>(IEnumerable<T> values, Func<T, int, TValue> valueof) => Fsum(values, ArrayJs.A(valueof));

    /// <summary>Returns a full-precision summation of valueof(d, i, values) over the given iterable.</summary>
    public static double Fsum<T, TValue>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, TValue> valueof)
    {
        var adder = new Adder();
        var index = -1;
        foreach (var d in values)
        {
            var value = ArrayJs.ToNumber(valueof(d, ++index, values));
            if (ArrayJs.Truthy(value))
            {
                adder.Add(value);
            }
        }
        return +adder.ValueOf();
    }

    /// <summary>Returns a full-precision cumulative sum of the given values as a <c>Float64Array</c> (double[]).</summary>
    public static double[] Fcumsum<T>(IEnumerable<T> values)
    {
        var adder = new Adder();
        return values.Select(v => adder.Add(ArrayCumsum.OrZero(ArrayJs.ToNumber(v))).ValueOf()).ToArray();
    }

    /// <summary>Returns a full-precision cumulative sum of valueof(d) over the given iterable.</summary>
    public static double[] Fcumsum<T, TValue>(IEnumerable<T> values, Func<T, TValue> valueof) => Fcumsum(values, ArrayJs.A(valueof));

    /// <summary>Returns a full-precision cumulative sum of valueof(d, i) over the given iterable.</summary>
    public static double[] Fcumsum<T, TValue>(IEnumerable<T> values, Func<T, int, TValue> valueof) => Fcumsum(values, ArrayJs.A(valueof));

    /// <summary>Returns a full-precision cumulative sum of valueof(d, i, values) over the given iterable.</summary>
    public static double[] Fcumsum<T, TValue>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, TValue> valueof)
    {
        var adder = new Adder();
        var index = -1;
        return values.Select(v => adder.Add(ArrayCumsum.OrZero(ArrayJs.ToNumber(valueof(v, ++index, values)))).ValueOf()).ToArray();
    }
}
