// Extra tests for d3-path (not in upstream): exact, character-level output compared with node d3@7.9.2.
namespace D3Net.Tests;

public class ExtraPathTest
{
    // full precision moveTo/lineTo of awkward numbers — expected value from node d3@7.9.2
    [Fact]
    public void FullPrecisionMoveToLineToOfAwkwardNumbers()
    {
        var p = D3.Path();
        p.MoveTo(0.30000000000000004, 0.3333333333333333);
        p.LineTo(1e+21, 1e-7);
        p.LineTo(-0.0, 123456789.12345679);
        p.LineTo(double.NaN, double.PositiveInfinity);
        p.LineTo(double.NegativeInfinity, 5e-324);
        Assert.Equal("M0.30000000000000004,0.3333333333333333L1e+21,1e-7L0,123456789.12345679LNaN,InfinityL-Infinity,5e-324", p.ToString());
    }

    // arc quarter circles in all directions — expected value from node d3@7.9.2
    [Fact]
    public void ArcQuarterCirclesInAllDirections()
    {
        var p = D3.Path();
        p.Arc(0, 0, 10, 0, 1.5707963267948966);
        p.Arc(0, 0, 10, 1.5707963267948966, 3.141592653589793, true);
        p.Arc(3.3, 4.4, 7.7, 1, 2, false);
        p.Arc(3.3, 4.4, 7.7, 1, 2, true);
        Assert.Equal("M10,0A10,10,0,0,1,6.123233995736766e-16,10A10,10,0,1,0,-10,1.2246467991473533e-15L7.460327755184676,10.879326583020804A7.7,7.7,0,0,1,0.0956693585870032,11.40159018655775L7.460327755184676,10.879326583020804A7.7,7.7,0,1,0,0.0956693585870032,11.40159018655775", p.ToString());
    }

    // arc full circle from empty path — expected value from node d3@7.9.2
    [Fact]
    public void ArcFullCircleFromEmptyPath()
    {
        var p = D3.Path();
        p.Arc(1.5, 2.5, 3.25, 0.3, 6.583185307179586);
        Assert.Equal("M4.60484358965822,3.4604406716493536A3.25,3.25,0,1,1,-1.6048435896582194,1.5395593283506464A3.25,3.25,0,1,1,4.60484358965822,3.4604406716493536", p.ToString());
    }

    // arc negative angle range wraps — expected value from node d3@7.9.2
    [Fact]
    public void ArcNegativeAngleRangeWraps()
    {
        var p = D3.Path();
        p.MoveTo(1, 1);
        p.Arc(0, 0, 5, -7, -3);
        p.Arc(0, 0, 5, 4, -9, true);
        Assert.Equal("M1,1L3.769511271716523,-3.2849329935939453A5,5,0,1,1,-4.949962483002227,-0.7056000402993361L-3.2682181043180596,-3.7840124765396412A5,5,0,1,0,3.2682181043180596,3.7840124765396412A5,5,0,1,0,-3.2682181043180596,-3.7840124765396412", p.ToString());
    }

    // arcTo general cases — expected value from node d3@7.9.2
    [Fact]
    public void ArcToGeneralCases()
    {
        var p = D3.Path();
        p.MoveTo(10, 10);
        p.ArcTo(100, 10, 100, 100, 30);
        p.ArcTo(50, 200, 0, 10, 17.3);
        p.ArcTo(-20, -20, 40, -80, 5);
        Assert.Equal("M10,10L70,10A30,30,0,0,1,100,40L67.93793864742216,142.59859632824907A17.3,17.3,0,0,1,34.695045532772376,141.84117302453504L-19.006033129234968,-17.058878683705423A5,5,0,0,1,-17.804759154746254,-22.195240845253746", p.ToString());
    }

    // arcTo with huge radius — expected value from node d3@7.9.2
    [Fact]
    public void ArcToWithHugeRadius()
    {
        var p = D3.Path();
        p.MoveTo(0, 0);
        p.ArcTo(10, 0, 10, 10, 1000000);
        Assert.Equal("M0,0L-999989.9999999999,0A1000000,1000000,0,0,1,10,999999.9999999999", p.ToString());
    }

    // closePath returns to subpath start for arc continuity — expected value from node d3@7.9.2
    [Fact]
    public void ClosePathReturnsToSubpathStartForArcContinuity()
    {
        var p = D3.Path();
        p.MoveTo(5, 5);
        p.LineTo(50, 5);
        p.ClosePath();
        p.Arc(5, 5, 10, 0, 1);
        Assert.Equal("M5,5L50,5ZL15,5A10,10,0,0,1,10.403023058681399,13.414709848078965", p.ToString());
    }

    // rect with negative and fractional sizes — expected value from node d3@7.9.2
    [Fact]
    public void RectWithNegativeAndFractionalSizes()
    {
        var p = D3.Path();
        p.Rect(0.5, -0.25, -3.75, 0.001);
        Assert.Equal("M0.5,-0.25h-3.75v0.001h3.75Z", p.ToString());
    }

