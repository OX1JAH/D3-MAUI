// Port of d3-quadtree/src/visit.js
namespace D3Net;

public sealed partial class Quadtree<T>
{
    /// <summary>
    /// Visits each node in the quadtree in pre-order traversal, invoking the specified callback with arguments
    /// node, x0, y0, x1, y1 for each node, where node is the node being visited, x0 and y0 are the lower bounds of
    /// the node, and x1 and y1 are the upper bounds, and returns the quadtree. If the callback returns true for a
    /// given node, then the children of that node are not visited; otherwise, all child nodes are visited.
    /// </summary>
    public Quadtree<T> Visit(Func<QuadtreeNode<T>, double, double, double, double, bool> callback)
    {
        var quads = new List<QuadtreeQuad<T>>();
        QuadtreeQuad<T> q;
        QuadtreeNode<T>? node = _root, child;
        double x0, y0, x1, y1;
        if (node != null) quads.Add(new QuadtreeQuad<T>(node, _x0, _y0, _x1, _y1));
        while (quads.Count > 0)
        {
            q = quads[^1];
            quads.RemoveAt(quads.Count - 1);
            if (!callback(node = q.node!, x0 = q.x0, y0 = q.y0, x1 = q.x1, y1 = q.y1) && node.Length != 0)
            {
                double xm = (x0 + x1) / 2, ym = (y0 + y1) / 2;
                if ((child = node[3]) != null) quads.Add(new QuadtreeQuad<T>(child, xm, ym, x1, y1));
                if ((child = node[2]) != null) quads.Add(new QuadtreeQuad<T>(child, x0, ym, xm, y1));
                if ((child = node[1]) != null) quads.Add(new QuadtreeQuad<T>(child, xm, y0, x1, ym));
                if ((child = node[0]) != null) quads.Add(new QuadtreeQuad<T>(child, x0, y0, xm, ym));
            }
        }
        return this;
    }

    /// <summary>
    /// Visits each node in pre-order traversal like <see cref="Visit(Func{QuadtreeNode{T}, double, double, double, double, bool})"/>,
    /// with a callback that never prunes (a JS callback returning undefined).
    /// </summary>
    public Quadtree<T> Visit(Action<QuadtreeNode<T>, double, double, double, double> callback)
    {
        return Visit((node, x0, y0, x1, y1) => { callback(node, x0, y0, x1, y1); return false; });
    }
}
