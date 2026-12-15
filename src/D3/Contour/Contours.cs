// Port of d3-contour/src/contours.js
namespace D3Net;

/// <summary>
/// A GeoJSON MultiPolygon geometry object, as produced by the contour generators: <c>{type: "MultiPolygon", value,
/// coordinates}</c>. <see cref="Coordinates"/> is a list of polygons; each polygon is a list of rings (the first is
/// the exterior ring, any others are holes); each ring is a closed list of <c>[x, y]</c> points (the first and last
/// points are equal).
/// </summary>
public sealed class ContourMultiPolygon : IGeoJsonMultiPolygon
{
    /// <summary>Creates a MultiPolygon geometry with the given threshold value and coordinates.</summary>
    public ContourMultiPolygon(double value, List<List<List<double[]>>> coordinates)
    {
        Value = value;
        Coordinates = coordinates;
    }

    /// <summary>The GeoJSON geometry type, always <c>"MultiPolygon"</c>.</summary>
    public string Type => "MultiPolygon";

    /// <summary>The threshold value this contour represents (the density per square pixel for density contours).</summary>
    public double Value { get; set; }

    /// <summary>The polygons → rings → <c>[x, y]</c> points.</summary>
    public List<List<List<double[]>>> Coordinates { get; }
}

/// <summary>
/// What a threshold function returns: either a count (a suggested number of uniformly-spaced, nicely-rounded
/// thresholds, JS any non-array value) or an explicit array of threshold values. Converts implicitly from
/// <see cref="double"/> and <c>double[]</c>.
/// </summary>
public readonly struct ContourThresholds
{
    private ContourThresholds(double count, double[]? values)
    {
        Count = count;
        Values = values;
    }

    /// <summary>The suggested count when <see cref="Values"/> is null (NaN otherwise).</summary>
    public double Count { get; }

    /// <summary>The explicit thresholds (JS <c>Array.isArray(tz)</c>), or null for a count.</summary>
    public double[]? Values { get; }

    /// <summary>A count of thresholds.</summary>
    public static implicit operator ContourThresholds(double count) => new(count, null);

    /// <summary>An explicit array of thresholds.</summary>
    public static implicit operator ContourThresholds(double[] values) => new(double.NaN, values);
}

/// <summary>
/// A contour generator (<c>d3.contours()</c>): computes contour polygons by applying marching squares to a
/// rectangular grid of numeric values. Call it with <see cref="Invoke(IReadOnlyList{double})"/>.
/// </summary>
public sealed class Contours
{
    private static readonly double[][][][] Cases =
    [
        [],
        [[[1.0, 1.5], [0.5, 1.0]]],
        [[[1.5, 1.0], [1.0, 1.5]]],
        [[[1.5, 1.0], [0.5, 1.0]]],
        [[[1.0, 0.5], [1.5, 1.0]]],
        [[[1.0, 1.5], [0.5, 1.0]], [[1.0, 0.5], [1.5, 1.0]]],
        [[[1.0, 0.5], [1.0, 1.5]]],
        [[[1.0, 0.5], [0.5, 1.0]]],
        [[[0.5, 1.0], [1.0, 0.5]]],
        [[[1.0, 1.5], [1.0, 0.5]]],
        [[[0.5, 1.0], [1.0, 0.5]], [[1.5, 1.0], [1.0, 1.5]]],
        [[[1.5, 1.0], [1.0, 0.5]]],
        [[[0.5, 1.0], [1.5, 1.0]]],
        [[[1.0, 1.5], [1.5, 1.0]]],
        [[[0.5, 1.0], [1.0, 1.5]]],
        []
    ];

    private static readonly Func<IReadOnlyList<double?>, ContourThresholds> DefaultThreshold =
        values => D3.ThresholdSturges(values.Select(v => v ?? double.NaN));

    private double _dx = 1,
        _dy = 1;
    private Func<IReadOnlyList<double?>, ContourThresholds> _threshold = DefaultThreshold;
    private Action<List<double[]>, ContourValues, double> _smooth;

    internal Contours()
    {
        _smooth = SmoothLinear;
    }

