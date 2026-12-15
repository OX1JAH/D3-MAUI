// Port of d3-shape/src/pie.js
using System.Runtime.CompilerServices;

namespace D3Net;

/// <summary>
/// One arc computed by a <see cref="Pie{T}"/> generator (JS <c>{data, index, value, startAngle, endAngle, padAngle}</c>).
/// Pass it to an arc generator (<c>D3.Arc&lt;PieArc&lt;T&gt;&gt;()</c>) to draw it.
/// </summary>
/// <typeparam name="T">The datum type.</typeparam>
public sealed class PieArc<T> : IArcAngles
{
    /// <summary>The input datum; the corresponding element in the input data array.</summary>
    public T Data { get; set; } = default!;

    /// <summary>The zero-based sorted index of the arc.</summary>
    public int Index { get; set; }

    /// <summary>The numeric value of the arc.</summary>
    public double Value { get; set; }

    /// <summary>The start angle of the arc (radians).</summary>
    public double StartAngle { get; set; }

    /// <summary>The end angle of the arc (radians).</summary>
    public double EndAngle { get; set; }

    /// <summary>The pad angle of the arc (radians).</summary>
    public double PadAngle { get; set; }
}

/// <summary>Internal helpers of pie.js.</summary>
internal static class ShapePie<T>
{
    // value = identity, then coerced with unary + (C# null = JS undefined → NaN).
    internal static readonly Func<T, int, IReadOnlyList<T>, double> Value = (d, _, _) => ShapeNumber.Coerce(d);
}

/// <summary>JS unary <c>+x</c> for an arbitrary datum, with C# null standing for JS undefined (→ NaN).</summary>
internal static class ShapeNumber
{
    internal static double Coerce<T>(T x) => x switch
    {
        double d => d,
        null => double.NaN,
        _ => Js.ToNumber((object)x),
    };
}

/// <summary>
/// A pie generator (JS <c>d3.pie()</c>): computes the angles needed to represent a tabular dataset as a pie or donut
/// chart; the angles can then be passed to an <see cref="Arc{T}"/> generator. Create one with
/// <see cref="D3.Pie()"/> (datum <c>double</c>) or <see cref="D3.Pie{T}()"/>, then call <see cref="Invoke"/>.
/// </summary>
/// <typeparam name="T">The datum type.</typeparam>
/// <remarks>
/// The value accessor receives <c>(d, i, data)</c>. The start/end/pad angle accessors receive the data passed to
/// <see cref="Invoke"/> (JS passes all of pie’s arguments, the first being the data).
/// </remarks>
public sealed class Pie<T>
{
    private Func<T, int, IReadOnlyList<T>, double> _value = ShapePie<T>.Value;
    private Func<double, double, double>? _sortValues = ShapeDescending.Instance;
    private Func<T, T, double>? _sort;
    private Func<IEnumerable<T>, double> _startAngle = _ => 0,
        _endAngle = _ => ShapeMath.Tau,
        _padAngle = _ => 0;

    internal Pie()
    {
    }

    /// <summary>
    /// Generates a pie for the given array of data, returning an array of arcs in the same order as the input data
    /// (the <see cref="PieArc{T}.Index"/> gives the sorted order).
    /// </summary>
    public List<PieArc<T>> Invoke(IEnumerable<T> data)
    {
        const double tau = ShapeMath.Tau;
        IEnumerable<T> arguments0 = data;
        IReadOnlyList<T> d = ShapeArray.From(data);
        int i,
            n = d.Count,
            j;
        double k,
            sum = 0;
        int[] index = new int[n];
        double[] values = new double[n]; // JS stores the values in `arcs` first, then replaces them with the arcs
        var arcs = new PieArc<T>[n];
        double a0 = _startAngle(arguments0),
            da = Js.Min(tau, Js.Max(-tau, _endAngle(arguments0) - a0)),
            a1,
            p = Js.Min(Math.Abs(da) / n, _padAngle(arguments0)),
            pa = p * (da < 0 ? -1 : 1),
            v;

        for (i = 0; i < n; ++i)
        {
            if ((v = values[index[i] = i] = _value(d[i], i, d)) > 0)
            {
                sum += v;
            }
        }

        // Optionally sort the arcs by previously-computed values or by data.
        if (_sortValues != null) { var sv = _sortValues; Js.StableSort(index, (int a, int b) => sv(values[a], values[b])); }
        else if (_sort != null) { var s = _sort; Js.StableSort(index, (int a, int b) => s(d[a], d[b])); }

        // Compute the arcs! They are stored in the original data's order.
        for (i = 0, k = sum != 0 && !double.IsNaN(sum) ? (da - n * pa) / sum : 0; i < n; ++i, a0 = a1)
        {
            j = index[i]; v = values[j]; a1 = a0 + (v > 0 ? v * k : 0) + pa; arcs[j] = new PieArc<T>
            {
                Data = d[j],
                Index = i,
                Value = v,
                StartAngle = a0,
                EndAngle = a1,
                PadAngle = p,
            };
        }

        return [.. arcs];
    }

