// Port of delaunator/test/test.js (v5.1.0)
using System.Text.Json;

namespace D3Net.Tests;

public class DelaunatorTest
{
    internal static double[][] LoadJSON(string name) =>
        JsonSerializer.Deserialize<double[][]>(File.ReadAllText(TestPaths.Data("Delaunator", "data", name + ".json")))!;

    private static readonly double[][] points = LoadJSON("ukraine");
    private static readonly double[][] issue13 = LoadJSON("issue13");
    private static readonly double[][] issue43 = LoadJSON("issue43");
    private static readonly double[][] issue44 = LoadJSON("issue44");
    private static readonly double[][] robustness1 = LoadJSON("robustness1");
    private static readonly double[][] robustness2 = LoadJSON("robustness2");
    private static readonly double[][] robustness3 = LoadJSON("robustness3");
    private static readonly double[][] robustness4 = LoadJSON("robustness4");

    // JS: [].concat(...points)
    private static double[] Flat(double[][] pts) => pts.SelectMany(p => p).ToArray();

    // test('triangulates plain array')
    // JS passes a plain Array; the C# constructor takes double[] (the only coordinate container), built here
    // from a List<double> to mirror the "plain array" source.
    [Fact]
    public void TriangulatesPlainArray()
    {
        var d = new Delaunator(new List<double>(Flat(points)).ToArray());
        Assert.Equal(Delaunator.From(points).Triangles, d.Triangles);
    }

    // test('triangulates typed array')
    [Fact]
    public void TriangulatesTypedArray()
    {
        var d = new Delaunator(Flat(points)); // JS: Float64Array.from([].concat(...points))
        Assert.Equal(Delaunator.From(points).Triangles, d.Triangles);
    }

    // test('constructor errors on invalid array')
    // assert.throws(() => { new Delaunator({length: -1}); }, /Invalid typed array length/);
    // assert.throws(() => { new Delaunator(points); }, /Expected coords to contain numbers/);
    [Fact(Skip = "JS-only: passes an array-like object with length -1 and an array of [x, y] arrays to the constructor; the C# constructor is typed double[] so neither input can be expressed")]
    public void ConstructorErrorsOnInvalidArray()
    {
    }

    // test('produces correct triangulation')
    [Fact]
    public void ProducesCorrectTriangulation()
    {
        Validate(points);
    }

    // test('produces correct triangulation after modifying coords in place')
    [Fact]
    public void ProducesCorrectTriangulationAfterModifyingCoordsInPlace()
    {
        var d = Delaunator.From(points);

        Validate(points, d);
        Assert.Equal(5133, d.trianglesLen);

        var p = new double[] { 80, 220 };
        d.Coords[0] = p[0];
        d.Coords[1] = p[1];
        var newPoints = new[] { p }.Concat(points.Skip(1)).ToArray();

        d.Update();
        Validate(newPoints, d);
        Assert.Equal(5139, d.trianglesLen);
    }

    // test('issue #11')
    [Fact]
    public void Issue11()
    {
        Validate([[516, 661], [369, 793], [426, 539], [273, 525], [204, 694], [747, 750], [454, 390]]);
    }

    // test('issue #13')
    [Fact]
    public void Issue13()
    {
        Validate(issue13);
    }

    // test('issue #24')
    [Fact]
    public void Issue24()
    {
        Validate([[382, 302], [382, 328], [382, 205], [623, 175], [382, 188], [382, 284], [623, 87], [623, 341], [141, 227]]);
    }

    // test('issue #43')
    [Fact]
    public void Issue43()
    {
        Validate(issue43);
    }

    // test('issue #44')
    [Fact]
    public void Issue44()
    {
        Validate(issue44);
    }

    internal static double[][] Issue98Points()
    {
        var points = new List<double[]>
        {
            new[] { 610.2154021314515, 515.6888378254126 },
            new[] { 610.2154021314516, 515.6888378254127 },
            new[] { 610.2154021314515, 515.6888378254127 },
            new[] { 610.2154021314516, 515.6888378254127 },
        };
        for (var i = 0; i < 30; i++)
        {
            var a = 2 * Math.PI * i / 30;
            points.Add([Js.Round(610 + 100 * Math.Cos(a)), Js.Round(516 + 100 * Math.Sin(a))]);
        }
        return points.ToArray();
    }

    // test('issue #98')
    [Fact]
    public void Issue98()
    {
        var points = Issue98Points();
        var d = Delaunator.From(points);
        Validate(points, d);
        d.Update();
        Validate(points, d);
    }

    // test('robustness')
    [Fact]
    public void Robustness()
    {
        Validate(robustness1);
        Validate(robustness1.Select(p => new[] { p[0] / 1e9, p[1] / 1e9 }).ToArray());
        Validate(robustness1.Select(p => new[] { p[0] / 100, p[1] / 100 }).ToArray());
        Validate(robustness1.Select(p => new[] { p[0] * 100, p[1] * 100 }).ToArray());
        Validate(robustness1.Select(p => new[] { p[0] * 1e9, p[1] * 1e9 }).ToArray());
        Validate(robustness2.Take(100).ToArray());
        Validate(robustness2);
        Validate(robustness3);
        Validate(robustness4);
    }

