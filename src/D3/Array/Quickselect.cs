// Port of d3-array/src/quickselect.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Rearranges the elements of array between left and right (inclusive) such that array[k] is the (k - left + 1)-th
    /// smallest value and array[left..k-1] ≤ array[k] ≤ array[k+1..right], using the given comparator (default:
    /// natural order with undefined/NaN last). k, left and right are floored. Returns the given array.
    /// Based on https://github.com/mourner/quickselect (ISC license, Copyright 2018 Vladimir Agafonkin).
    /// </summary>
    public static T[] Quickselect<T>(T[] array, double k, double left = 0, double right = double.PositiveInfinity, Func<T, T, double>? compare = null)
    {
        Quickselect((IList<T>)array, k, left, right, compare);
        return array;
    }

    /// <summary>Like <see cref="Quickselect{T}(T[], double, double, double, Func{T,T,double}?)"/> for any list.</summary>
    public static IList<T> Quickselect<T>(IList<T> array, double k, double left = 0, double right = double.PositiveInfinity, Func<T, T, double>? compare = null)
    {
        k = Math.Floor(k);
        left = Math.Floor(Js.Max(0, left));
        right = Math.Floor(Js.Min(array.Count - 1, right));

        if (!(left <= k && k <= right)) return array;

        var c = compare is null ? ArraySort.AscendingDefined : ArraySort.CompareDefined(compare);
        ArrayQuickselect.Select(array, k, left, right, c);
        return array;
    }
}

internal static class ArrayQuickselect
{
    public static void Select<T>(IList<T> array, double k, double left, double right, Func<T, T, double> compare)
    {
        while (right > left)
        {
            if (right - left > 600)
            {
                var n = right - left + 1;
                var m = k - left + 1;
                var z = Js.Log(n);
                var s = 0.5 * Js.Exp(2 * z / 3);
                var sd = 0.5 * Math.Sqrt(z * s * (n - s) / n) * (m - n / 2 < 0 ? -1 : 1);
                var newLeft = Js.Max(left, Math.Floor(k - m * s / n + sd));
                var newRight = Js.Min(right, Math.Floor(k + (n - m) * s / n + sd));
                Select(array, k, newLeft, newRight, compare);
            }

            var t = array[(int)k];
            var i = (int)left;
            var j = (int)right;

            Swap(array, (int)left, (int)k);
            if (compare(array[(int)right], t) > 0) Swap(array, (int)left, (int)right);

            while (i < j)
            {
                Swap(array, i, j); ++i; --j;
                while (compare(array[i], t) < 0) ++i;
                while (compare(array[j], t) > 0) --j;
            }

            if (compare(array[(int)left], t) == 0) Swap(array, (int)left, j);
            else { ++j; Swap(array, j, (int)right); }

            if (j <= k) left = j + 1;
            if (k <= j) right = j - 1;
        }
    }

    private static void Swap<T>(IList<T> array, int i, int j)
    {
        (array[i], array[j]) = (array[j], array[i]);
    }
}
