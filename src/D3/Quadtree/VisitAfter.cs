// Port of d3-quadtree/src/visitAfter.js
namespace D3Net;

public sealed partial class Quadtree<T>
{
    /// <summary>
    /// Visits each node in the quadtree in post-order traversal, invoking the specified callback with arguments
    /// node, x0, y0, x1, y1 for each node, and returns the quadtree.
    /// </summary>
    public Quadtree<T> VisitAfter(Action<QuadtreeNode<T>, double, double, double, double> callback)
    {
        var quads = new List<QuadtreeQuad<T>>();
        var next = new List<QuadtreeQuad<T>>();
        QuadtreeQuad<T> q;
        if (_root != null) quads.Add(new QuadtreeQuad<T>(_root, _x0, _y0, _x1, _y1));
        while (quads.Count > 0)
        {
            q = quads[^1];
            quads.RemoveAt(quads.Count - 1);
            var node = q.node!;
            if (node.Length != 0)
            {
                QuadtreeNode<T>? child;
                double x0 = q.x0, y0 = q.y0, x1 = q.x1, y1 = q.y1, xm = (x0 + x1) / 2, ym = (y0 + y1) / 2;
                if ((child = node[0]) != null) quads.Add(new QuadtreeQuad<T>(child, x0, y0, xm, ym));
                if ((child = node[1]) != null) quads.Add(new QuadtreeQuad<T>(child, xm, y0, x1, ym));
                if ((child = node[2]) != null) quads.Add(new QuadtreeQuad<T>(child, x0, ym, xm, y1));
                if ((child = node[3]) != null) quads.Add(new QuadtreeQuad<T>(child, xm, ym, x1, y1));
            }
            next.Add(q);
        }
        while (next.Count > 0)
        {
            q = next[^1];
            next.RemoveAt(next.Count - 1);
            callback(q.node!, q.x0, q.y0, q.x1, q.y1);
        }
        return this;
    }
}