    // quadratic and bezier — expected value from node d3@7.9.2
    [Fact]
    public void QuadraticAndBezier()
    {
        var p = D3.Path();
        p.MoveTo(0, 0);
        p.QuadraticCurveTo(0.14285714285714285, 0.2857142857142857, 0.42857142857142855, 0.5714285714285714);
        p.BezierCurveTo(-0.3333333333333333, 1e-10, 2e+25, -0.5, 9.999999, 7);
        Assert.Equal("M0,0Q0.14285714285714285,0.2857142857142857,0.42857142857142855,0.5714285714285714C-0.3333333333333333,1e-10,2e+25,-0.5,9.999999,7", p.ToString());
    }

    // pathRound(2) everything — expected value from node d3@7.9.2
    [Fact]
    public void PathRound2Everything()
    {
        var p = D3.PathRound(2);
        p.MoveTo(1.005, 2.675);
        p.LineTo(-1.005, -2.675);
        p.QuadraticCurveTo(0.125, 0.375, -0.125, -0.375);
        p.BezierCurveTo(1e-9, -1e-9, 123.4567, 0.995, 0.994, -0.5);
        p.ArcTo(10, 10, 20, 0, 3.14159);
        p.Arc(5, 5, 2.5, 0, 4);
        p.Rect(0.001, 0.004, 0.005, -0.005);
        p.ClosePath();
        Assert.Equal("M1,2.68L-1,-2.67Q0.13,0.38,-0.12,-0.37C0,0,123.46,1,0.99,-0.5L7.79,7.43A3.14,3.14,0,0,0,12.4,7.6L7.5,5A2.5,2.5,0,1,1,3.37,3.11M0,0h0.01v0h0ZZ", p.ToString());
    }

    // pathRound(0) arcs — expected value from node d3@7.9.2
    [Fact]
    public void PathRound0Arcs()
    {
        var p = D3.PathRound(0);
        p.Arc(0, 0, 10.4, 0, 4.71238898038469);
        p.Arc(0, 0, 10.6, 0, 6.283185307179586, true);
        Assert.Equal("M10,0A10,10,0,1,1,0,-10L11,0A11,11,0,1,0,-11,0A11,11,0,1,0,11,0", p.ToString());
    }

    // pathRound(15) keeps rounding — expected value from node d3@7.9.2
    [Fact]
    public void PathRound15KeepsRounding()
    {
        var p = D3.PathRound(15);
        p.MoveTo(3.141592653589793, 2.718281828459045);
        p.LineTo(0.30000000000000004, 0.3333333333333333);
        Assert.Equal("M3.141592653589793,2.718281828459045L0.3,0.333333333333333", p.ToString());
    }

    // pathRound(16) is full precision — expected value from node d3@7.9.2
    [Fact]
    public void PathRound16IsFullPrecision()
    {
        var p = D3.PathRound(16);
        p.MoveTo(3.141592653589793, 2.718281828459045);
        p.LineTo(0.30000000000000004, 0.3333333333333333);
        Assert.Equal("M3.141592653589793,2.718281828459045L0.30000000000000004,0.3333333333333333", p.ToString());
    }

    // pathRound(2.9) floors the digits — expected value from node d3@7.9.2
    [Fact]
    public void PathRound29FloorsTheDigits()
    {
        var p = D3.PathRound(2.9);
        p.MoveTo(3.141592653589793, 2.718281828459045);
        Assert.Equal("M3.14,2.72", p.ToString());
    }

    // pathRound(3) near-circle double arc — expected value from node d3@7.9.2
    [Fact]
    public void PathRound3NearCircleDoubleArc()
    {
        var p = D3.PathRound(3);
        p.Arc(0, 0, 100, 0, 6.283184307179586);
        Assert.Equal("M100,0A100,100,0,0,1,-100,0A100,100,0,0,1,100,0", p.ToString());
    }

    // error messages — expected value from node d3@7.9.2
    // (path().arc(0,0,-1.5,0,1) → "negative radius: -1.5"; pathRound(-0.5) → "invalid digits: -0.5"; pathRound(NaN) → "invalid digits: NaN")
    [Fact]
    public void ErrorMessagesMatchJs()
    {
        Assert.Equal("negative radius: -1.5", Assert.Throws<ArgumentException>(() => D3.Path().Arc(0, 0, -1.5, 0, 1)).Message);
        Assert.Equal("negative radius: -1.5", Assert.Throws<ArgumentException>(() => D3.Path().ArcTo(0, 0, 1, 1, -1.5)).Message);
        Assert.Equal("invalid digits: -0.5", Assert.Throws<ArgumentException>(() => D3.PathRound(-0.5)).Message);
        Assert.Equal("invalid digits: NaN", Assert.Throws<ArgumentException>(() => D3.PathRound(double.NaN)).Message);
    }

    // Path is usable through the IPathContext interface (the C# form of the JS "context" duck type).
    [Fact]
    public void PathImplementsIPathContext()
    {
        IPathContext context = D3.Path();
        context.MoveTo(150, 100);
        context.Arc(100, 100, 50, 0, Math.PI / 2);
        context.LineTo(0, 0);
        context.QuadraticCurveTo(1, 2, 3, 4);
        context.BezierCurveTo(1, 2, 3, 4, 5, 6);
        context.ArcTo(10, 10, 20, 0, 0);
        context.Rect(1, 2, 3, 4);
        context.ClosePath();
        Assert.Equal("M150,100A50,50,0,0,1,100,150L0,0Q1,2,3,4C1,2,3,4,5,6L10,10M1,2h3v4h-3ZZ", context.ToString());
    }
}