    // test('returns empty triangulation for small number of points')
    [Fact]
    public void ReturnsEmptyTriangulationForSmallNumberOfPoints()
    {
        var d = Delaunator.From(System.Array.Empty<double[]>());
        Assert.Equal(System.Array.Empty<uint>(), d.Triangles);
        Assert.Equal(System.Array.Empty<uint>(), d.Hull);
        d = Delaunator.From(points.Take(1).ToArray());
        Assert.Equal(System.Array.Empty<uint>(), d.Triangles);
        Assert.Equal(new uint[] { 0 }, d.Hull);
        d = Delaunator.From(points.Take(2).ToArray());
        Assert.Equal(System.Array.Empty<uint>(), d.Triangles);
        Assert.Equal(new uint[] { 1, 0 }, d.Hull); // [0, 1] is also correct
    }

    // test('returns empty triangulation for all-collinear input')
    [Fact]
    public void ReturnsEmptyTriangulationForAllCollinearInput()
    {
        var d = Delaunator.From([[0, 0], [1, 0], [3, 0], [2, 0]]);
        Assert.Equal(System.Array.Empty<uint>(), d.Triangles);
        Assert.Equal(new uint[] { 0, 1, 3, 2 }, d.Hull); // [2, 3, 0, 1] is also correct
    }

    private sealed record XY(double x, double y);

    // test('supports custom point format')
    [Fact]
    public void SupportsCustomPointFormat()
    {
        var d = Delaunator.From(
            new[] { new XY(5, 5), new XY(7, 5), new XY(7, 6) },
            p => p.x,
            p => p.y);
        Assert.Equal(new uint[] { 0, 2, 1 }, d.Triangles);
    }

    private static double orient(double[] p, double[] r, double[] q)
    {
        double px = p[0], py = p[1], rx = r[0], ry = r[1], qx = q[0], qy = q[1];
        var l = (ry - py) * (qx - px);
        var rr = (rx - px) * (qy - py);
        return Math.Abs(l - rr) >= 3.3306690738754716e-16 * Math.Abs(l + rr) ? l - rr : 0;
    }

    // JS a || b on numbers
    private static double Or(double a, double b) => a != 0 && !double.IsNaN(a) ? a : b;

    private static bool convex(double[] r, double[] q, double[] p)
    {
        return Or(Or(orient(p, r, q), orient(r, q, p)), orient(q, p, r)) >= 0;
    }

    internal static void Validate(double[][] points, Delaunator? d = null)
    {
        d ??= Delaunator.From(points);

        // validate halfedges
        for (var i = 0; i < d.Halfedges.Length; i++)
        {
            Assert.True(d.Halfedges[i] == -1 || d.Halfedges[d.Halfedges[i]] == i, "valid halfedge connection");
        }

        // validate triangulation
        var hullAreas = new List<double>();
        for (int i = 0, len = d.Hull.Length, j = len - 1; i < len; j = i++)
        {
            double x0 = points[d.Hull[j]][0], y0 = points[d.Hull[j]][1];
            double x = points[d.Hull[i]][0], y = points[d.Hull[i]][1];
            hullAreas.Add((x - x0) * (y + y0));
            Assert.True(
                convex(points[d.Hull[j]], points[d.Hull[(j + 1) % d.Hull.Length]], points[d.Hull[(j + 3) % d.Hull.Length]]),
                $"hull should be convex at {j}");
        }
        var hullArea = sum(hullAreas);

        var triangleAreas = new List<double>();
        for (var i = 0; i < d.Triangles.Length; i += 3)
        {
            double ax = points[d.Triangles[i]][0], ay = points[d.Triangles[i]][1];
            double bx = points[d.Triangles[i + 1]][0], by = points[d.Triangles[i + 1]][1];
            double cx = points[d.Triangles[i + 2]][0], cy = points[d.Triangles[i + 2]][1];
            triangleAreas.Add(Math.Abs((by - ay) * (cx - bx) - (bx - ax) * (cy - by)));
        }
        var trianglesArea = sum(triangleAreas);

        var err = Math.Abs((hullArea - trianglesArea) / hullArea);
        Assert.True(err <= Math.Pow(2, -51), $"triangulation should be valid; {err} error");
    }

    // Kahan and Babuska summation, Neumaier variant; accumulates less FP error
    private static double sum(List<double> x)
    {
        var sum = x.Count > 0 ? x[0] : double.NaN; // JS: x[0] (undefined -> NaN for an empty list)
        double err = 0;
        for (var i = 1; i < x.Count; i++)
        {
            var k = x[i];
            var m = sum + k;
            err += Math.Abs(sum) >= Math.Abs(k) ? sum - m + k : k - m + sum;
            sum = m;
        }
        return sum + err;
    }
}
