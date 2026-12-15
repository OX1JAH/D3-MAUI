// Port of d3-quadtree/src/y.js
namespace D3Net;

public sealed partial class Quadtree<T>
{
    /// <summary>
    /// The default y-accessor, <c>d =&gt; d[1]</c>: reads element 1 when the datum is an
    /// <c>IReadOnlyList&lt;double&gt;</c> (e.g. <c>double[]</c>); otherwise NaN (JS reads undefined, which coerces
    /// to NaN and makes the point invalid).
    /// </summary>
    internal static double defaultY(T d)
    {
        return d is IReadOnlyList<double> l && l.Count > 1 ? l[1] : double.NaN;
    }

    /// <summary>Returns the current y-accessor, which defaults to <c>d =&gt; d[1]</c>.</summary>
    public Func<T, double> Y() => _y;

    /// <summary>Sets the y-coordinate accessor and returns the quadtree.</summary>
    public Quadtree<T> Y(Func<T, double> _)
    {
        _y = _;
        return this;
    }
}
