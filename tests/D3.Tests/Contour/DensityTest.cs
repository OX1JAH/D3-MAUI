// Port of d3-contour/test/density-test.js
namespace D3Net.Tests;

public class ContourDensityTest
{
    // it("density.size(…) validates the specified size")
    [Fact]
    public void DensitySizeValidatesTheSpecifiedSize()
    {
        Assert.Equal([1.0, 2.0], D3.ContourDensity().Size([1, 2]).Size());
        Assert.Equal([0.0, 0.0], D3.ContourDensity().Size([0, 0]).Size());
        Assert.Equal([1.5, 2.5], D3.ContourDensity().Size([1.5, 2.5]).Size());
        var e = Assert.ThrowsAny<Exception>(() => D3.ContourDensity().Size([0, -1]));
        Assert.Matches("invalid size", e.Message);
    }

    // it("contourDensity(data) returns the expected result for empty data")
    [Fact]
    public void ContourDensityDataReturnsTheExpectedResultForEmptyData()
    {
        var c = D3.ContourDensity();
        Assert.Empty(c.Invoke([]));
    }

    // it("contourDensity(data) returns contours centered on a point")
    [Fact]
    public void ContourDensityDataReturnsContoursCenteredOnAPoint()
    {
        var c = D3.ContourDensity().Thresholds([0.00001, 0.0001]);
        foreach (var p in new[] { new double[] { 100, 100 }, [100.5, 102] })
        {
            var contour = c.Invoke([p]);
            Assert.Equal(2, contour.Count);
            foreach (var b in contour)
            {
                var a = D3.PolygonCentroid(b.Coordinates[0][0]);
                ContourAssert.InDelta(a[0], p[0], 0.1);
                ContourAssert.InDelta(a[1], p[1], 0.1);
            }
        }
    }

    // it("contourDensity.thresholds(values[])(data) returns contours for the given values")
    [Fact]
    public void ContourDensityThresholdsValuesDataReturnsContoursForTheGivenValues()
    {
        double[][] points = [[1, 0], [0, 1], [1, 1]];
        var c = D3.ContourDensity();
        var c1 = c.Invoke(points);
        var values1 = c1.Select(d => d.Value).ToList();
        var c2 = c.Thresholds(values1).Invoke(points);
        var values2 = c2.Select(d => d.Value).ToList();
        Assert.Equal(values1, values2);
    }

    // it("contourDensity.weight(…) accepts NaN weights")
    [Fact]
    public void ContourDensityWeightAcceptsNaNWeights()
    {
        double[][] points = [[1, 0, 1], [0, 1, -2], [1, 1, double.NaN]];
        var c = D3.ContourDensity().Weight(d => d[2]).Invoke(points);
        Assert.Equal(24, c.Count);
    }

    // it("contourDensity.thresholds(values[])(data) returns contours for the given values at a different cellSize")
    [Fact]
    public void ContourDensityThresholdsValuesDataReturnsContoursForTheGivenValuesAtADifferentCellSize()
    {
        double[][] points = [[1, 0], [0, 1], [1, 1]];
        var c = D3.ContourDensity().CellSize(16);
        var c1 = c.Invoke(points);
        var values1 = c1.Select(d => d.Value).ToList();
        var c2 = c.Thresholds(values1).Invoke(points);
        var values2 = c2.Select(d => d.Value).ToList();
        Assert.Equal(values1, values2);
    }

#if HAS_DSV && HAS_FETCH && HAS_SCALE
    // Gated because the isolated Contour work project does not compile Dsv/Fetch/Scale; they run in the full test
    // project and in .work/Cleanup3/ContourFull.Work.csproj. JS domain(extent(…)) coerces each value with +x, hence
    // the object overload of Domain (Extent returns double?[]).
    private static async Task<List<(double Waiting, double Eruptions)>> Faithful()
    {
        var rows = await D3.Tsv(TestPaths.Data("Contour", "data", "faithful.tsv"), D3.AutoType);
        return rows.Select(d => (Convert.ToDouble(d["waiting"]), Convert.ToDouble(d["eruptions"]))).ToList();
    }

    // it("contourDensity(data) returns nice default thresholds")
    [Fact]
    public async Task ContourDensityDataReturnsNiceDefaultThresholds()
    {
        var faithful = await Faithful();

        const double width = 960,
            height = 500,
            marginTop = 20,
            marginRight = 30,
            marginBottom = 30,
            marginLeft = 40;

        var x = D3.ScaleLinear()
            .Domain(D3.Extent(faithful, d => d.Waiting).Cast<object?>()).Nice()
            .RangeRound([marginLeft, width - marginRight]);

        var y = D3.ScaleLinear()
            .Domain(D3.Extent(faithful, d => d.Eruptions).Cast<object?>()).Nice()
            .RangeRound([height - marginBottom, marginTop]);

        var contour = D3.ContourDensity<(double Waiting, double Eruptions)>()
            .X(d => x.Invoke(d.Waiting))
            .Y(d => y.Invoke(d.Eruptions))
            .Size([width, height])
            .Bandwidth(30)
            .Invoke(faithful);

        Assert.Equal(D3.Ticks(0.0002, 0.0059, 30), contour.Select(c => c.Value));
    }

    // it("contourDensity.contours(data) preserves the specified threshold exactly")
    [Fact]
    public async Task ContourDensityContoursDataPreservesTheSpecifiedThresholdExactly()
    {
        var faithful = await Faithful();

        const double width = 960,
            height = 500,
            marginTop = 20,
            marginRight = 30,
            marginBottom = 30,
            marginLeft = 40;

        var x = D3.ScaleLinear()
            .Domain(D3.Extent(faithful, d => d.Waiting).Cast<object?>()).Nice()
            .RangeRound([marginLeft, width - marginRight]);

        var y = D3.ScaleLinear()
            .Domain(D3.Extent(faithful, d => d.Eruptions).Cast<object?>()).Nice()
            .RangeRound([height - marginBottom, marginTop]);

        var contour = D3.ContourDensity<(double Waiting, double Eruptions)>()
            .X(d => x.Invoke(d.Waiting))
            .Y(d => y.Invoke(d.Eruptions))
            .Size([width, height])
            .Bandwidth(30)
            .Contours(faithful);

        foreach (var value in D3.Ticks(0.0002, 0.006, 30))
        {
            Assert.Equal(value, contour.Invoke(value).Value);
        }
    }
#endif
}
