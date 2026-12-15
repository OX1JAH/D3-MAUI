// Port of d3-quadtree/src/find.js
namespace D3Net;

public sealed partial class Quadtree<T>
{
    /// <summary>
    /// Returns the datum closest to the position ⟨x,y⟩ with the given search radius. If radius is null (JS
    /// null/undefined), it defaults to infinity. If there is no datum within the search area, returns default
    /// (null for reference types; JS undefined).
    /// </summary>
    public T? Find(double x, double y, double? radius = null)
    {
        T? data = default;
        double x0 = _x0,
            y0 = _y0,
            x1,
            y1,
            x2,
            y2,
            x3 = _x1,
            y3 = _y1;
        var quads = new List<QuadtreeQuad<T>>();
        QuadtreeNode<T>? node = _root;
        QuadtreeQuad<T> q;
        int i;
        double r;

        if (node != null) quads.Add(new QuadtreeQuad<T>(node, x0, y0, x3, y3));
        if (radius == null) r = double.PositiveInfinity;
        else
        {
            r = radius.Value;
            x0 = x - r; y0 = y - r;
            x3 = x + r; y3 = y + r;
            r *= r;
        }

        while (quads.Count > 0)
        {
            q = quads[^1];
            quads.RemoveAt(quads.Count - 1);

            // Stop searching if this quadrant can’t contain a closer node.
            if ((node = q.node) == null
                || (x1 = q.x0) > x3
                || (y1 = q.y0) > y3
                || (x2 = q.x1) < x0
                || (y2 = q.y1) < y0) continue;

            // Bisect the current quadrant.
            if (node.Length != 0)
            {
                double xm = (x1 + x2) / 2,
                    ym = (y1 + y2) / 2;

                quads.Add(new QuadtreeQuad<T>(node[3], xm, ym, x2, y2));
                quads.Add(new QuadtreeQuad<T>(node[2], x1, ym, xm, y2));
                quads.Add(new QuadtreeQuad<T>(node[1], xm, y1, x2, ym));
                quads.Add(new QuadtreeQuad<T>(node[0], x1, y1, xm, ym));

                // Visit the closest quadrant first.
                if ((i = (y >= ym ? 1 : 0) << 1 | (x >= xm ? 1 : 0)) != 0)
                {
                    q = quads[^1];
                    quads[^1] = quads[quads.Count - 1 - i];
                    quads[quads.Count - 1 - i] = q;
                }
            }

            // Visit this point. (Visiting coincident points isn’t necessary!)
            else
            {
                double dx = x - +_x(node.Data),
                    dy = y - +_y(node.Data),
                    d2 = dx * dx + dy * dy;
                if (d2 < r)
                {
                    var d = Math.Sqrt(r = d2);
                    x0 = x - d; y0 = y - d;
                    x3 = x + d; y3 = y + d;
                    data = node.Data;
                }
            }
        }

        return data;
    }
}
