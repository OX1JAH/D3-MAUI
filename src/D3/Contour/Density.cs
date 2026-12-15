// Port of d3-contour/src/density.js
namespace D3Net;

/// <summary>
/// The function returned by <see cref="ContourDensity{T}.Contours(IEnumerable{T})"/>: computes the density contour
/// for a given threshold over a grid of densities computed once. Call it with <see cref="Invoke(double)"/>.
/// </summary>
public sealed class ContourDensityContours
{
    private readonly Func<double, ContourMultiPolygon> _contour;
    private readonly Func<double> _max;

    internal ContourDensityContours(Func<double, ContourMultiPolygon> contour, Func<double> max)
    {
        _contour = contour;
        _max = max;
    }

    /// <summary>
    /// Returns the contour MultiPolygon for the given density threshold; its <see cref="ContourMultiPolygon.Value"/>
    /// is exactly the given threshold.
    /// </summary>
    public ContourMultiPolygon Invoke(double value) => _contour(value);

    /// <summary>The maximum density of the grid (in points per square pixel), computed on access.</summary>
    public double Max => _max();
}

/// <summary>
/// A density contour generator (<c>d3.contourDensity()</c>): estimates the two-dimensional density of points with
/// a Gaussian kernel and returns contour polygons of the density. Call it with <see cref="Invoke(IEnumerable{T})"/>.
/// </summary>
public sealed class ContourDensity<T>
{
    private Func<T, int, IEnumerable<T>, double> _x = DefaultX,
        _y = DefaultY,
        _weight = DefaultWeight;
    private double _dx = 960,
        _dy = 500,
        _r = 20, // blur radius
        _k = 2, // log2(grid cell size)
        _o, // grid offset, to pad for blur
        _n, // grid width
        _m; // grid height
    private Func<float[], ContourThresholds> _threshold = ContourConstant.Constant<float[], ContourThresholds>(20);

    internal ContourDensity()
    {
        _o = _r * 3;
        _n = Js.ShiftRight(_dx + _o * 2, _k);
        _m = Js.ShiftRight(_dy + _o * 2, _k);
    }

    private static double DefaultX(T d, int i, IEnumerable<T> data)
    {
        return d is IReadOnlyList<double> p ? (p.Count > 0 ? p[0] : double.NaN) : double.NaN;
    }

    private static double DefaultY(T d, int i, IEnumerable<T> data)
    {
        return d is IReadOnlyList<double> p ? (p.Count > 1 ? p[1] : double.NaN) : double.NaN;
    }

    private static double DefaultWeight(T d, int i, IEnumerable<T> data)
    {
        return 1;
    }

    private float[] Grid(IEnumerable<T> data)
    {
        int n = (int)_n, m = (int)_m;
        var values = new float[n * m];
        double pow2k = Js.Pow(2, -_k);
        int i = -1;

        foreach (var d in data)
        {
            double xi = (_x(d, ++i, data) + _o) * pow2k,
                yi = (_y(d, i, data) + _o) * pow2k,
                wi = +_weight(d, i, data);
            if (wi != 0 && !double.IsNaN(wi) && xi >= 0 && xi < _n && yi >= 0 && yi < _m)
            {
                double x0 = Math.Floor(xi),
                    y0 = Math.Floor(yi),
                    xt = xi - x0 - 0.5,
                    yt = yi - y0 - 0.5;
                Add(values, x0 + y0 * _n, (1 - xt) * (1 - yt) * wi);
                Add(values, x0 + 1 + y0 * _n, xt * (1 - yt) * wi);
                Add(values, x0 + 1 + (y0 + 1) * _n, xt * yt * wi);
                Add(values, x0 + (y0 + 1) * _n, (1 - xt) * yt * wi);
            }
        }

        D3.Blur2(new BlurData<float>(values, n, m), _r * pow2k);
        return values;
    }

    // Float32Array `values[i] += v`: the sum is computed in double and rounded to float; out-of-range writes are
    // ignored.
    private static void Add(float[] values, double index, double v)
    {
        if (index >= 0 && index < values.Length)
        {
            var i = (int)index;
            values[i] = (float)(values[i] + v);
        }
    }

