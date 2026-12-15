// Port of d3-geo/test/graticule-test.js
namespace D3Net.Tests;

public class GeoGraticuleTest
{
    private static double[][] A(IEnumerable<double[]> coordinates) => coordinates.ToArray();

    private static double[] ExtentOf(IEnumerable<double[]> coordinates, Func<double[], double> f)
    {
        var e = D3.Extent(coordinates, f);
        return [e[0]!.Value, e[1]!.Value];
    }

    // it("graticule.extent() gets precision")
    [Fact]
    public void GraticuleExtentGetsPrecision()
    {
        var g = D3.GeoGraticule();
        Assert.Equal(2.5, g.Precision());
        g.Precision(999);
        Assert.Equal(999, g.Precision());
    }

    // it("graticule.extent(…) sets extentMinor and extentMajor")
    [Fact]
    public void GraticuleExtentSetsExtentMinorAndExtentMajor()
    {
        var g = D3.GeoGraticule().Extent([[-90, -45], [90, 45]]);
        Assert.Equal([[-90, -45], [90, 45]], g.ExtentMinor());
        Assert.Equal([[-90, -45], [90, 45]], g.ExtentMajor());

        var gReversed = D3.GeoGraticule().Extent([[90, 45], [-90, -45]]);
        Assert.Equal([[-90, -45], [90, 45]], gReversed.ExtentMinor());
        Assert.Equal([[-90, -45], [90, 45]], gReversed.ExtentMajor());
    }

    // it("graticule.extent() gets extentMinor")
    [Fact]
    public void GraticuleExtentGetsExtentMinor()
    {
        var g = D3.GeoGraticule().ExtentMinor([[-90, -45], [90, 45]]);
        Assert.Equal([[-90, -45], [90, 45]], g.Extent());
    }

    // it("graticule.extentMajor() default longitude ranges from 180°W (inclusive) to 180°E (exclusive)")
    [Fact]
    public void GraticuleExtentMajorDefaultLongitudeRangesFrom180WInclusiveTo180EExclusive()
    {
        var e = D3.GeoGraticule().ExtentMajor();
        Assert.Equal(-180, e[0][0]);
        Assert.Equal(+180, e[1][0]);
    }

    // it("graticule.extentMajor() default latitude ranges from 90°S (exclusive) to 90°N (exclusive)")
    [Fact]
    public void GraticuleExtentMajorDefaultLatitudeRangesFrom90SExclusiveTo90NExclusive()
    {
        var e = D3.GeoGraticule().ExtentMajor();
        Assert.Equal(-90 + 1e-6, e[0][1]);
        Assert.Equal(+90 - 1e-6, e[1][1]);
    }

    // it("graticule.extentMajor(…) coerces input values to numbers")
    // C# API is typed (double[][]); the JS string inputs are coerced via Js.ToNumber before the call.
    [Fact]
    public void GraticuleExtentMajorCoercesInputValuesToNumbers()
    {
        var g = D3.GeoGraticule().ExtentMajor([[Js.ToNumber("-90"), Js.ToNumber("-45")], [Js.ToNumber("+90"), Js.ToNumber("+45")]]);
        var e = g.ExtentMajor();
        Assert.Equal(-90, e[0][0]);
        Assert.Equal(-45, e[0][1]);
        Assert.Equal(+90, e[1][0]);
        Assert.Equal(+45, e[1][1]);
    }

    // it("graticule.extentMinor() default longitude ranges from 180°W (inclusive) to 180°E (exclusive)")
    [Fact]
    public void GraticuleExtentMinorDefaultLongitudeRangesFrom180WInclusiveTo180EExclusive()
    {
        var e = D3.GeoGraticule().ExtentMinor();
        Assert.Equal(-180, e[0][0]);
        Assert.Equal(+180, e[1][0]);
    }

