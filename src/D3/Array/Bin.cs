// Port of d3-array/src/bin.js
namespace D3Net;

/// <summary>
/// A bin produced by a <see cref="BinGenerator{TDatum}"/>: the list of data elements falling into it, plus the
/// bin's lower bound <see cref="X0"/> (inclusive) and upper bound <see cref="X1"/> (exclusive, except for the last bin).
/// </summary>
public sealed class Bin<TDatum> : List<TDatum>
{
    /// <summary>The lower bound of the bin (inclusive); NaN stands for JS undefined (empty domain).</summary>
    public double X0 { get; set; }

    /// <summary>The upper bound of the bin (exclusive, except for the last bin); NaN stands for JS undefined.</summary>
    public double X1 { get; set; }
}

/// <summary>
/// The result of a bin generator's threshold function: either a count of bins (a number, turned into uniform nice
/// thresholds) or an explicit array of thresholds. Converts implicitly from <see cref="double"/> and
/// <see cref="double"/>[].
/// </summary>
public readonly struct BinThresholds
{
    private BinThresholds(double count, double[]? values)
    {
        Count = count;
        Values = values;
    }

    /// <summary>The number of bins when <see cref="Values"/> is null.</summary>
    public double Count { get; }

    /// <summary>The explicit thresholds, or null if this is a count.</summary>
    public double[]? Values { get; }

    /// <summary>A count of bins.</summary>
    public static implicit operator BinThresholds(double count) => new(count, null);

    /// <summary>An explicit list of thresholds.</summary>
    public static implicit operator BinThresholds(double[] values) => new(double.NaN, values);
}

/// <summary>
/// A bin generator (the result of <c>d3.bin()</c>): groups discrete samples into a smaller number of consecutive,
/// non-overlapping intervals. Call <see cref="Invoke"/> on data. The value accessor maps each datum to a number;
/// dates should be mapped to milliseconds (JS coerces them the same way).
/// </summary>
public sealed class BinGenerator<TDatum>
{
    private static readonly Func<IReadOnlyList<double>, double, double, BinThresholds> SturgesThreshold =
        (values, _, _) => D3.ThresholdSturges(values);

    internal static readonly Func<double[], double?[]> ExtentDomain = D3.Extent;

    private Func<TDatum, int, IReadOnlyList<TDatum>, double> _value = (d, _, _) => ArrayJs.ToNumber(d);
    private Func<double[], double?[]> _domain = ExtentDomain;
    private Func<IReadOnlyList<double>, double, double, BinThresholds> _threshold = SturgesThreshold;

    internal BinGenerator() { }

