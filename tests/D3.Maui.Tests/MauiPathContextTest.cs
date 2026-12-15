using Microsoft.Maui.Graphics;

namespace D3Net.Maui.Tests;

/// <summary>MauiPathContext against D3's own Path (SVG string) for the same canvas calls.</summary>
public class MauiPathContextTest
{
    private static void Compare(Action<IPathContext> draw, float tolerance = 0.02f)
    {
        var d3 = new D3Net.Path();
        draw(d3);
        var expected = SvgPathParser.Parse(d3.ToString());
        var ctx = new MauiPathContext();
        draw(ctx);
        PathAssert.SameGeometry(expected, ctx.Path, tolerance);
    }

    public static TheoryData<string> Scripts => new()
    {
        "lines", "closeThenLine", "arcCw", "arcCcw", "arcFull", "arcOverFull", "arcCcwFull", "arcWrap", "arcAfterLine",
        "arcNegative", "arcZeroRadius", "arcTiny", "arcToRight", "arcToAcute", "arcToObtuse", "arcToCollinear",
        "arcToZero", "arcToFirst", "rect", "quad", "bezier", "twoSubpaths",
    };

    private static Action<IPathContext> Script(string name) => name switch
    {
        "lines" => c => { c.MoveTo(10, 10); c.LineTo(50, 20); c.LineTo(30, 60); c.ClosePath(); },
        "closeThenLine" => c => { c.MoveTo(10, 10); c.LineTo(50, 10); c.ClosePath(); c.LineTo(10, 50); c.LineTo(40, 40); },
        "arcCw" => c => c.Arc(50, 50, 40, 0, Math.PI / 2),
        "arcCcw" => c => c.Arc(50, 50, 40, 0, Math.PI / 2, true),
        "arcFull" => c => c.Arc(50, 50, 40, 0, 2 * Math.PI),
        "arcOverFull" => c => c.Arc(50, 50, 40, 1, 9),
        "arcCcwFull" => c => c.Arc(50, 50, 40, 0, -2 * Math.PI, true),
        "arcWrap" => c => c.Arc(50, 50, 40, 5, 1),
        "arcAfterLine" => c => { c.MoveTo(0, 0); c.Arc(50, 50, 40, Math.PI, 1.5 * Math.PI); c.LineTo(90, 90); },
        "arcNegative" => c => c.Arc(20, 30, 15, -2, -0.5),
        "arcZeroRadius" => c => { c.MoveTo(0, 0); c.Arc(50, 50, 0, 0, 1); c.LineTo(60, 0); },
        "arcTiny" => c => c.Arc(50, 50, 40, 0, 1e-3),
        "arcToRight" => c => { c.MoveTo(10, 10); c.ArcTo(100, 10, 100, 100, 30); c.LineTo(100, 100); },
        "arcToAcute" => c => { c.MoveTo(0, 0); c.ArcTo(100, 0, 0, 40, 10); },
        "arcToObtuse" => c => { c.MoveTo(0, 50); c.ArcTo(50, 50, 100, 20, 25); c.LineTo(100, 20); },
        "arcToCollinear" => c => { c.MoveTo(0, 0); c.ArcTo(50, 0, 100, 0, 10); },
        "arcToZero" => c => { c.MoveTo(0, 0); c.ArcTo(50, 0, 50, 50, 0); c.LineTo(50, 50); },
        "arcToFirst" => c => { c.ArcTo(20, 20, 40, 0, 5); c.LineTo(40, 0); },
        "rect" => c => { c.Rect(10, 20, 30, 40); c.LineTo(80, 80); },
        "quad" => c => { c.MoveTo(0, 0); c.QuadraticCurveTo(50, 100, 100, 0); },
        "bezier" => c => { c.MoveTo(0, 0); c.BezierCurveTo(20, 80, 80, -40, 100, 50); },
        "lineToFirst" => c => { c.LineTo(5, 5); c.LineTo(40, 5); },
        "twoSubpaths" => c => { c.MoveTo(0, 0); c.LineTo(10, 0); c.MoveTo(20, 20); c.Arc(30, 20, 10, Math.PI, 0, true); },
        _ => throw new ArgumentException(name),
    };

    [Theory]
    [MemberData(nameof(Scripts))]
    public void MatchesD3PathGeometry(string script) => Compare(Script(script));

