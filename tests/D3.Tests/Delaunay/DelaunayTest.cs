// Port of d3-delaunay/test/delaunay-test.js
namespace D3Net.Tests;

public class DelaunayDelaunayTest
{
    private sealed record Xy(double x, double y);

    private static IEnumerable<double[]> Gen()
    {
        yield return [0, 0];
        yield return [1, 0];
        yield return [0, 1];
        yield return [1, 1];
    }

    private static IEnumerable<Xy> GenXy()
    {
        yield return new Xy(0, 0);
        yield return new Xy(1, 0);
        yield return new Xy(0, 1);
        yield return new Xy(1, 1);
    }

    // it("Delaunay.from(array)")
    [Fact]
    public void DelaunayFromArray()
    {
        var delaunay = Delaunay.From([[0, 0], [1, 0], [0, 1], [1, 1]]);
        Assert.Equal([0, 0, 1, 0, 0, 1, 1, 1], delaunay.Points);
        Assert.Equal([0, 2, 1, 2, 3, 1], delaunay.Triangles);
        Assert.Equal([-1, 5, -1, -1, -1, 1], delaunay.Halfedges);
        Assert.Equal([2, 4, 0, 3], delaunay.Inedges);
        Assert.Equal([1, 2], delaunay.Neighbors(0).ToArray());
        Assert.Equal([3, 2, 0], delaunay.Neighbors(1).ToArray());
        Assert.Equal([0, 1, 3], delaunay.Neighbors(2).ToArray());
        Assert.Equal([2, 1], delaunay.Neighbors(3).ToArray());
    }

    // it("Delaunay.from(array) handles coincident points")
    [Fact]
    public void DelaunayFromArrayHandlesCoincidentPoints()
    {
        var delaunay = Delaunay.From([[0, 0], [1, 0], [0, 1], [1, 0]]);
        Assert.Equal([2, 1, 0, -1], delaunay.Inedges);
        Assert.Equal([1, 2], delaunay.Neighbors(0).ToArray());
        Assert.Equal([2, 0], delaunay.Neighbors(1).ToArray());
        Assert.Equal([0, 1], delaunay.Neighbors(2).ToArray());
        Assert.Equal([], delaunay.Neighbors(3).ToArray());
    }

    // it("Delaunay.from(iterable)")
    [Fact]
    public void DelaunayFromIterable()
    {
        var delaunay = Delaunay.From(Gen());
        Assert.Equal([0, 0, 1, 0, 0, 1, 1, 1], delaunay.Points);
        Assert.Equal([0, 2, 1, 2, 3, 1], delaunay.Triangles);
        Assert.Equal([-1, 5, -1, -1, -1, 1], delaunay.Halfedges);
    }

    // it("Delaunay.from(iterable, fx, fy)")
    [Fact]
    public void DelaunayFromIterableFxFy()
    {
        var delaunay = Delaunay.From(GenXy(), d => d.x, d => d.y);
        Assert.Equal([0, 0, 1, 0, 0, 1, 1, 1], delaunay.Points);
        Assert.Equal([0, 2, 1, 2, 3, 1], delaunay.Triangles);
        Assert.Equal([-1, 5, -1, -1, -1, 1], delaunay.Halfedges);
    }

    // it("Delaunay.from({length}, fx, fy)")
    [Fact]
    public void DelaunayFromLengthFxFy()
    {
        // JS: Delaunay.from({length: 4}, (d, i) => i & 1, (d, i) => (i >> 1) & 1) — an array-like of 4 undefined elements
        var delaunay = Delaunay.From(new object?[4], (d, i) => i & 1, (d, i) => (i >> 1) & 1);
        Assert.Equal([0, 0, 1, 0, 0, 1, 1, 1], delaunay.Points);
        Assert.Equal([0, 2, 1, 2, 3, 1], delaunay.Triangles);
        Assert.Equal([-1, 5, -1, -1, -1, 1], delaunay.Halfedges);
    }

    // it("delaunay.voronoi() uses the default bounds")
    [Fact]
    public void DelaunayVoronoiUsesTheDefaultBounds()
    {
        var voronoi = Delaunay.From([[0, 0], [1, 0], [0, 1], [1, 1]]).Voronoi();
        Assert.Equal(0, voronoi.Xmin);
        Assert.Equal(0, voronoi.Ymin);
        Assert.Equal(960, voronoi.Xmax);
        Assert.Equal(500, voronoi.Ymax);
    }

    // it("delaunay.voronoi([xmin, ymin, xmax, ymax]) uses the specified bounds")
    [Fact]
    public void DelaunayVoronoiXminYminXmaxYmaxUsesTheSpecifiedBounds()
    {
        var voronoi = Delaunay.From([[0, 0], [1, 0], [0, 1], [1, 1]]).Voronoi([-1, -1, 2, 2]);
        Assert.Equal(-1, voronoi.Xmin);
        Assert.Equal(-1, voronoi.Ymin);
        Assert.Equal(2, voronoi.Xmax);
        Assert.Equal(2, voronoi.Ymax);
    }

