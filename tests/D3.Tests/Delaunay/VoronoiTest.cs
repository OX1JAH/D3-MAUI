// Port of d3-delaunay/test/voronoi-test.js
namespace D3Net.Tests;

public class DelaunayVoronoiTest
{
    private static List<int> SortedNeighbors(Voronoi voronoi, int i)
    {
        var n = voronoi.Neighbors(i).ToList();
        Js.DefaultSort(n); // [...].sort()
        return n;
    }

    // it("voronoi.renderCell(i, context) is a noop for coincident points")
    [Fact]
    public void VoronoiRenderCellIContextIsANoopForCoincidentPoints()
    {
        var voronoi = Delaunay.From([[0, 0], [1, 0], [0, 1], [1, 0]]).Voronoi([-1, -1, 2, 2]);
        // JS: voronoi.renderCell(3, {}) === undefined
        var context = new DelaunayTestContext();
        Assert.Null(voronoi.RenderCell(3, context));
        Assert.Equal("", context.ToString());
    }

    // it("voronoi.renderCell(i, context) handles midpoint coincident with circumcenter")
    [Fact]
    public void VoronoiRenderCellIContextHandlesMidpointCoincidentWithCircumcenter()
    {
        var voronoi = Delaunay.From([[0, 0], [1, 0], [0, 1]]).Voronoi([-1, -1, 2, 2]);
        var context = new DelaunayTestContext();
        Assert.Equal("M-1,-1L0.5,-1L0.5,0.5L-1,0.5Z", (voronoi.RenderCell(0, context), context.ToString()).Item2);
        Assert.Equal("M2,-1L2,2L0.5,0.5L0.5,-1Z", (voronoi.RenderCell(1, context), context.ToString()).Item2);
        Assert.Equal("M-1,2L-1,0.5L0.5,0.5L2,2Z", (voronoi.RenderCell(2, context), context.ToString()).Item2);
    }

    // it("voronoi.contains(i, x, y) is false for coincident points")
    [Fact]
    public void VoronoiContainsIXYIsFalseForCoincidentPoints()
    {
        var voronoi = Delaunay.From([[0, 0], [1, 0], [0, 1], [1, 0]]).Voronoi([-1, -1, 2, 2]);
        Assert.False(voronoi.Contains(3, 1, 0));
        Assert.True(voronoi.Contains(1, 1, 0));
    }

    // it("voronoi.update() updates the voronoi")
    [Fact]
    public void VoronoiUpdateUpdatesTheVoronoi()
    {
        var delaunay = Delaunay.From([[0, 0], [300, 0], [0, 300], [300, 300], [100, 100]]);
        var voronoi = delaunay.Voronoi([-500, -500, 500, 500]);
        for (var i = 0; i < delaunay.Points.Length; i++)
        {
            delaunay.Points[i] = 10 - delaunay.Points[i];
        }
        var p = voronoi.Update().CellPolygon(1); // correct after voronoi.update
        Assert.Equal([[-500, 500], [-500, -140], [-240, -140], [-140, 60], [-140, 500], [-500, 500]], p!);
    }

    // it("voronoi.update() updates a degenerate voronoi")
    [Fact]
    public void VoronoiUpdateUpdatesADegenerateVoronoi()
    {
        double[] pts = [10, 10, -290, 10, 10, -290, -290, -290, -90, -90];
        var delaunay = new Delaunay(new double[pts.Length]);
        var voronoi = delaunay.Voronoi([-500, -500, 500, 500]);
        Assert.Equal([[500, -500], [500, 500], [-500, 500], [-500, -500], [500, -500]], voronoi.CellPolygon(0)!);
        Assert.Null(voronoi.CellPolygon(1));
        for (var i = 0; i < delaunay.Points.Length; i++)
        {
            delaunay.Points[i] = pts[i];
        }
        var p = voronoi.Update().CellPolygon(1);
        Assert.Equal([[-500, 500], [-500, -140], [-240, -140], [-140, 60], [-140, 500], [-500, 500]], p!);
    }

    // it("zero-length edges are removed")
    [Fact]
    public void ZeroLengthEdgesAreRemoved()
    {
        var voronoi1 = Delaunay.From([[50, 10], [10, 50], [10, 10], [200, 100]]).Voronoi([40, 40, 440, 180]);
        Assert.Equal(4, voronoi1.CellPolygon(0)!.Count);
        var voronoi2 = Delaunay.From([[10, 10], [20, 10]]).Voronoi([0, 0, 30, 20]);
        Assert.Equal([[0, 20], [0, 0], [15, 0], [15, 20], [0, 20]], voronoi2.CellPolygon(0)!);
    }

    // it("voronoi neighbors are clipped")
    [Fact]
    public void VoronoiNeighborsAreClipped()
    {
        var voronoi = Delaunay.From([[300, 10], [200, 100], [300, 100], [10, 10], [350, 200], [350, 400]]).Voronoi([0, 0, 500, 150]);
        Assert.Equal([[1, 2], [0, 2, 3], [0, 1, 4], [1], [2], []], new[] { 0, 1, 2, 3, 4, 5 }.Select(i => SortedNeighbors(voronoi, i)).ToList());
    }

    // it("unnecessary points on the corners are avoided (#88)")
    [Fact]
    public void UnnecessaryPointsOnTheCornersAreAvoided88()
    {
        foreach (var (points, lengths) in new (double[][], int[])[]
        {
            ([[289, 25], [3, 22], [93, 165], [282, 184], [65, 89]], [6, 4, 6, 5, 6]),
            ([[189, 13], [197, 26], [47, 133], [125, 77], [288, 15]], [4, 6, 5, 6, 5]),
            ([[44, 42], [210, 193], [113, 103], [185, 43], [184, 37]], [5, 5, 7, 5, 6]),
        })
        {
            var voronoi = Delaunay.From(points).Voronoi([0, 0, 290, 190]);
            Assert.Equal(lengths, voronoi.CellPolygons().Select(d => d.Count).ToArray());
        }
    }

