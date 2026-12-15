// Port of d3-hierarchy/src/pack/siblings.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Packs the specified circles (each with R), assigning X and Y so that the circles are tangent and do not
    /// overlap, with the enclosing circle centered at the origin. Returns the same collection. The shuffle uses the
    /// module's deterministic LCG. Port of <c>d3.packSiblings(circles)</c>.
    /// </summary>
    public static TList PackSiblings<TList>(TList circles) where TList : IEnumerable<IPackCircle>
    {
        PackSiblingsMath.PackSiblingsRandom(circles, HierarchyLcg.Create());
        return circles;
    }
}

internal static class PackSiblingsMath
{
    private static void Place(IPackCircle b, IPackCircle a, IPackCircle c)
    {
        double dx = b.X - a.X, x, a2,
            dy = b.Y - a.Y, y, b2,
            d2 = dx * dx + dy * dy;
        if (Js.Truthy(d2))
        {
            a2 = a.R + c.R; a2 *= a2;
            b2 = b.R + c.R; b2 *= b2;
            if (a2 > b2)
            {
                x = (d2 + b2 - a2) / (2 * d2);
                y = Math.Sqrt(Js.Max(0, b2 / d2 - x * x));
                c.X = b.X - x * dx - y * dy;
                c.Y = b.Y - x * dy + y * dx;
            }
            else
            {
                x = (d2 + a2 - b2) / (2 * d2);
                y = Math.Sqrt(Js.Max(0, a2 / d2 - x * x));
                c.X = a.X + x * dx - y * dy;
                c.Y = a.Y + x * dy + y * dx;
            }
        }
        else
        {
            c.X = a.X + c.R;
            c.Y = a.Y;
        }
    }

    private static bool Intersects(IPackCircle a, IPackCircle b)
    {
        double dr = a.R + b.R - 1e-6, dx = b.X - a.X, dy = b.Y - a.Y;
        return dr > 0 && dr * dr > dx * dx + dy * dy;
    }

    private static double Score(Node node)
    {
        IPackCircle a = node._,
            b = node.next!._;
        double ab = a.R + b.R,
            dx = (a.X * b.R + b.X * a.R) / ab,
            dy = (a.Y * b.R + b.Y * a.R) / ab;
        return dx * dx + dy * dy;
    }

    private sealed class Node(IPackCircle circle)
    {
        public readonly IPackCircle _ = circle;
        public Node? next;
        public Node? previous;
    }

    // export function packSiblingsRandom(circles, random)
    public static double PackSiblingsRandom(IEnumerable<IPackCircle> circlesIn, Func<double> random)
    {
        IReadOnlyList<IPackCircle> circles;
        int n;
        if ((n = (circles = HierarchyArray.Array(circlesIn)).Count) == 0) return 0;

        IPackCircle a0, b0, c0;
        Node a, b, c;
        double aa, ca, sj, sk;
        int i;
        Node j, k;

        // Place the first circle.
        a0 = circles[0]; a0.X = 0; a0.Y = 0;
        if (!(n > 1)) return a0.R;

        // Place the second circle.
        b0 = circles[1]; a0.X = -b0.R; b0.X = a0.R; b0.Y = 0;
        if (!(n > 2)) return a0.R + b0.R;

        // Place the third circle.
        Place(b0, a0, c0 = circles[2]);

        // Initialize the front-chain using the first three circles a, b and c.
        a = new Node(a0); b = new Node(b0); c = new Node(c0);
        a.next = c.previous = b;
        b.next = a.previous = c;
        c.next = b.previous = a;

        // Attempt to place each remaining circle…
        for (i = 3; i < n; ++i)
        {
            Place(a._, b._, c0 = circles[i]); c = new Node(c0);

            // Find the closest intersecting circle on the front-chain, if any.
            // “Closeness” is determined by linear distance along the front-chain.
            // “Ahead” or “behind” is likewise determined by linear distance.
            j = b.next!; k = a.previous!; sj = b._.R; sk = a._.R;
            var restart = false;
            do
            {
                if (sj <= sk)
                {
                    if (Intersects(j._, c._))
                    {
                        b = j; a.next = b; b.previous = a; --i;
                        restart = true; // continue pack;
                        break;
                    }
                    sj += j._.R; j = j.next!;
                }
                else
                {
                    if (Intersects(k._, c._))
                    {
                        a = k; a.next = b; b.previous = a; --i;
                        restart = true; // continue pack;
                        break;
                    }
                    sk += k._.R; k = k.previous!;
                }
            } while (j != k.next);
            if (restart) continue;

            // Success! Insert the new circle c between a and b.
            c.previous = a; c.next = b; a.next = b.previous = b = c;

            // Compute the new closest circle pair to the centroid.
            aa = Score(a);
            while ((c = c.next!) != b)
            {
                if ((ca = Score(c)) < aa)
                {
                    a = c; aa = ca;
                }
            }
            b = a.next!;
        }

        // Compute the enclosing circle of the front chain.
        var chain = new List<IPackCircle> { b._ }; c = b; while ((c = c.next!) != b) chain.Add(c._);
        var e = PackEncloseMath.PackEncloseRandom(chain, random)!;

        // Translate the circles to put the enclosing circle around the origin.
        for (i = 0; i < n; ++i) { a0 = circles[i]; a0.X -= e.X; a0.Y -= e.Y; }

        return e.R;
    }
}