    // it("graticule.extentMinor() default latitude ranges from 80°S (inclusive) to 80°N (inclusive)")
    [Fact]
    public void GraticuleExtentMinorDefaultLatitudeRangesFrom80SInclusiveTo80NInclusive()
    {
        var e = D3.GeoGraticule().ExtentMinor();
        Assert.Equal(-80 - 1e-6, e[0][1]);
        Assert.Equal(+80 + 1e-6, e[1][1]);
    }

    // it("graticule.extentMinor(…) coerces input values to numbers")
    // C# API is typed (double[][]); the JS string inputs are coerced via Js.ToNumber before the call.
    [Fact]
    public void GraticuleExtentMinorCoercesInputValuesToNumbers()
    {
        var g = D3.GeoGraticule().ExtentMinor([[Js.ToNumber("-90"), Js.ToNumber("-45")], [Js.ToNumber("+90"), Js.ToNumber("+45")]]);
        var e = g.ExtentMinor();
        Assert.Equal(-90, e[0][0]);
        Assert.Equal(-45, e[0][1]);
        Assert.Equal(+90, e[1][0]);
        Assert.Equal(+45, e[1][1]);
    }

    // it("graticule.step(…) sets the minor and major step")
    [Fact]
    public void GraticuleStepSetsTheMinorAndMajorStep()
    {
        var g = D3.GeoGraticule().Step([22.5, 22.5]);
        Assert.Equal([22.5, 22.5], g.StepMinor());
        Assert.Equal([22.5, 22.5], g.StepMajor());
    }

    // it("graticule.step() gets the minor step")
    [Fact]
    public void GraticuleStepGetsTheMinorStep()
    {
        var g = D3.GeoGraticule().StepMinor([22.5, 22.5]);
        Assert.Equal([22.5, 22.5], g.Step());
    }

    // it("graticule.stepMinor() defaults to 10°, 10°")
    [Fact]
    public void GraticuleStepMinorDefaultsTo1010() => Assert.Equal([10, 10], D3.GeoGraticule().StepMinor());

    // it("graticule.stepMinor(…) coerces input values to numbers")
    // C# API is typed (double[]); the JS string inputs are coerced via Js.ToNumber before the call.
    [Fact]
    public void GraticuleStepMinorCoercesInputValuesToNumbers()
    {
        var g = D3.GeoGraticule().StepMinor([Js.ToNumber("45"), Js.ToNumber("11.25")]);
        var s = g.StepMinor();
        Assert.Equal(45, s[0]);
        Assert.Equal(11.25, s[1]);
    }

    // it("graticule.stepMajor() defaults to 90°, 360°")
    [Fact]
    public void GraticuleStepMajorDefaultsTo90360() => Assert.Equal([90, 360], D3.GeoGraticule().StepMajor());

    // it("graticule.stepMajor(…) coerces input values to numbers")
    // C# API is typed (double[]); the JS string inputs are coerced via Js.ToNumber before the call.
    [Fact]
    public void GraticuleStepMajorCoercesInputValuesToNumbers()
    {
        var g = D3.GeoGraticule().StepMajor([Js.ToNumber("45"), Js.ToNumber("11.25")]);
        var s = g.StepMajor();
        Assert.Equal(45, s[0]);
        Assert.Equal(11.25, s[1]);
    }

    // it("graticule.lines() default longitude ranges from 180°W (inclusive) to 180°E (exclusive)")
    [Fact]
    public void GraticuleLinesDefaultLongitudeRangesFrom180WInclusiveTo180EExclusive()
    {
        var lines = D3.GeoGraticule().Lines()
            .Where(line => line.Coordinates[0][0] == line.Coordinates[1][0])
            .OrderBy(line => line.Coordinates[0][0])
            .ToList();
        Assert.Equal(-180, lines[0].Coordinates[0][0]);
        Assert.Equal(+170, lines[^1].Coordinates[0][0]);
    }