    /// <summary>
    /// Computes the contours for the given array of values (row-major, length width × height), returning an array of
    /// MultiPolygon geometry objects, one per threshold, in ascending threshold order.
    /// </summary>
    public List<ContourMultiPolygon> Invoke(IReadOnlyList<double> values) => Invoke(ContourValues.Of(values));

    /// <summary>
    /// Computes the contours for the given array of values; null (JS null) is treated as missing, like NaN.
    /// </summary>
    public List<ContourMultiPolygon> Invoke(IReadOnlyList<double?> values) => Invoke(ContourValues.Of(values));

    /// <summary>Computes the contours for the given array of values (JS Float32Array).</summary>
    public List<ContourMultiPolygon> Invoke(IReadOnlyList<float> values) => Invoke(ContourValues.Of(values));

    private List<ContourMultiPolygon> Invoke(ContourValues values)
    {
        var tzr = _threshold(values);
        List<double> tz;

        // Convert number of thresholds into uniform thresholds.
        if (tzr.Values is null)
        {
            var count = tzr.Count;
            var e0 = D3.Extent(values, (double? x) => Finite(x));
            double e_0 = e0[0] ?? double.NaN, e_1 = e0[1] ?? double.NaN;
            var nice = D3.Nice(e_0, e_1, count);
            tz = [.. D3.Ticks(nice[0], nice[1], count)];
            while (tz.Count > 0 && tz[tz.Count - 1] >= e_1) tz.RemoveAt(tz.Count - 1);
            while (tz.Count > 1 && tz[1] < e_0) tz.RemoveAt(0);
        }
        else
        {
            tz = [.. tzr.Values];
            Js.StableSort(tz, ContourAscending.Ascending);
        }

        return tz.Select(value => Contour(values, value)).ToList();
    }

    /// <summary>
    /// Computes a single contour, returning a MultiPolygon geometry object representing the area where the input
    /// values are greater than or equal to the given threshold value.
    /// </summary>
    /// <exception cref="ArgumentException">"invalid value: NaN" if value is NaN.</exception>
    public ContourMultiPolygon Contour(IReadOnlyList<double> values, double value) => Contour(ContourValues.Of(values), value);

    /// <summary>Computes a single contour; null values (JS null) are treated as missing.</summary>
    public ContourMultiPolygon Contour(IReadOnlyList<double?> values, double value) => Contour(ContourValues.Of(values), value);

    /// <summary>Computes a single contour of Float32Array-like values.</summary>
    public ContourMultiPolygon Contour(IReadOnlyList<float> values, double value) => Contour(ContourValues.Of(values), value);

    /// <summary>Computes a single contour; a null threshold (JS null/undefined) throws "invalid value: …".</summary>
    public ContourMultiPolygon Contour(IReadOnlyList<double> values, double? value) => Contour(ContourValues.Of(values), value);

    /// <summary>Computes a single contour; a null threshold (JS null/undefined) throws "invalid value: …".</summary>
    public ContourMultiPolygon Contour(IReadOnlyList<double?> values, double? value) => Contour(ContourValues.Of(values), value);

    private ContourMultiPolygon Contour(ContourValues values, double? value)
    {
        if (value is null) throw new ArgumentException("invalid value: undefined");
        return Contour(values, value.Value);
    }

    // Accumulate, smooth contour rings, assign holes to exterior rings.
    // Based on https://github.com/mbostock/shapefile/blob/v0.6.2/shp/polygon.js
    private ContourMultiPolygon Contour(ContourValues values, double value)
    {
        double v = value;
        if (double.IsNaN(v)) throw new ArgumentException("invalid value: " + Js.NumberToString(value));

        var polygons = new List<List<List<double[]>>>();
        var holes = new List<List<double[]>>();

        Isorings(values, v, ring =>
        {
            _smooth(ring, values, v);
            if (ContourArea.Area(ring) > 0) polygons.Add([ring]);
            else holes.Add(ring);
        });

        foreach (var hole in holes)
        {
            for (int i = 0, n = polygons.Count; i < n; ++i)
            {
                List<List<double[]>> polygon;
                if (ContourContains.Contains((polygon = polygons[i])[0], hole) != -1)
                {
                    polygon.Add(hole);
                    break;
                }
            }
        }

        return new ContourMultiPolygon(value, polygons);
    }