    // it("delaunay.voronoi() returns the expected diagram")
    [Fact]
    public void DelaunayVoronoiReturnsTheExpectedDiagram()
    {
        var voronoi = Delaunay.From([[0, 0], [1, 0], [0, 1], [1, 1]]).Voronoi();
        Assert.Equal([0.5, 0.5, 0.5, 0.5], voronoi.Circumcenters);
        Assert.Equal([0, -1, -1, 0, 1, 0, 0, -1, -1, 0, 0, 1, 0, 1, 1, 0], voronoi.Vectors);
    }

    // it("delaunay.voronoi() skips cells for coincident points")
    [Fact]
    public void DelaunayVoronoiSkipsCellsForCoincidentPoints()
    {
        var voronoi = Delaunay.From([[0, 0], [1, 0], [0, 1], [1, 0]]).Voronoi([-1, -1, 2, 2]);
        Assert.Equal([0.5, 0.5], voronoi.Circumcenters);
        Assert.Equal([0, -1, -1, 0, 1, 1, 0, -1, -1, 0, 1, 1, 0, 0, 0, 0], voronoi.Vectors);
    }

    // it("delaunay.voronoi() for zero point returns expected values")
    [Fact]
    public void DelaunayVoronoiForZeroPointReturnsExpectedValues()
    {
        var voronoi = Delaunay.From(System.Array.Empty<double[]>()).Voronoi([-1, -1, 2, 2]);
        Assert.Null(voronoi.Render());
    }

    // it("delaunay.renderPoints() accepts r")
    [Fact]
    public void DelaunayRenderPointsAcceptsR()
    {
        var delaunay = Delaunay.From([[0, 0]]);
        Assert.Equal("M2,0A2,2,0,1,1,-2,0A2,2,0,1,1,2,0", delaunay.RenderPoints());
        Assert.Equal("M5,0A5,5,0,1,1,-5,0A5,5,0,1,1,5,0", delaunay.RenderPoints(5));
        // JS: delaunay.renderPoints("5") — the string is coerced with +r
        Assert.Equal("M5,0A5,5,0,1,1,-5,0A5,5,0,1,1,5,0", delaunay.RenderPoints(Js.ToNumber("5")));
        Assert.Equal("M5,0A5,5,0,1,1,-5,0A5,5,0,1,1,5,0", delaunay.RenderPoints(null, 5));
        // JS: delaunay.renderPoints(undefined)
        Assert.Equal("M2,0A2,2,0,1,1,-2,0A2,2,0,1,1,2,0", delaunay.RenderPoints(null));
        Assert.Equal("M2,0A2,2,0,1,1,-2,0A2,2,0,1,1,2,0", delaunay.RenderPoints(null));
        Assert.Equal("M2,0A2,2,0,1,1,-2,0A2,2,0,1,1,2,0", delaunay.RenderPoints(null, null));
        var path = new DelaunayPath();
        // JS: delaunay.renderPoints(path, "3")
        Assert.Equal("M3,0A3,3,0,1,1,-3,0A3,3,0,1,1,3,0", (delaunay.RenderPoints(path, Js.ToNumber("3")), path.Value()).Item2);
    }

    // it("delaunay.voronoi() for one point returns the bounding rectangle")
    [Fact]
    public void DelaunayVoronoiForOnePointReturnsTheBoundingRectangle()
    {
        var voronoi = Delaunay.From([[0, 0]]).Voronoi([-1, -1, 2, 2]);
        Assert.Equal("M2,-1L2,2L-1,2L-1,-1Z", voronoi.RenderCell(0));
        Assert.Null(voronoi.Render());
    }

    // it("delaunay.voronoi() for two points")
    [Fact]
    public void DelaunayVoronoiForTwoPoints()
    {
        var voronoi = Delaunay.From([[0, 0], [1, 0], [1, 0], [1, 0]]).Voronoi([-1, -1, 2, 2]);
        Assert.Equal("M-1,2L-1,-1L0.5,-1L0.5,2Z", voronoi.RenderCell(0));
        Assert.Equal(0, voronoi.Delaunay.Find(-1, 0));
        Assert.Equal(1, voronoi.Delaunay.Find(2, 0));
    }