    /// <summary>
    /// Estimates the density contours for the given array of data, returning an array of MultiPolygon geometry
    /// objects whose <see cref="ContourMultiPolygon.Value"/> is the density (points per square pixel) of that contour.
    /// </summary>
    public List<ContourMultiPolygon> Invoke(IEnumerable<T> data)
    {
        var values = Grid(data);
        var tzr = _threshold(values);
        double pow4k = Js.Pow(2, 2 * _k);
        double[] tz;

        // Convert number of thresholds into uniform thresholds.
        if (tzr.Values is null)
        {
            tz = D3.Ticks(double.Epsilon /* Number.MIN_VALUE */, (D3.Max(values) ?? double.NaN) / pow4k, tzr.Count);
        }
        else
        {
            tz = tzr.Values;
        }

        var result = new D3Net.Contours()
            .Size([_n, _m])
            .Thresholds(tz.Select(d => d * pow4k).ToArray())
            .Invoke(values);
        for (var i = 0; i < result.Count; ++i)
        {
            var c = result[i];
            c.Value = +tz[i];
            result[i] = Transform(c);
        }
        return result;
    }

    /// <summary>
    /// Returns a <see cref="ContourDensityContours"/> for the given data: a function computing the contour for any
    /// threshold over a density grid computed once, with a <see cref="ContourDensityContours.Max"/> property (the
    /// maximum density).
    /// </summary>
    public ContourDensityContours Contours(IEnumerable<T> data)
    {
        var values = Grid(data);
        var contours = new D3Net.Contours().Size([_n, _m]);
        double pow4k = Js.Pow(2, 2 * _k);
        ContourMultiPolygon Contour(double value)
        {
            value = +value;
            var c = Transform(contours.Contour(values, value * pow4k));
            c.Value = value; // preserve exact threshold value
            return c;
        }
        return new ContourDensityContours(Contour, () => (D3.Max(values) ?? double.NaN) / pow4k);
    }

    private ContourMultiPolygon Transform(ContourMultiPolygon geometry)
    {
        geometry.Coordinates.ForEach(TransformPolygon);
        return geometry;
    }

    private void TransformPolygon(List<List<double[]>> coordinates)
    {
        coordinates.ForEach(TransformRing);
    }

    private void TransformRing(List<double[]> coordinates)
    {
        coordinates.ForEach(TransformPoint);
    }

    // TODO Optimize.
    private void TransformPoint(double[] coordinates)
    {
        coordinates[0] = coordinates[0] * Js.Pow(2, _k) - _o;
        coordinates[1] = coordinates[1] * Js.Pow(2, _k) - _o;
    }

    private ContourDensity<T> Resize()
    {
        _o = _r * 3;
        _n = Js.ShiftRight(_dx + _o * 2, _k);
        _m = Js.ShiftRight(_dy + _o * 2, _k);
        return this;
    }

    /// <summary>Returns the current x-coordinate accessor (by default <c>d => d[0]</c>).</summary>
    public Func<T, int, IEnumerable<T>, double> X() => _x;

    /// <summary>Sets the x-coordinate accessor.</summary>
    public ContourDensity<T> X(Func<T, double> x) => X((d, i, data) => x(d));

    /// <summary>Sets the x-coordinate accessor (datum, index).</summary>
    public ContourDensity<T> X(Func<T, int, double> x) => X((d, i, data) => x(d, i));

    /// <summary>Sets the x-coordinate accessor (datum, index, data).</summary>
    public ContourDensity<T> X(Func<T, int, IEnumerable<T>, double> x)
    {
        _x = x;
        return this;
    }

    /// <summary>Sets the x-coordinate to a constant.</summary>
    public ContourDensity<T> X(double x) => X(ContourDensityConstant.Constant<T>(+x));

    /// <summary>Returns the current y-coordinate accessor (by default <c>d => d[1]</c>).</summary>
    public Func<T, int, IEnumerable<T>, double> Y() => _y;

    /// <summary>Sets the y-coordinate accessor.</summary>
    public ContourDensity<T> Y(Func<T, double> y) => Y((d, i, data) => y(d));

    /// <summary>Sets the y-coordinate accessor (datum, index).</summary>
    public ContourDensity<T> Y(Func<T, int, double> y) => Y((d, i, data) => y(d, i));

    /// <summary>Sets the y-coordinate accessor (datum, index, data).</summary>
    public ContourDensity<T> Y(Func<T, int, IEnumerable<T>, double> y)
    {
        _y = y;
        return this;
    }

    /// <summary>Sets the y-coordinate to a constant.</summary>
    public ContourDensity<T> Y(double y) => Y(ContourDensityConstant.Constant<T>(+y));

    /// <summary>Returns the current point weight accessor (by default the constant 1).</summary>
    public Func<T, int, IEnumerable<T>, double> Weight() => _weight;