    private sealed class Fragment(double start, double end, List<double[]> ring)
    {
        public double Start = start;
        public double End = end;
        public readonly List<double[]> Ring = ring;
    }

    // Marching squares with isolines stitched into rings.
    // Based on https://github.com/topojson/topojson-client/blob/v3.0.0/src/stitch.js
    private void Isorings(ContourValues values, double value, Action<List<double[]>> callback)
    {
        var fragmentByStart = new Dictionary<double, Fragment>();
        var fragmentByEnd = new Dictionary<double, Fragment>();
        long dx = (long)_dx, dy = (long)_dy;
        long x, y;
        bool t0, t1, t2, t3;

        // Special case for the first row (y = -1, t2 = t3 = 0).
        x = y = -1;
        t1 = values.Above(0, value);
        Stitch(Cases[B(t1) << 1]);
        while (++x < dx - 1)
        {
            t0 = t1; t1 = values.Above(x + 1, value);
            Stitch(Cases[B(t0) | B(t1) << 1]);
        }
        Stitch(Cases[B(t1) << 0]);

        // General case for the intermediate rows.
        while (++y < dy - 1)
        {
            x = -1;
            t1 = values.Above(y * dx + dx, value);
            t2 = values.Above(y * dx, value);
            Stitch(Cases[B(t1) << 1 | B(t2) << 2]);
            while (++x < dx - 1)
            {
                t0 = t1; t1 = values.Above(y * dx + dx + x + 1, value);
                t3 = t2; t2 = values.Above(y * dx + x + 1, value);
                Stitch(Cases[B(t0) | B(t1) << 1 | B(t2) << 2 | B(t3) << 3]);
            }
            Stitch(Cases[B(t1) | B(t2) << 3]);
        }

        // Special case for the last row (y = dy - 1, t0 = t1 = 0).
        x = -1;
        t2 = values.GreaterOrEqual(y * dx, value);
        Stitch(Cases[B(t2) << 2]);
        while (++x < dx - 1)
        {
            t3 = t2; t2 = values.Above(y * dx + x + 1, value);
            Stitch(Cases[B(t2) << 2 | B(t3) << 3]);
        }
        Stitch(Cases[B(t2) << 3]);

        void Stitch(double[][][] lines)
        {
            foreach (var line in lines)
            {
                double[] start = [line[0][0] + x, line[0][1] + y],
                    end = [line[1][0] + x, line[1][1] + y];
                double startIndex = Index(start),
                    endIndex = Index(end);
                if (fragmentByEnd.TryGetValue(startIndex, out var f))
                {
                    if (fragmentByStart.TryGetValue(endIndex, out var g))
                    {
                        fragmentByEnd.Remove(f.End);
                        fragmentByStart.Remove(g.Start);
                        if (f == g)
                        {
                            f.Ring.Add(end);
                            callback(f.Ring);
                        }
                        else
                        {
                            fragmentByStart[f.Start] = fragmentByEnd[g.End] = new Fragment(f.Start, g.End, [.. f.Ring, .. g.Ring]);
                        }
                    }
                    else
                    {
                        fragmentByEnd.Remove(f.End);
                        f.Ring.Add(end);
                        fragmentByEnd[f.End = endIndex] = f;
                    }
                }
                else if (fragmentByStart.TryGetValue(endIndex, out f))
                {
                    if (fragmentByEnd.TryGetValue(startIndex, out var g))
                    {
                        fragmentByStart.Remove(f.Start);
                        fragmentByEnd.Remove(g.End);
                        if (f == g)
                        {
                            f.Ring.Add(end);
                            callback(f.Ring);
                        }
                        else
                        {
                            fragmentByStart[g.Start] = fragmentByEnd[f.End] = new Fragment(g.Start, f.End, [.. g.Ring, .. f.Ring]);
                        }
                    }
                    else
                    {
                        fragmentByStart.Remove(f.Start);
                        f.Ring.Insert(0, start);
                        fragmentByStart[f.Start = startIndex] = f;
                    }
                }
                else
                {
                    fragmentByStart[startIndex] = fragmentByEnd[endIndex] = new Fragment(startIndex, endIndex, [start, end]);
                }
            }
        }
    }