    // it("a degenerate triangle is avoided")
    [Fact]
    public void ADegenerateTriangleIsAvoided()
    {
        double[][] pts = [[424.75, 253.75], [424.75, 253.74999999999997], [407.17640687119285, 296.17640687119285], [364.75, 313.75], [322.32359312880715, 296.17640687119285], [304.75, 253.75], [322.32359312880715, 211.32359312880715], [364.75, 193.75], [407.17640687119285, 211.32359312880715], [624.75, 253.75], [607.1764068711929, 296.17640687119285], [564.75, 313.75], [522.3235931288071, 296.17640687119285], [504.75, 253.75], [564.75, 193.75]];
        var voronoi = Delaunay.From(pts).Voronoi([10, 10, 960, 500]);
        Assert.Equal(4, voronoi.CellPolygon(0)!.Count);
    }

    // it("cellPolygons filter out empty cells and have the cell index as a property")
    [Fact]
    public void CellPolygonsFilterOutEmptyCellsAndHaveTheCellIndexAsAProperty()
    {
        double[][] pts = [[0, 0], [3, 3], [1, 1], [-3, -2]];
        var voronoi = Delaunay.From(pts).Voronoi([0, 0, 2, 2]);
        var cells = voronoi.CellPolygons().ToList();
        Assert.Equal(2, cells.Count);
        Assert.Equal([[0, 0], [1, 0], [0, 1], [0, 0]], cells[0]);
        Assert.Equal(0, cells[0].Index);
        Assert.Equal([[2, 2], [0, 2], [0, 1], [1, 0], [2, 0], [2, 2]], cells[1]);
        Assert.Equal(2, cells[1].Index);
    }

    // it("voronoi.neighbors returns the correct neighbors")
    [Fact]
    public void VoronoiNeighborsReturnsTheCorrectNeighbors()
    {
        double[][] points = [[10, 10], [36, 27], [90, 19], [50, 75]];
        var voronoi = Delaunay.From(points).Voronoi([0, 0, 100, 90]);
        Assert.Equal([[1], [0, 2, 3], [1, 3], [1, 2]], new[] { 0, 1, 2, 3 }.Select(i => SortedNeighbors(voronoi, i)).ToList());
    }

    // it("voronoi.neighbors returns the correct neighbors, flipped vertically")
    [Fact]
    public void VoronoiNeighborsReturnsTheCorrectNeighborsFlippedVertically()
    {
        double[][] points = [[10, -10], [36, -27], [90, -19], [50, -75]];
        var voronoi = Delaunay.From(points).Voronoi([0, -90, 100, 0]);
        Assert.Equal([[1], [0, 2, 3], [1, 3], [1, 2]], new[] { 0, 1, 2, 3 }.Select(i => SortedNeighbors(voronoi, i)).ToList());
    }

    // it("voronoi.neighbors returns the correct neighbors, flipped horizontally")
    [Fact]
    public void VoronoiNeighborsReturnsTheCorrectNeighborsFlippedHorizontally()
    {
        double[][] points = [[-10, 10], [-36, 27], [-90, 19], [-50, 75]];
        var voronoi = Delaunay.From(points).Voronoi([-100, 0, 0, 90]);
        Assert.Equal([[1], [0, 2, 3], [1, 3], [1, 2]], new[] { 0, 1, 2, 3 }.Select(i => SortedNeighbors(voronoi, i)).ToList());
    }

    // it("voronoi.neighbors returns the correct neighbors, rotated")
    [Fact]
    public void VoronoiNeighborsReturnsTheCorrectNeighborsRotated()
    {
        double[][] points = [[-10, -10], [-36, -27], [-90, -19], [-50, -75]];
        var voronoi = Delaunay.From(points).Voronoi([-100, -90, 0, 0]);
        Assert.Equal([[1], [0, 2, 3], [1, 3], [1, 2]], new[] { 0, 1, 2, 3 }.Select(i => SortedNeighbors(voronoi, i)).ToList());
    }

    // it("voronoi returns the expected result (#136)")
    [Fact]
    public void VoronoiReturnsTheExpectedResult136()
    {
        double[][] points =
        [
            [447.27981036477433, 698.9400262172304],
            [485.27830313288746, 668.9946483670656],
            [611.9525697080425, 397.71056371206487],
            [491.44637766366105, 692.071157339428],
            [697.553622336339, 692.071157339428],
            [497.00778156318086, 667.1990851383492],
            [691.9922184368191, 667.1990851383492],
            [544.9897579870977, 407.0828550310619],
            [543.1738215956482, 437.35879519252677],
        ];
        var voronoi = Delaunay.From(points).Voronoi([0, 0, 1000, 1000]);
        Assert.Equal(6, voronoi.CellPolygon(3)!.Count);
    }

    // it("voronoi returns the expected result (#141)")
    [Fact]
    public void VoronoiReturnsTheExpectedResult141()
    {
        var points = new double[][] { [10, 190] }.Concat(Enumerable.Range(0, 7).Select(i => new double[] { i * 80, (i * 50) / 7.0 })).ToArray();
        var voronoi = Delaunay.From(points).Voronoi([1, 1, 499, 199]);
        Assert.Equal([7, 5, 5, 5, 6, 5, 5, 5], voronoi.CellPolygons().Select(d => d.Count).ToArray());
    }
}