    /// <summary>Sets the point weight accessor.</summary>
    public ContourDensity<T> Weight(Func<T, double> weight) => Weight((d, i, data) => weight(d));

    /// <summary>Sets the point weight accessor (datum, index).</summary>
    public ContourDensity<T> Weight(Func<T, int, double> weight) => Weight((d, i, data) => weight(d, i));

    /// <summary>Sets the point weight accessor (datum, index, data).</summary>
    public ContourDensity<T> Weight(Func<T, int, IEnumerable<T>, double> weight)
    {
        _weight = weight;
        return this;
    }

    /// <summary>Sets the point weight to a constant.</summary>
    public ContourDensity<T> Weight(double weight) => Weight(ContourDensityConstant.Constant<T>(+weight));

    /// <summary>Returns the current size [width, height] (default [960, 500]).</summary>
    public double[] Size() => [_dx, _dy];

    /// <summary>Sets the size [width, height]; throws "invalid size" if either is negative or NaN.</summary>
    public ContourDensity<T> Size(IReadOnlyList<double> size)
    {
        double _0 = +size[0], _1 = +size[1];
        if (!(_0 >= 0 && _1 >= 0)) throw new ArgumentException("invalid size");
        _dx = _0; _dy = _1;
        return Resize();
    }

    /// <summary>Returns the current cell size (a power of two, default 4).</summary>
    public double CellSize() => Js.ShiftLeft(1, _k);

    /// <summary>
    /// Sets the size of individual cells in the underlying grid, floored to the nearest power of two; throws
    /// "invalid cell size" if less than 1 or NaN.
    /// </summary>
    public ContourDensity<T> CellSize(double cellSize)
    {
        if (!((cellSize = +cellSize) >= 1)) throw new ArgumentException("invalid cell size");
        _k = Math.Floor(Js.Log(cellSize) / 0.6931471805599453 /* Math.LN2 */);
        return Resize();
    }

    /// <summary>Returns the current threshold generator (by default the constant count 20).</summary>
    public Func<float[], ContourThresholds> Thresholds() => _threshold;

    /// <summary>Sets the threshold generator to a function of the density grid (a Float32Array of densities).</summary>
    public ContourDensity<T> Thresholds(Func<float[], ContourThresholds> thresholds)
    {
        _threshold = thresholds;
        return this;
    }

    /// <summary>Sets the threshold generator to a constant count of uniform thresholds.</summary>
    public ContourDensity<T> Thresholds(double count)
    {
        _threshold = ContourConstant.Constant<float[], ContourThresholds>(count);
        return this;
    }

    /// <summary>Sets the thresholds (densities in points per square pixel) to (a copy of) the given values.</summary>
    public ContourDensity<T> Thresholds(IEnumerable<double> thresholds)
    {
        _threshold = ContourConstant.Constant<float[], ContourThresholds>(ContourArray.Slice(thresholds));
        return this;
    }

    /// <summary>Returns the current bandwidth (the standard deviation of the Gaussian kernel, default about 20.5).</summary>
    public double Bandwidth() => Math.Sqrt(_r * (_r + 1));

    /// <summary>Sets the bandwidth (standard deviation of the Gaussian kernel); throws "invalid bandwidth" if negative or NaN.</summary>
    public ContourDensity<T> Bandwidth(double bandwidth)
    {
        if (!((bandwidth = +bandwidth) >= 0)) throw new ArgumentException("invalid bandwidth");
        _r = (Math.Sqrt(4 * bandwidth * bandwidth + 1) - 1) / 2;
        return Resize();
    }
}

internal static class ContourDensityConstant
{
    /// <summary>constant(x) as a (d, i, data) accessor.</summary>
    public static Func<T, int, IEnumerable<T>, double> Constant<T>(double x) => (d, i, data) => x;
}

public static partial class D3
{
    /// <summary>
    /// Constructs a new density estimator with the default settings for points given as <c>[x, y]</c> arrays.
    /// </summary>
    public static ContourDensity<double[]> ContourDensity() => new();

    /// <summary>
    /// Constructs a new density estimator for data of type <typeparamref name="T"/>; set the
    /// <see cref="ContourDensity{T}.X(Func{T, double})"/> and <see cref="ContourDensity{T}.Y(Func{T, double})"/>
    /// accessors unless the data are lists of numbers.
    /// </summary>
    public static ContourDensity<T> ContourDensity<T>() => new();
}
