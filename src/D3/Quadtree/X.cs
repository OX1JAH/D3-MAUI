// Port of d3-quadtree/src/x.js
namespace D3Net;

public sealed partial class Quadtree<T>
{
    /// <summary>
    /// The default x-accessor, <c>d =&gt; d[0]</c>: reads element 0 when the datum is an
    /// <c>IReadOnlyList&lt;double&gt;</c> (e.g. <c>double[]</c>); otherwise NaN (JS reads undefined, which coerces
    /// to NaN and makes the point invalid).
    /// </summary>
    internal static double defaultX(T d)
    {
        return d is IReadOnlyList<double> l && l.Count > 0 ? l[0] : double.NaN;
    }

    /// <summary>Returns the current x-accessor, which defaults to <c>d =&gt; d[0]</c>.</summary>
    public Func<T, double> X() => _x;

    /// <summary>Sets the x-coordinate accessor and returns the quadtree.</summary>
    public Quadtree<T> X(Func<T, double> _)
    {
        _x = _;
        return this;
    }
}