    // it("delaunay.voronoi() for collinear points")
    [Fact]
    public void DelaunayVoronoiForCollinearPoints()
    {
        var voronoi = Delaunay.From([[0, 0], [1, 0], [-1, 0]]).Voronoi([-1, -1, 2, 2]);
        var n0 = voronoi.Delaunay.Neighbors(0).ToList();
        Js.DefaultSort(n0);
        Assert.Equal([1, 2], n0);
        Assert.Equal([0], voronoi.Delaunay.Neighbors(1).ToArray());
        Assert.Equal([0], voronoi.Delaunay.Neighbors(2).ToArray());
    }

    // it("delaunay.find(x, y) returns the index of the cell that contains the specified point")
    [Fact]
    public void DelaunayFindXYReturnsTheIndexOfTheCellThatContainsTheSpecifiedPoint()
    {
        var delaunay = Delaunay.From([[0, 0], [300, 0], [0, 300], [300, 300], [100, 100]]);
        Assert.Equal(0, delaunay.Find(49, 49));
        Assert.Equal(4, delaunay.Find(51, 51));
    }

    // it("delaunay.find(x, y) works with one point")
    [Fact]
    public void DelaunayFindXYWorksWithOnePoint()
    {
        var delaunay = new Delaunay([0, 1]);
        Assert.Equal(0, delaunay.Find(0, -1));
        Assert.Equal(0, delaunay.Find(0, 2.2));
        System.Array.Fill(delaunay.Points, 0);
        delaunay.Update();
        Assert.Equal(0, delaunay.Find(0, -1));
        Assert.Equal(0, delaunay.Find(0, 1.2));
    }

    // it("delaunay.find(x, y) works with two points")
    [Fact]
    public void DelaunayFindXYWorksWithTwoPoints()
    {
        var delaunay = new Delaunay([0, 1, 0, 2]);
        Assert.Equal(0, delaunay.Find(0, -1));
        Assert.Equal(1, delaunay.Find(0, 2.2));
        System.Array.Fill(delaunay.Points, 0);
        delaunay.Update();
        Assert.Equal(0, delaunay.Find(0, -1));
        Assert.Equal(0, delaunay.Find(0, 1.2));
    }

    // it("delaunay.find(x, y) returns -1 for empty points array")
    [Fact]
    public void DelaunayFindXYReturnsMinus1ForEmptyPointsArray()
    {
        var delaunay = new Delaunay([]);
        Assert.Equal(-1, delaunay.Find(0, -1));
    }

    // it("delaunay.find(x, y) returns -1 for half a point")
    [Fact]
    public void DelaunayFindXYReturnsMinus1ForHalfAPoint()
    {
        var delaunay = new Delaunay([0]); // invalid; considered empty
        Assert.Equal(-1, delaunay.Find(0, -1));
        Assert.Equal(-1, delaunay.Find(0, 2.2));
    }

    // it("delaunay.find(x, y) works with collinear points")
    [Fact]
    public void DelaunayFindXYWorksWithCollinearPoints()
    {
        double[][] points = [[0, 1], [0, 2], [0, 4], [0, 0], [0, 3], [0, 4], [0, 4]];
        var delaunay = Delaunay.From(points);
        Assert.Equal(0, points[delaunay.Find(0, -1)][1]);
        Assert.Equal(1, points[delaunay.Find(0, 1.2)][1]);
        Assert.Equal(2, points[delaunay.Find(1, 1.9)][1]);
        Assert.Equal(3, points[delaunay.Find(-1, 3.3)][1]);
        Assert.Equal(4, points[delaunay.Find(10, 10)][1]);
        Assert.Equal(4, points[delaunay.Find(10, 10, 0)][1]);
    }

    // it("delaunay.find(x, y) works with collinear points 2")
    [Fact]
    public void DelaunayFindXYWorksWithCollinearPoints2()
    {
        var points = Enumerable.Range(0, 120).Select(i => new double[] { i * 4, i / 3.0 + 100 }).ToArray();
        var delaunay = Delaunay.From(points);
        Assert.Equal([1, 3], delaunay.Neighbors(2).ToArray());
    }

    // it("delaunay.find(x, y) works with collinear points 3")
    [Fact]
    public void DelaunayFindXYWorksWithCollinearPoints3()
    {
        var points = Enumerable.Range(0, 120).Select(i => new double[] { i * 4, i / 3.0 + 100 }).ToArray();
        var delaunay = Delaunay.From(points);
        Assert.Equal([1, 3], delaunay.Neighbors(2).ToArray());
    }

    // it("delaunay.find(x, y) works with collinear points (large)")
    [Fact]
    public void DelaunayFindXYWorksWithCollinearPointsLarge()
    {
        var points = Enumerable.Range(0, 2000).Select(i => new double[] { Js.Pow(i, 2), Js.Pow(i, 2) }).ToArray();
        var delaunay = Delaunay.From(points);
        Assert.Equal(0, points[delaunay.Find(0, -1)][1]);
        Assert.Equal(1, points[delaunay.Find(0, 1.2)][1]);
        Assert.Equal(4, points[delaunay.Find(3.9, 3.9)][1]);
        Assert.Equal(9, points[delaunay.Find(10, 9.5)][1]);
        Assert.Equal(9, points[delaunay.Find(10, 9.5, 0)][1]);
        Assert.Equal(1e6, points[delaunay.Find(1e6, 1e6)][1]);
    }

