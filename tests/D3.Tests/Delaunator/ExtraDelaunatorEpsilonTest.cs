// Extra test (not in upstream, added in Cleanup 2): near-duplicate points at distances around EPSILON = Math.pow(2, -52),
// the only place Delaunator uses a Math transcendental function (now Core's Js.Pow), so that the duplicate-skipping
// test `Math.abs(x - xp) <= EPSILON && Math.abs(y - yp) <= EPSILON` decides exactly as in JS.
// expected value from node delaunator@5.1.0 (generator: .work/Cleanup2/delaunator-eps.mjs, run with cwd d3-main).
namespace D3Net.Tests;

public class ExtraDelaunatorEpsilonTest
{
    // expected value from node delaunator@5.1.0
    [Fact]
    public void NearDuplicatePointsAroundEpsilonTriangulateLikeJs()
    {
        double e = Math.ScaleB(1, -52);
        var pts = new List<double[]> { new[] { 0.0, 0 }, new[] { 1.0, 0 }, new[] { 0.0, 1 }, new[] { 1.0, 1 }, new[] { 0.5, 0.5 }, new[] { 0.25, 0.75 } };
        foreach (var d in new[] { e / 2, e, e * 1.5, e * 2 })
        {
            pts.Add([0.5 + d, 0.5]);
            pts.Add([0.5, 0.5 - d]);
            pts.Add([d, d]);
            pts.Add([0.25 + d, 0.75 + d]);
        }
        var del = new Delaunator(pts.SelectMany(p => p).ToArray());
        Assert.Equal(new uint[] { 4, 6, 7, 6, 15, 7, 6, 14, 15, 14, 19, 15, 14, 18, 19, 5, 7, 15, 5, 4, 7, 5, 17, 4, 4, 17, 6, 6, 17, 14, 14, 17, 18, 19, 5, 15, 19, 20, 5, 1, 8, 20, 20, 2, 5, 18, 1, 19, 19, 1, 20, 1, 0, 8, 8, 2, 20, 17, 3, 18, 18, 3, 1, 5, 2, 17, 17, 2, 3, 0, 2, 8 }, del.Triangles);
        Assert.Equal(new[] { 26, 5, 19, 8, 16, 1, 29, 11, 3, 14, 35, 7, 32, 47, 9, 20, 4, 34, 23, 2, 15, 65, 24, 18, 22, 27, 0, 25, 30, 6, 28, 59, 12, 38, 17, 10, 50, 44, 33, 53, 56, 49, 55, 63, 37, 62, 48, 13, 46, 41, 36, -1, 71, 39, 70, 42, 40, 68, 60, 31, 58, -1, 45, 43, 66, 21, 64, -1, 57, -1, 54, 52 }, del.Halfedges);
        Assert.Equal(new uint[] { 0, 2, 3, 1 }, del.Hull);
    }
}
