// Port of d3-hierarchy/src/pack/enclose.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Computes the smallest circle that encloses the specified circles (each with X, Y and R), using Matoušek–
    /// Sharir–Welzl's algorithm with the module's deterministic LCG for the shuffle. Returns null (JS undefined) for
    /// no circles. Port of <c>d3.packEnclose(circles)</c>.
    /// </summary>
    public static PackCircle? PackEnclose(IEnumerable<IPackCircle> circles) => PackEncloseMath.PackEncloseRandom(circles, HierarchyLcg.Create());
}

/// <summary>A circle with center ⟨X, Y⟩ and radius R, as read and written by the pack functions.</summary>
public interface IPackCircle
{
    /// <summary>The x-coordinate of the center.</summary>
    double X { get; set; }

    /// <summary>The y-coordinate of the center.</summary>
    double Y { get; set; }

    /// <summary>The radius.</summary>
    double R { get; set; }
}

/// <summary>A plain circle <c>{x, y, r}</c> (input of <see cref="D3.PackSiblings{TList}"/> / <see cref="D3.PackEnclose"/>, and the result of the latter).</summary>
public sealed class PackCircle : IPackCircle
{
    /// <summary>Creates a circle with NaN (JS undefined) center and the given radius.</summary>
    public PackCircle(double r = double.NaN) => R = r;

    /// <summary>Creates a circle with the given center and radius.</summary>
    public PackCircle(double x, double y, double r)
    {
        X = x;
        Y = y;
        R = r;
    }

    /// <inheritdoc/>
    public double X { get; set; } = double.NaN;

    /// <inheritdoc/>
    public double Y { get; set; } = double.NaN;

    /// <inheritdoc/>
    public double R { get; set; } = double.NaN;
}

internal static class PackEncloseMath
{
    // export function packEncloseRandom(circles, random)
    public static PackCircle? PackEncloseRandom(IEnumerable<IPackCircle> circles, Func<double> random)
    {
        var list = HierarchyArray.Shuffle(circles.ToList(), random);
        int i = 0, n = list.Count;
        List<IPackCircle> B = [];
        IPackCircle p;
        PackCircle? e = null;

        while (i < n)
        {
            p = list[i];
            if (e != null && EnclosesWeak(e, p)) ++i;
            else { e = EncloseBasis(B = ExtendBasis(B, p)); i = 0; }
        }

        return e;
    }

    private static List<IPackCircle> ExtendBasis(List<IPackCircle> B, IPackCircle p)
    {
        int i, j;

        if (EnclosesWeakAll(p, B)) return [p];

        // If we get here then B must have at least one element.
        for (i = 0; i < B.Count; ++i)
        {
            if (EnclosesNot(p, B[i])
                && EnclosesWeakAll(EncloseBasis2(B[i], p), B))
            {
                return [B[i], p];
            }
        }

        // If we get here then B must have at least two elements.
        for (i = 0; i < B.Count - 1; ++i)
        {
            for (j = i + 1; j < B.Count; ++j)
            {
                if (EnclosesNot(EncloseBasis2(B[i], B[j]), p)
                    && EnclosesNot(EncloseBasis2(B[i], p), B[j])
                    && EnclosesNot(EncloseBasis2(B[j], p), B[i])
                    && EnclosesWeakAll(EncloseBasis3(B[i], B[j], p), B))
                {
                    return [B[i], B[j], p];
                }
            }
        }

        // If we get here then something is very wrong.
        throw new InvalidOperationException("");
    }

    private static bool EnclosesNot(IPackCircle a, IPackCircle b)
    {
        double dr = a.R - b.R, dx = b.X - a.X, dy = b.Y - a.Y;
        return dr < 0 || dr * dr < dx * dx + dy * dy;
    }

    private static bool EnclosesWeak(IPackCircle a, IPackCircle b)
    {
        double dr = a.R - b.R + Js.Max(a.R, b.R, 1) * 1e-9, dx = b.X - a.X, dy = b.Y - a.Y;
        return dr > 0 && dr * dr > dx * dx + dy * dy;
    }

    private static bool EnclosesWeakAll(IPackCircle a, List<IPackCircle> B)
    {
        for (var i = 0; i < B.Count; ++i)
        {
            if (!EnclosesWeak(a, B[i]))
            {
                return false;
            }
        }
        return true;
    }

    private static PackCircle? EncloseBasis(List<IPackCircle> B) => B.Count switch
    {
        1 => EncloseBasis1(B[0]),
        2 => EncloseBasis2(B[0], B[1]),
        3 => EncloseBasis3(B[0], B[1], B[2]),
        _ => null,
    };

    private static PackCircle EncloseBasis1(IPackCircle a) => new(a.X, a.Y, a.R);

    private static PackCircle EncloseBasis2(IPackCircle a, IPackCircle b)
    {
        double x1 = a.X, y1 = a.Y, r1 = a.R,
            x2 = b.X, y2 = b.Y, r2 = b.R,
            x21 = x2 - x1, y21 = y2 - y1, r21 = r2 - r1,
            l = Math.Sqrt(x21 * x21 + y21 * y21);
        return new PackCircle(
            (x1 + x2 + x21 / l * r21) / 2,
            (y1 + y2 + y21 / l * r21) / 2,
            (l + r1 + r2) / 2);
    }

    private static PackCircle EncloseBasis3(IPackCircle a, IPackCircle b, IPackCircle c)
    {
        double x1 = a.X, y1 = a.Y, r1 = a.R,
            x2 = b.X, y2 = b.Y, r2 = b.R,
            x3 = c.X, y3 = c.Y, r3 = c.R,
            a2 = x1 - x2,
            a3 = x1 - x3,
            b2 = y1 - y2,
            b3 = y1 - y3,
            c2 = r2 - r1,
            c3 = r3 - r1,
            d1 = x1 * x1 + y1 * y1 - r1 * r1,
            d2 = d1 - x2 * x2 - y2 * y2 + r2 * r2,
            d3 = d1 - x3 * x3 - y3 * y3 + r3 * r3,
            ab = a3 * b2 - a2 * b3,
            xa = (b2 * d3 - b3 * d2) / (ab * 2) - x1,
            xb = (b3 * c2 - b2 * c3) / ab,
            ya = (a3 * d2 - a2 * d3) / (ab * 2) - y1,
            yb = (a2 * c3 - a3 * c2) / ab,
            A = xb * xb + yb * yb - 1,
            B = 2 * (r1 + xa * xb + ya * yb),
            C = xa * xa + ya * ya - r1 * r1,
            r = -(Math.Abs(A) > 1e-6 ? (B + Math.Sqrt(B * B - 4 * A * C)) / (2 * A) : C / B);
        return new PackCircle(
            x1 + xa + xb * r,
            y1 + ya + yb * r,
            r);
    }
}