    private static int B(bool t) => t ? 1 : 0;

    private double Index(double[] point)
    {
        return point[0] * 2 + point[1] * (_dx + 1) * 4;
    }

    private void SmoothLinear(List<double[]> ring, ContourValues values, double value)
    {
        long dx = (long)_dx;
        foreach (var point in ring)
        {
            double x = point[0],
                y = point[1];
            long xt = Js.ToInt32(x),
                yt = Js.ToInt32(y);
            double v1 = values.Valid(yt * dx + xt);
            if (x > 0 && x < _dx && xt == x)
            {
                point[0] = Smooth1(x, values.Valid(yt * dx + xt - 1), v1, value);
            }
            if (y > 0 && y < _dy && yt == y)
            {
                point[1] = Smooth1(y, values.Valid((yt - 1) * dx + xt), v1, value);
            }
        }
    }

    /// <summary>Returns the expected size [width, height] of input value arrays.</summary>
    public double[] Size() => [_dx, _dy];

    /// <summary>
    /// Sets the expected size of input value arrays to [width, height] (each floored); throws "invalid size" if
    /// either is negative or NaN.
    /// </summary>
    public Contours Size(IReadOnlyList<double> size)
    {
        double _0 = Math.Floor(size[0]), _1 = Math.Floor(size[1]);
        if (!(_0 >= 0 && _1 >= 0)) throw new ArgumentException("invalid size");
        _dx = _0; _dy = _1;
        return this;
    }

    /// <summary>Returns the current threshold generator (by default Sturges’ formula).</summary>
    public Func<IReadOnlyList<double?>, ContourThresholds> Thresholds() => _threshold;

    /// <summary>Sets the threshold generator to a function computing the count or the thresholds from the values.</summary>
    public Contours Thresholds(Func<IReadOnlyList<double?>, ContourThresholds> thresholds)
    {
        _threshold = thresholds;
        return this;
    }

    /// <summary>Sets the threshold generator to a constant count: approximately count uniform, nicely-rounded thresholds.</summary>
    public Contours Thresholds(double count)
    {
        _threshold = ContourConstant.Constant<IReadOnlyList<double?>, ContourThresholds>(count);
        return this;
    }

    /// <summary>Sets the thresholds to (a copy of) the given values.</summary>
    public Contours Thresholds(IEnumerable<double> thresholds)
    {
        _threshold = ContourConstant.Constant<IReadOnlyList<double?>, ContourThresholds>(ContourArray.Slice(thresholds));
        return this;
    }

    /// <summary>Returns whether contour polygons are smoothed using linear interpolation (default true).</summary>
    public bool Smooth() => _smooth == (Action<List<double[]>, ContourValues, double>)SmoothLinear;

    /// <summary>Sets whether contour polygons are smoothed using linear interpolation.</summary>
    public Contours Smooth(bool smooth)
    {
        _smooth = smooth ? SmoothLinear : ContourNoop.Noop;
        return this;
    }

    // When computing the extent, ignore infinite values (as well as invalid ones).
    private static double? Finite(double? x)
    {
        return x is null || double.IsFinite(x.Value) ? x : double.NaN;
    }

    private static double Smooth1(double x, double v0, double v1, double value)
    {
        double a = value - v0;
        double b = v1 - v0;
        double d = double.IsFinite(a) || double.IsFinite(b) ? a / b : Js.Sign(a) / Js.Sign(b);
        return double.IsNaN(d) ? x : x + d - 0.5;
    }
}

public static partial class D3
{
    /// <summary>
    /// Constructs a new contour generator with the default settings (size [1, 1], Sturges’ thresholds, smoothing on).
    /// </summary>
    public static Contours Contours() => new();
}