    /// <summary>Bins the given iterable of data samples. Returns a list of bins.</summary>
    public List<Bin<TDatum>> Invoke(IEnumerable<TDatum> data)
    {
        var d = data as IReadOnlyList<TDatum> ?? data.ToList();

        int i, n = d.Count;
        double x, step = double.NaN;
        var values = new double[n];

        for (i = 0; i < n; ++i)
        {
            values[i] = _value(d[i], i, d);
        }

        var xz = _domain(values);
        double x0 = xz[0] ?? double.NaN,
            x1 = xz[1] ?? double.NaN;
        var tzr = _threshold(values, x0, x1);
        double[] tz;

        // Convert number of thresholds into uniform thresholds, and nice the
        // default domain accordingly.
        if (tzr.Values is null)
        {
            double max = x1, tn = tzr.Count;
            var isExtent = _domain.Equals(ExtentDomain);
            if (isExtent)
            {
                var nz = D3.Nice(x0, x1, tn);
                x0 = nz[0];
                x1 = nz[1];
            }
            tz = D3.Ticks(x0, x1, tn);

            // If the domain is aligned with the first tick (which it will by
            // default), then we can use quantization rather than bisection to bin
            // values, which is substantially faster.
            if (tz.Length > 0 && tz[0] <= x0) step = D3.TickIncrement(x0, x1, tn);

            // If the last threshold is coincident with the domain’s upper bound, the
            // last bin will be zero-width. If the default domain is used, and this
            // last threshold is coincident with the maximum input value, we can
            // extend the niced upper bound by one tick to ensure uniform bin widths;
            // otherwise, we simply remove the last threshold. Note that we don’t
            // coerce values or the domain to numbers, and thus must be careful to
            // compare order (>=) rather than strict equality (===)!
            if (tz.Length > 0 && tz[^1] >= x1)
            {
                if (max >= x1 && isExtent)
                {
                    var step1 = D3.TickIncrement(x0, x1, tn);
                    if (double.IsFinite(step1))
                    {
                        if (step1 > 0)
                        {
                            x1 = (Math.Floor(x1 / step1) + 1) * step1;
                        }
                        else if (step1 < 0)
                        {
                            x1 = (Math.Ceiling(x1 * -step1) + 1) / -step1;
                        }
                    }
                }
                else
                {
                    tz = tz[..^1];
                }
            }
        }
        else
        {
            tz = tzr.Values;
        }

        // Remove any thresholds outside the domain.
        // Be careful not to mutate an array owned by the user!
        int m = tz.Length, a = 0, b = m;
        while (a < m && tz[a] <= x0) ++a;
        while (b > 0 && tz[b - 1] > x1) --b;
        if (a != 0 || b < m)
        {
            tz = a < b ? tz[a..b] : [];
            m = b - a;
        }

        var bins = new List<Bin<TDatum>>(Math.Max(m, 0) + 1);

        // Initialize bins.
        for (i = 0; i <= m; ++i)
        {
            bins.Add(new Bin<TDatum>
            {
                X0 = i > 0 ? tz[i - 1] : x0,
                X1 = i < m ? tz[i] : x1
            });
        }

        // Assign data to bins by value, ignoring any outside the domain.
        if (double.IsFinite(step))
        {
            if (step > 0)
            {
                for (i = 0; i < n; ++i)
                {
                    if (x0 <= (x = values[i]) && x <= x1)
                    {
                        bins[(int)Js.Min(m, Math.Floor((x - x0) / step))].Add(d[i]);
                    }
                }
            }
            else if (step < 0)
            {
                for (i = 0; i < n; ++i)
                {
                    if (x0 <= (x = values[i]) && x <= x1)
                    {
                        var j = (int)Math.Floor((x0 - x) * step);
                        bins[Math.Min(m, j + (j < tz.Length && tz[j] <= x ? 1 : 0))].Add(d[i]); // handle off-by-one due to rounding
                    }
                }
            }
        }
        else
        {
            for (i = 0; i < n; ++i)
            {
                if (x0 <= (x = values[i]) && x <= x1)
                {
                    bins[D3.Bisect(tz, x, 0, m)].Add(d[i]);
                }
            }
        }

        return bins;
    }

    /// <summary>Returns the value accessor, called as value(d, i, data).</summary>
    public Func<TDatum, int, IReadOnlyList<TDatum>, double> Value() => _value;

    /// <summary>Sets the value accessor (d) → number; null results count as missing (JS undefined). Returns this.</summary>
    public BinGenerator<TDatum> Value(Func<TDatum, double?> value)
    {
        _value = (d, _, _) => value(d) ?? double.NaN;
        return this;
    }

    /// <summary>Sets the value accessor (d, i) → number. Returns this.</summary>
    public BinGenerator<TDatum> Value(Func<TDatum, int, double?> value)
    {
        _value = (d, i, _) => value(d, i) ?? double.NaN;
        return this;
    }

    /// <summary>Sets the value accessor (d, i, data) → number. Returns this.</summary>
    public BinGenerator<TDatum> Value(Func<TDatum, int, IReadOnlyList<TDatum>, double> value)
    {
        _value = value;
        return this;
    }

    /// <summary>Sets the value accessor to a constant. Returns this.</summary>
    public BinGenerator<TDatum> Value(double value)
    {
        _value = (_, _, _) => value;
        return this;
    }