    /// <summary>Returns the current value accessor, which defaults to the datum coerced to a number.</summary>
    public Func<T, int, IReadOnlyList<T>, double> Value() => _value;

    /// <summary>Sets the value accessor and returns this pie generator.</summary>
    public Pie<T> Value(Func<T, int, IReadOnlyList<T>, double> value) { _value = value; return this; }

    /// <summary>Sets the value accessor and returns this pie generator.</summary>
    public Pie<T> Value(Func<T, int, double> value) => Value((d, i, _) => value(d, i));

    /// <summary>Sets the value accessor and returns this pie generator.</summary>
    public Pie<T> Value(Func<T, double> value) => Value((d, _, _) => value(d));

    /// <summary>Sets the value to a constant and returns this pie generator.</summary>
    public Pie<T> Value(double value) => Value(ShapeConstant.Of<T, double>(value));

    /// <summary>Returns the current value comparator, which defaults to descending value; null if <see cref="Sort(Func{T, T, double}?)"/> is in use or sorting is disabled.</summary>
    public Func<double, double, double>? SortValues() => _sortValues;

    /// <summary>Sets the value comparator (null: no sorting), sets the data comparator to null and returns this pie generator.</summary>
    public Pie<T> SortValues(Func<double, double, double>? sortValues) { _sortValues = sortValues; _sort = null; return this; }

    /// <summary>Returns the current data comparator, which defaults to null.</summary>
    public Func<T, T, double>? Sort() => _sort;

    /// <summary>Sets the data comparator (null: no sorting), sets the value comparator to null and returns this pie generator.</summary>
    public Pie<T> Sort(Func<T, T, double>? sort) { _sort = sort; _sortValues = null; return this; }

    /// <summary>Returns the current start angle accessor, which defaults to the constant 0.</summary>
    public Func<IEnumerable<T>, double> StartAngle() => _startAngle;

    /// <summary>Sets the overall start angle accessor (receives the data) and returns this pie generator.</summary>
    public Pie<T> StartAngle(Func<IEnumerable<T>, double> startAngle) { _startAngle = startAngle; return this; }

    /// <summary>Sets the overall start angle of the pie (radians) and returns this pie generator.</summary>
    public Pie<T> StartAngle(double startAngle) => StartAngle(_ => startAngle);

    /// <summary>Returns the current end angle accessor, which defaults to the constant 2π.</summary>
    public Func<IEnumerable<T>, double> EndAngle() => _endAngle;

    /// <summary>Sets the overall end angle accessor (receives the data) and returns this pie generator.</summary>
    public Pie<T> EndAngle(Func<IEnumerable<T>, double> endAngle) { _endAngle = endAngle; return this; }

    /// <summary>Sets the overall end angle of the pie (radians) and returns this pie generator. |endAngle - startAngle| is clamped to 2π.</summary>
    public Pie<T> EndAngle(double endAngle) => EndAngle(_ => endAngle);

    /// <summary>Returns the current pad angle accessor, which defaults to the constant 0.</summary>
    public Func<IEnumerable<T>, double> PadAngle() => _padAngle;

    /// <summary>Sets the pad angle accessor (receives the data) and returns this pie generator.</summary>
    public Pie<T> PadAngle(Func<IEnumerable<T>, double> padAngle) { _padAngle = padAngle; return this; }

    /// <summary>Sets the pad angle (the angular separation between adjacent arcs, radians) and returns this pie generator.</summary>
    public Pie<T> PadAngle(double padAngle) => PadAngle(_ => padAngle);

    /// <summary>Converts the generator to a function of the data (JS: the generator is itself a function).</summary>
    public static implicit operator Func<IEnumerable<T>, List<PieArc<T>>>(Pie<T> pie) => pie.Invoke;
}

public static partial class D3
{
    /// <summary>Constructs a new pie generator with the default settings, for numeric data.</summary>
    public static Pie<double> Pie() => new();

    /// <summary>Constructs a new pie generator with the default settings for datum type <typeparamref name="T"/> (the default value accessor coerces the datum to a number).</summary>
    public static Pie<T> Pie<T>() => new();
}
