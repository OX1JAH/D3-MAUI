// Port of d3-geo/src/path/string.js
using System.Text;

namespace D3Net;

/// <summary>
/// Renders a stream to an SVG path data string (JS <c>PathString</c>). The JS module keeps a cache for constant-radius
/// point circles in module-level variables (<c>cacheDigits</c>, <c>cacheAppend</c>, <c>cacheRadius</c>,
/// <c>cacheCircle</c>); here they are <see cref="ThreadStaticAttribute">thread-static</see>, so that each thread
/// behaves exactly like one JS realm (including d3's quirks when paths with different digits share the cache).
/// </summary>
internal sealed class GeoPathString : IGeoPathRenderStream
{
    // Simple caching for constant-radius points.
    [ThreadStatic] private static double? t_cacheDigits; // JS undefined = null
    [ThreadStatic] private static Appender? t_cacheAppend;
    [ThreadStatic] private static double? t_cacheRadius;
    [ThreadStatic] private static string? t_cacheCircle;

    /// <summary>A JS append function: <c>append</c> (K = null, no rounding) or a closure of <c>appendRound(digits)</c>.</summary>
    internal sealed class Appender(double? k)
    {
        private readonly double? _k = k;

        internal void Append(StringBuilder buffer, string s0, double v1, string s1, double v2, string s2)
        {
            buffer.Append(s0);
            buffer.Append(Format(v1)).Append(s1);
            buffer.Append(Format(v2)).Append(s2);
        }

        internal string Format(double x) => Js.NumberToString(_k is double k ? Js.Round(x * k) / k : x);
    }

    private static readonly Appender DefaultAppend = new(null);

    private readonly Appender _append;
    private double _radius;
    private StringBuilder _ = new();
    private double _line = double.NaN; // JS undefined
    private double _point = double.NaN; // JS undefined

    internal GeoPathString(double? digits)
    {
        _append = digits == null ? DefaultAppend : AppendRound(digits.Value);
        _radius = 4.5;
    }

    public void PointRadius(double _) => _radius = +_;

    public void PolygonStart() => _line = 0;

    public void PolygonEnd() => _line = double.NaN;

    public void LineStart() => _point = 0;

    public void LineEnd()
    {
        if (_line == 0) _.Append('Z');
        _point = double.NaN;
    }

    public void Point(double x, double y, double z = double.NaN)
    {
        switch (_point)
        {
            case 0:
                _append.Append(_, "M", x, ",", y, "");
                _point = 1;
                break;
            case 1:
                _append.Append(_, "L", x, ",", y, "");
                break;
            default:
                _append.Append(_, "M", x, ",", y, "");
                if (t_cacheRadius is not double cr || _radius != cr || _append != t_cacheAppend)
                {
                    double r = _radius;
                    var s = _;
                    _ = new StringBuilder(); // stash the old string so we can cache the circle path fragment
                    // this._append`m0,${r}a${r},${r} 0 1,1 0,${-2 * r}a${r},${r} 0 1,1 0,${2 * r}z`
                    _.Append("m0,").Append(_append.Format(r))
                        .Append('a').Append(_append.Format(r)).Append(',').Append(_append.Format(r))
                        .Append(" 0 1,1 0,").Append(_append.Format(-2 * r))
                        .Append('a').Append(_append.Format(r)).Append(',').Append(_append.Format(r))
                        .Append(" 0 1,1 0,").Append(_append.Format(2 * r)).Append('z');
                    t_cacheRadius = r;
                    t_cacheAppend = _append;
                    t_cacheCircle = _.ToString();
                    _ = s;
                }
                _.Append(t_cacheCircle);
                break;
        }
    }

    public void Sphere() => throw new InvalidOperationException("stream.sphere is not a function");

    public string? Result()
    {
        var result = _.ToString();
        _.Clear();
        return result.Length != 0 ? result : null;
    }

    private static Appender AppendRound(double digits)
    {
        double d = Math.Floor(digits);
        if (!(d >= 0)) throw new ArgumentOutOfRangeException(null, $"invalid digits: {Js.NumberToString(digits)}");
        if (d > 15) return DefaultAppend;
        if (t_cacheDigits is not double cd || d != cd)
        {
            double k = Js.Pow(10, d);
            t_cacheDigits = d;
            t_cacheAppend = new Appender(k);
        }
        return t_cacheAppend!;
    }
}