    /// <summary>Returns the domain accessor (default: <see cref="D3.Extent{T}(IEnumerable{T})"/>).</summary>
    public Func<double[], double?[]> Domain() => _domain;

    /// <summary>Sets the domain accessor, called with the array of values and returning [x0, x1]. Returns this.</summary>
    public BinGenerator<TDatum> Domain(Func<double[], double?[]> domain)
    {
        _domain = domain;
        return this;
    }

    /// <summary>Sets the domain accessor, called with the array of values and returning [x0, x1]. Returns this.</summary>
    public BinGenerator<TDatum> Domain(Func<double[], double[]> domain)
    {
        _domain = values => domain(values).Select(v => (double?)v).ToArray();
        return this;
    }

    /// <summary>Sets the domain to the constant [domain[0], domain[1]]. Returns this.</summary>
    public BinGenerator<TDatum> Domain(IReadOnlyList<double> domain)
    {
        var copy = new double?[] { domain[0], domain[1] };
        _domain = _ => copy;
        return this;
    }

    /// <summary>Returns the threshold generator, called as threshold(values, x0, x1) (default: Sturges’ formula).</summary>
    public Func<IReadOnlyList<double>, double, double, BinThresholds> Thresholds() => _threshold;

    /// <summary>Sets the threshold generator to a constant count of bins (approximate; nice uniform thresholds are used). Returns this.</summary>
    public BinGenerator<TDatum> Thresholds(double count)
    {
        _threshold = (_, _, _) => count;
        return this;
    }

    /// <summary>Sets the thresholds to the given values (copied). Returns this.</summary>
    public BinGenerator<TDatum> Thresholds(IEnumerable<double> thresholds)
    {
        var copy = thresholds.ToArray();
        _threshold = (_, _, _) => copy;
        return this;
    }

    /// <summary>Sets the threshold generator, threshold(values, x0, x1) returning a count or a double[] of thresholds (both convert implicitly to <see cref="BinThresholds"/>). Returns this.</summary>
    public BinGenerator<TDatum> Thresholds(Func<IReadOnlyList<double>, double, double, BinThresholds> threshold)
    {
        _threshold = threshold;
        return this;
    }

    /// <summary>Sets the threshold generator, threshold(values, x0, x1) returning a count (e.g. <c>D3.ThresholdSturges</c>, <c>D3.ThresholdScott</c>, <c>D3.ThresholdFreedmanDiaconis</c>). Returns this.</summary>
    public BinGenerator<TDatum> Thresholds(Func<IReadOnlyList<double>, double, double, double> threshold)
    {
        _threshold = (v, x0, x1) => threshold(v, x0, x1);
        return this;
    }

    /// <summary>Sets the threshold generator, threshold(values) returning a count . Returns this.</summary>
    public BinGenerator<TDatum> Thresholds(Func<IReadOnlyList<double>, double> threshold)
    {
        _threshold = (v, _, _) => threshold(v);
        return this;
    }

}

public static partial class D3
{
    /// <summary>Constructs a new bin generator for numbers with the default settings.</summary>
    public static BinGenerator<double> Bin() => new();

    /// <summary>
    /// Constructs a new bin generator for data of type <typeparamref name="TDatum"/>; the default value accessor
    /// coerces each datum to a number like JS <c>+d</c> (set <see cref="BinGenerator{TDatum}.Value(Func{TDatum, double?})"/>
    /// for objects).
    /// </summary>
    public static BinGenerator<TDatum> Bin<TDatum>() => new();

    /// <summary>Deprecated alias of <see cref="Bin()"/>.</summary>
    public static BinGenerator<double> Histogram() => Bin();

    /// <summary>Deprecated alias of <see cref="Bin{TDatum}()"/>.</summary>
    public static BinGenerator<TDatum> Histogram<TDatum>() => Bin<TDatum>();
}
