// Port of d3-path/test/pathRound-test.js
using System.Text.RegularExpressions;

namespace D3Net.Tests;

public class PathRoundTest
{
    // it("pathRound() defaults to three digits of precision")
    [Fact]
    public void PathRoundDefaultsToThreeDigitsOfPrecision()
    {
        var p = D3.PathRound();
        p.MoveTo(Math.PI, Math.E);
        Assert.Equal("M3.142,2.718", p + "");
    }

    // it("pathRound(null) is equivalent to pathRound(0)")
    [Fact]
    public void PathRoundNullIsEquivalentToPathRound0()
    {
        var p = D3.PathRound(null);
        p.MoveTo(Math.PI, Math.E);
        Assert.Equal("M3,3", p + "");
    }

    // it("pathRound(digits) validates the specified digits")
    [Fact]
    public void PathRoundDigitsValidatesTheSpecifiedDigits()
    {
        Assert.Matches("invalid digits", Assert.Throws<ArgumentException>(() => D3.PathRound(double.NaN)).Message);
        Assert.Matches("invalid digits", Assert.Throws<ArgumentException>(() => D3.PathRound(-1)).Message);
    }

    // it("pathRound(digits) ignores digits if greater than 15")
    [Fact]
    public void PathRoundDigitsIgnoresDigitsIfGreaterThan15()
    {
        var p = D3.PathRound(40);
        p.MoveTo(Math.PI, Math.E);
        Assert.Equal("M3.141592653589793,2.718281828459045", p + "");
    }

    // it("pathRound.moveTo(x, y) limits the precision")
    [Fact]
    public void PathRoundMoveToXYLimitsThePrecision()
    {
        var p = D3.PathRound(1);
        p.MoveTo(123.456, 789.012);
        Assert.Equal("M123.5,789", p + "");
    }

    // it("pathRound.lineTo(x, y) limits the precision")
    [Fact]
    public void PathRoundLineToXYLimitsThePrecision()
    {
        var p = D3.PathRound(1);
        p.MoveTo(0, 0);
        p.LineTo(123.456, 789.012);
        Assert.Equal("M0,0L123.5,789", p + "");
    }

    // it("pathRound.arc(x, y, r, a0, a1, ccw) limits the precision")
    [Fact]
    public void PathRoundArcXYRA0A1CcwLimitsThePrecision()
    {
        D3Net.Path p0 = D3.Path(), p = D3.PathRound(1);
        p0.Arc(10.0001, 10.0001, 123.456, 0, Math.PI + 0.0001);
        p.Arc(10.0001, 10.0001, 123.456, 0, Math.PI + 0.0001);
        Assert.Equal(Precision(p0 + "", 1), p + "");
        p0.Arc(10.0001, 10.0001, 123.456, 0, Math.PI - 0.0001);
        p.Arc(10.0001, 10.0001, 123.456, 0, Math.PI - 0.0001);
        Assert.Equal(Precision(p0 + "", 1), p + "");
        p0.Arc(10.0001, 10.0001, 123.456, 0, Math.PI / 2, true);
        p.Arc(10.0001, 10.0001, 123.456, 0, Math.PI / 2, true);
        Assert.Equal(Precision(p0 + "", 1), p + "");
    }

    // it("pathRound.arc(x, y, r, a0, a1, false) draws two arcs for near-circular arcs with rounding")
    [Fact]
    public void PathRoundArcXYRA0A1FalseDrawsTwoArcsForNearCircularArcsWithRounding()
    {
        D3Net.Path p0 = D3.Path(), p = D3.PathRound(1);
        const double a0 = -1.5707963267948966;
        const double a1 = 4.712383653719071;
        const double a00 = a0 + (a1 - a0) / 2;
        p0.Arc(0, 0, 75, a0, a00);
        p0.Arc(0, 0, 75, a00, a1);
        p.Arc(0, 0, 75, a0, a1);
        Assert.Equal(Precision(p0 + "", 1), p + "");
    }

    // it("pathRound.arc(x, y, r, a0, a1, true) draws two arcs for near-circular arcs with rounding")
    [Fact]
    public void PathRoundArcXYRA0A1TrueDrawsTwoArcsForNearCircularArcsWithRounding()
    {
        D3Net.Path p0 = D3.Path(), p = D3.PathRound(1);
        const double a0 = 0;
        const double a1 = a0 + 1e-5;
        const double da = 2 * Math.PI - 1e-5;
        const double a00 = a0 - da / 2;
        p0.Arc(0, 0, 75, a0, a00, true);
        p0.Arc(0, 0, 75, a00, a1, true);
        p.Arc(0, 0, 75, a0, a1, true);
        Assert.Equal(Precision(p0 + "", 1), p + "");
    }

    // it("pathRound.arcTo(x1, y1, x2, y2, r) limits the precision")
    [Fact]
    public void PathRoundArcToX1Y1X2Y2RLimitsThePrecision()
    {
        D3Net.Path p0 = D3.Path(), p = D3.PathRound(1);
        p0.ArcTo(10.0001, 10.0001, 123.456, 456.789, 12345.6789);
        p.ArcTo(10.0001, 10.0001, 123.456, 456.789, 12345.6789);
        Assert.Equal(Precision(p0 + "", 1), p + "");
    }

    // it("pathRound.quadraticCurveTo(x1, y1, x, y) limits the precision")
    [Fact]
    public void PathRoundQuadraticCurveToX1Y1XYLimitsThePrecision()
    {
        D3Net.Path p0 = D3.Path(), p = D3.PathRound(1);
        p0.QuadraticCurveTo(10.0001, 10.0001, 123.456, 456.789);
        p.QuadraticCurveTo(10.0001, 10.0001, 123.456, 456.789);
        Assert.Equal(Precision(p0 + "", 1), p + "");
    }

    // it("pathRound.bezierCurveTo(x1, y1, x2, y2, x, y) limits the precision")
    [Fact]
    public void PathRoundBezierCurveToX1Y1X2Y2XYLimitsThePrecision()
    {
        D3Net.Path p0 = D3.Path(), p = D3.PathRound(1);
        p0.BezierCurveTo(10.0001, 10.0001, 123.456, 456.789, 0.007, 0.006);
        p.BezierCurveTo(10.0001, 10.0001, 123.456, 456.789, 0.007, 0.006);
        Assert.Equal(Precision(p0 + "", 1), p + "");
    }

    // it("pathRound.rect(x, y, w, h) limits the precision")
    [Fact]
    public void PathRoundRectXYWHLimitsThePrecision()
    {
        D3Net.Path p0 = D3.Path(), p = D3.PathRound(1);
        p0.Rect(10.0001, 10.0001, 123.456, 456.789);
        p.Rect(10.0001, 10.0001, 123.456, 456.789);
        Assert.Equal(Precision(p0 + "", 1), p + "");
    }

    // function precision(str, precision)
    private static string Precision(string str, int precision) =>
        Regex.Replace(str, @"-?\d+\.\d+(e-?\d+)?", m => Js.NumberToString(Js.ToNumber(Js.ToFixed(Js.ParseFloat(m.Value), precision))),
            RegexOptions.ECMAScript);
}
