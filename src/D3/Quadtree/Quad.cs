// Port of d3-quadtree/src/quad.js
namespace D3Net;

/// <summary>A quadrant on the traversal stack: a node and its bounds (d3-quadtree/src/quad.js).</summary>
internal readonly struct QuadtreeQuad<T>(QuadtreeNode<T>? node, double x0, double y0, double x1, double y1)
{
    public readonly QuadtreeNode<T>? node = node;
    public readonly double x0 = x0;
    public readonly double y0 = y0;
    public readonly double x1 = x1;
    public readonly double y1 = y1;
}