    [Fact]
    public void ArcEndpointsAreExactAndCurvesStayOnTheCircle()
    {
        var ctx = new MauiPathContext();
        ctx.Arc(0, 0, 100, 0.3, 2.9);
        var pts = ctx.Path.Points.ToArray();
        Assert.Equal(100 * Math.Cos(0.3), pts[0].X, 3);
        Assert.Equal(100 * Math.Sin(0.3), pts[0].Y, 3);
        Assert.Equal(100 * Math.Cos(2.9), pts[^1].X, 3);
        Assert.Equal(100 * Math.Sin(2.9), pts[^1].Y, 3);
        foreach (var poly in PathFlattener.Flatten(ctx.Path, 0.001f))
            foreach (var p in poly.Points)
                Assert.InRange(Math.Sqrt(p.X * p.X + p.Y * p.Y), 99.97, 100.03);
        Assert.All(ctx.Path.SegmentTypes.Skip(1), op => Assert.Equal(PathOperation.Cubic, op));
    }

    [Fact]
    public void LineToWithoutCurrentPointActsAsMoveTo()
    {
        // d3-path writes "L5,5L40,5" (not valid SVG); a canvas treats the first lineTo as moveTo.
        var c = new MauiPathContext();
        c.LineTo(5, 5);
        c.LineTo(40, 5);
        Assert.Equal("M5,5L40,5", PathAssert.Describe(c.Path));
    }

    [Fact]
    public void RectLeavesNoStrayMoveTo()
    {
        var c = new MauiPathContext();
        c.Rect(1, 2, 3, 4);
        Assert.Equal("M1,2L4,2L4,6L1,6Z", PathAssert.Describe(c.Path));
        c.LineTo(9, 9);
        Assert.Equal("M1,2L4,2L4,6L1,6ZM1,2L9,9", PathAssert.Describe(c.Path));
    }

    [Fact]
    public void NegativeRadiusThrowsLikeCanvas()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new MauiPathContext().Arc(0, 0, -1, 0, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => { var c = new MauiPathContext(); c.MoveTo(0, 0); c.ArcTo(1, 1, 2, 0, -1); });
    }

    [Fact]
    public void D3ArcGeneratorMatches()
    {
        var arc = D3.Arc().InnerRadius(30).OuterRadius(80).CornerRadius(6).PadAngle(0.04);
        foreach (var slice in D3.Pie().Invoke([3.0, 1, 4, 1, 5, 9, 2, 6]))
        {
            var d = new ArcDatum { StartAngle = slice.StartAngle, EndAngle = slice.EndAngle, PadAngle = slice.PadAngle };
            var expected = SvgPathParser.Parse(arc.Context(null).Invoke(d));
            var actual = arc.ToPathF(d);
            PathAssert.SameGeometry(expected, actual, 0.03f);
        }
    }

    [Fact]
    public void D3CurvesAndSymbolsMatch()
    {
        double[][] pts = [[0, 10], [20, 60], [40, 30], [60, 80], [80, 20], [100, 50]];
        foreach (var curve in new[] { D3.CurveBasis, D3.CurveCardinalClosed, D3.CurveMonotoneX, D3.CurveStep, D3.CurveNatural, D3.CurveCatmullRom, D3.CurveBumpX })
        {
            var line = D3.Line().Curve(curve);
            PathAssert.SameGeometry(SvgPathParser.Parse(line.Invoke(pts)), line.ToPathF(pts));
        }
        var area = D3.Area().Y0(100).Curve(D3.CurveMonotoneX);
        PathAssert.SameGeometry(SvgPathParser.Parse(area.Invoke(pts)), area.ToPathF(pts));
        foreach (var type in D3.Symbols.Concat(D3.SymbolsStroke))
        {
            var symbol = D3.Symbol(type, 200);
            PathAssert.SameGeometry(SvgPathParser.Parse(symbol.Invoke()), symbol.ToPathF(null));
        }
    }

    [Fact]
    public void GeoPathDrawsToPathF()
    {
        var projection = D3.GeoOrthographic().Scale(100).Translate([120, 120]);
        var path = D3.GeoPath(projection);
        var graticule = D3.GeoGraticule10();
        var expected = SvgPathParser.Parse(path.Invoke(graticule));
        PathAssert.SameGeometry(expected, path.ToPathF(graticule), 0.05f);
    }

    [Fact]
    public void BuildAndCanvasHelpersRecordPaths()
    {
        var canvas = new RecordingCanvas();
        canvas.FillPath(c => c.Arc(10, 10, 5, 0, 2 * Math.PI));
        canvas.DrawPath(c => { c.MoveTo(0, 0); c.LineTo(5, 5); });
        Assert.Equal(["FillPath", "DrawPath"], canvas.Calls.Select(c => c.Op));
        Assert.Equal("M0,0L5,5", PathAssert.Describe(canvas.Calls[1].Path!).Replace(" ", ""));
    }
}