    // it("graticule.lines() default latitude ranges from 90°S (exclusive) to 90°N (exclusive)")
    [Fact]
    public void GraticuleLinesDefaultLatitudeRangesFrom90SExclusiveTo90NExclusive()
    {
        var lines = D3.GeoGraticule().Lines()
            .Where(line => line.Coordinates[0][1] == line.Coordinates[1][1])
            .OrderBy(line => line.Coordinates[0][1])
            .ToList();
        Assert.Equal(-80, lines[0].Coordinates[0][1]);
        Assert.Equal(+80, lines[^1].Coordinates[0][1]);
    }

    // it("graticule.lines() default minor longitude lines extend from 80°S to 80°N")
    [Fact]
    public void GraticuleLinesDefaultMinorLongitudeLinesExtendFrom80STo80N()
    {
        var lines = D3.GeoGraticule().Lines()
            .Where(line => line.Coordinates[0][0] == line.Coordinates[1][0])
            .Where(line => Math.Abs(line.Coordinates[0][0] % 90) > 1e-6);
        foreach (var line in lines)
            Assert.Equal([-80 - 1e-6, +80 + 1e-6], ExtentOf(line.Coordinates, p => p[1]));
    }

    // it("graticule.lines() default major longitude lines extend from 90°S to 90°N")
    [Fact]
    public void GraticuleLinesDefaultMajorLongitudeLinesExtendFrom90STo90N()
    {
        var lines = D3.GeoGraticule().Lines()
            .Where(line => line.Coordinates[0][0] == line.Coordinates[1][0])
            .Where(line => Math.Abs(line.Coordinates[0][0] % 90) < 1e-6);
        foreach (var line in lines)
            Assert.Equal([-90 + 1e-6, +90 - 1e-6], ExtentOf(line.Coordinates, p => p[1]));
    }

    // it("graticule.lines() default latitude lines extend from 180°W to 180°E")
    [Fact]
    public void GraticuleLinesDefaultLatitudeLinesExtendFrom180WTo180E()
    {
        var lines = D3.GeoGraticule().Lines()
            .Where(line => line.Coordinates[0][1] == line.Coordinates[1][1]);
        foreach (var line in lines)
            Assert.Equal([-180, +180], ExtentOf(line.Coordinates, p => p[0]));
    }

    // it("graticule.lines() returns an array of LineStrings")
    [Fact]
    public void GraticuleLinesReturnsAnArrayOfLineStrings()
    {
        var lines = D3.GeoGraticule()
            .Extent([[-90, -45], [90, 45]])
            .Step([45, 45])
            .Precision(3)
            .Lines();
        double[][][] expected = [
            [[-90,-45],[-90,45]],
            [[-45,-45],[-45,45]],
            [[0,-45],[0,45]],
            [[45,-45],[45,45]],
            [[-90,-45],[-87,-45],[-84,-45],[-81,-45],[-78,-45],[-75,-45],[-72,-45],[-69,-45],[-66,-45],[-63,-45],[-60,-45],[-57,-45],[-54,-45],[-51,-45],[-48,-45],[-45,-45],[-42,-45],[-39,-45],[-36,-45],[-33,-45],[-30,-45],[-27,-45],[-24,-45],[-21,-45],[-18,-45],[-15,-45],[-12,-45],[-9,-45],[-6,-45],[-3,-45],[0,-45],[3,-45],[6,-45],[9,-45],[12,-45],[15,-45],[18,-45],[21,-45],[24,-45],[27,-45],[30,-45],[33,-45],[36,-45],[39,-45],[42,-45],[45,-45],[48,-45],[51,-45],[54,-45],[57,-45],[60,-45],[63,-45],[66,-45],[69,-45],[72,-45],[75,-45],[78,-45],[81,-45],[84,-45],[87,-45],[90,-45]],
            [[-90,0],[-87,0],[-84,0],[-81,0],[-78,0],[-75,0],[-72,0],[-69,0],[-66,0],[-63,0],[-60,0],[-57,0],[-54,0],[-51,0],[-48,0],[-45,0],[-42,0],[-39,0],[-36,0],[-33,0],[-30,0],[-27,0],[-24,0],[-21,0],[-18,0],[-15,0],[-12,0],[-9,0],[-6,0],[-3,0],[0,0],[3,0],[6,0],[9,0],[12,0],[15,0],[18,0],[21,0],[24,0],[27,0],[30,0],[33,0],[36,0],[39,0],[42,0],[45,0],[48,0],[51,0],[54,0],[57,0],[60,0],[63,0],[66,0],[69,0],[72,0],[75,0],[78,0],[81,0],[84,0],[87,0],[90,0]]
        ];
        Assert.Equal(expected.Length, lines.Count);
        for (var i = 0; i < expected.Length; i++)
        {
            Assert.Equal("LineString", lines[i].Type);
            Assert.Equal(expected[i], A(lines[i].Coordinates));
        }
    }

