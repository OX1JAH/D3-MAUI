// Port of d3-quadtree/src/extent.js
namespace D3Net;

public sealed partial class Quadtree<T>
{
    /// <summary>
    /// Returns the quadtree's current extent <c>[[x0, y0], [x1, y1]]</c>, where x0 and y0 are the inclusive lower
    /// bounds and x1 and y1 are the inclusive upper bounds, or null if the quadtree has no extent.
    /// </summary>
    public double[][]? Extent()
    {
        return double.IsNaN(_x0) ? null : [[_x0, _y0], [_x1, _y1]];
    }

    /// <summary>
    /// Expands the quadtree to cover the specified points <c>[[x0, y0], [x1, y1]]</c> and returns the quadtree;
    /// equivalent to <c>Cover(x0, y0).Cover(x1, y1)</c>.
    /// </summary>
    public Quadtree<T> Extent(double[][] _)
    {
        return Cover(+_[0][0], +_[0][1]).Cover(+_[1][0], +_[1][1]);
    }
}