    // it("delaunay.update() allows fast updates")
    [Fact]
    public void DelaunayUpdateAllowsFastUpdates()
    {
        var delaunay = Delaunay.From([[0, 0], [300, 0], [0, 300], [300, 300], [100, 100]]);
        var circumcenters1 = delaunay.Voronoi([-500, -500, 500, 500]).Circumcenters;
        for (var i = 0; i < delaunay.Points.Length; i++)
        {
            delaunay.Points[i] = -delaunay.Points[i];
        }
        delaunay.Update();
        var circumcenters2 = delaunay.Voronoi([-500, -500, 500, 500]).Circumcenters;
        Assert.Equal([150, -50, -50, 150, 250, 150, 150, 250], circumcenters1);
        Assert.Equal([-150, 50, -250, -150, 50, -150, -150, -250], circumcenters2);
    }

    // it("delaunay.update() updates collinear points")
    [Fact]
    public void DelaunayUpdateUpdatesCollinearPoints()
    {
        var delaunay = new Delaunay(new double[250]);
        Assert.Null(delaunay.Collinear);
        for (var i = 0; i < delaunay.Points.Length; i++)
            delaunay.Points[i] = (i % 2) != 0 ? i : 0;
        delaunay.Update();
        Assert.Equal(125, delaunay.Collinear!.Length);
        for (var i = 0; i < delaunay.Points.Length; i++)
            delaunay.Points[i] = Js.Sin(i);
        delaunay.Update();
        Assert.Null(delaunay.Collinear);
        for (var i = 0; i < delaunay.Points.Length; i++)
            delaunay.Points[i] = (i % 2) != 0 ? i : 0;
        delaunay.Update();
        Assert.Equal(125, delaunay.Collinear!.Length);
        for (var i = 0; i < delaunay.Points.Length; i++)
            delaunay.Points[i] = 0;
        delaunay.Update();
        Assert.Null(delaunay.Collinear);
    }

    // it("delaunay.find(x, y) with coincident point")
    [Fact]
    public void DelaunayFindXYWithCoincidentPoint()
    {
        var delaunay = Delaunay.From([[0, 0], [0, 0], [10, 10], [10, -10]]);
        Assert.Equal(2, delaunay.Find(100, 100));
        Assert.True(delaunay.Find(0, 0, 1) > -1);
        delaunay = Delaunay.From(Enumerable.Range(0, 1000).Select(_ => new double[] { 0, 0 }).Concat([[10, 10], [10, -10]]).ToArray());
        Assert.True(delaunay.Find(0, 0, 1) > -1);
    }

    // it("delaunay.find(x, y, i) traverses the convex hull")
    [Fact]
    public void DelaunayFindXYITraversesTheConvexHull()
    {
        var delaunay = new Delaunay([509, 253, 426, 240, 426, 292, 567, 272, 355, 356, 413, 392, 319, 408, 374, 285, 327, 303, 381, 215, 475, 319, 301, 352, 247, 426, 532, 334, 234, 366, 479, 375, 251, 302, 340, 170, 160, 377, 626, 317, 177, 296, 322, 243, 195, 422, 241, 232, 585, 358, 666, 406, 689, 343, 172, 198, 527, 401, 766, 350, 444, 432, 117, 316, 267, 170, 580, 412, 754, 425, 117, 231, 725, 300, 700, 222, 438, 165, 703, 168, 558, 221, 475, 211, 491, 125, 216, 166, 240, 108, 783, 266, 640, 258, 184, 77, 387, 90, 162, 125, 621, 162, 296, 78, 532, 154, 763, 199, 132, 165, 422, 343, 312, 128, 125, 77, 450, 95, 635, 106, 803, 415, 714, 63, 529, 87, 388, 152, 575, 126, 573, 64, 726, 381, 773, 143, 787, 67, 690, 117, 813, 203, 811, 319]);
        Assert.Equal(31, delaunay.Find(49, 311));
        Assert.Equal(31, delaunay.Find(49, 311, 22));
    }

    // it("delaunay.renderHull(context) is closed")
    [Fact]
    public void DelaunayRenderHullContextIsClosed()
    {
        var delaunay = Delaunay.From([[0, 0], [1, 0], [0, 1], [1, 1]]);
        var context = new DelaunayTestContext();
        Assert.Equal("M0,1L1,1L1,0L0,0Z", (delaunay.RenderHull(context), context.ToString()).Item2);
    }
}