    // it("graticule() returns a MultiLineString of all lines")
    [Fact]
    public void GraticuleReturnsAMultiLineStringOfAllLines()
    {
        var g = D3.GeoGraticule()
            .Extent([[-90, -45], [90, 45]])
            .Step([45, 45])
            .Precision(3);
        var actual = g.Invoke();
        Assert.Equal("MultiLineString", actual.Type);
        Assert.Equal(g.Lines().Select(line => A(line.Coordinates)).ToArray(), actual.Coordinates.Select(A).ToArray());
    }

    // it("graticule.outline() returns a Polygon encompassing the major extent")
    [Fact]
    public void GraticuleOutlineReturnsAPolygonEncompassingTheMajorExtent()
    {
        var outline = D3.GeoGraticule()
            .ExtentMajor([[-90, -45], [90, 45]])
            .Precision(3)
            .Outline();
        double[][] expected = [[-90,-45],[-90,45], [-87,45],[-84,45],[-81,45],[-78,45],[-75,45],[-72,45],[-69,45],[-66,45],[-63,45],[-60,45],[-57,45],[-54,45],[-51,45],[-48,45],[-45,45],[-42,45],[-39,45],[-36,45],[-33,45],[-30,45],[-27,45],[-24,45],[-21,45],[-18,45],[-15,45],[-12,45],[-9,45],[-6,45],[-3,45],[0,45],[3,45],[6,45],[9,45],[12,45],[15,45],[18,45],[21,45],[24,45],[27,45],[30,45],[33,45],[36,45],[39,45],[42,45],[45,45],[48,45],[51,45],[54,45],[57,45],[60,45],[63,45],[66,45],[69,45],[72,45],[75,45],[78,45],[81,45],[84,45],[87,45], [90,45],[90,-45], [87,-45],[84,-45],[81,-45],[78,-45],[75,-45],[72,-45],[69,-45],[66,-45],[63,-45],[60,-45],[57,-45],[54,-45],[51,-45],[48,-45],[45,-45],[42,-45],[39,-45],[36,-45],[33,-45],[30,-45],[27,-45],[24,-45],[21,-45],[18,-45],[15,-45],[12,-45],[9,-45],[6,-45],[3,-45],[0,-45],[-3,-45],[-6,-45],[-9,-45],[-12,-45],[-15,-45],[-18,-45],[-21,-45],[-24,-45],[-27,-45],[-30,-45],[-33,-45],[-36,-45],[-39,-45],[-42,-45],[-45,-45],[-48,-45],[-51,-45],[-54,-45],[-57,-45],[-60,-45],[-63,-45],[-66,-45],[-69,-45],[-72,-45],[-75,-45],[-78,-45],[-81,-45],[-84,-45],[-87,-45],[-90,-45]];
        Assert.Equal("Polygon", outline.Type);
        Assert.Single(outline.Coordinates);
        Assert.Equal(expected, A(outline.Coordinates[0]));
    }
}
