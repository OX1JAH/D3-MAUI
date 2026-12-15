using Microsoft.Maui.Graphics;

namespace D3Net.Maui.Tests;

public class SvgPathParserTest
{
    [Theory]
    [InlineData("M10,20L30,40", "M10,20L30,40")]
    [InlineData("m10 20 l20 20", "M10,20L30,40")]
    [InlineData("M10,20 30,40 50,60", "M10,20L30,40L50,60")]
    [InlineData("m10,20 20,20 20,20", "M10,20L30,40L50,60")]
    [InlineData("M0,0H10V10H0Z", "M0,0L10,0L10,10L0,10Z")]
    [InlineData("M5,5h10v10h-10z", "M5,5L15,5L15,15L5,15Z")]
    [InlineData("M0,0C1,2 3,4 5,6S9,10 11,12", "M0,0C1,2 3,4 5,6C7,8 9,10 11,12")]
    [InlineData("M0,0Q5,10 10,0T20,0", "M0,0Q5,10 10,0Q15,-10 20,0")]
    [InlineData("M0,0S5,5 10,0", "M0,0C0,0 5,5 10,0")]
    [InlineData("M0,0T10,0", "M0,0Q0,0 10,0")]
    [InlineData("M1-2.5.5.5L3e1,1E-1", "M1,-2.5L0.5,0.5L30,0.1")]
    [InlineData("M0,0L10,0ZL5,5", "M0,0L10,0ZM0,0L5,5")]
    [InlineData("M0,0L10,0zm5,5l1,1", "M0,0L10,0ZM5,5L6,6")]
    [InlineData("  M 1 , 2  L 3 4  ", "M1,2L3,4")]
    public void ParsesCommands(string d, string expected) => Assert.Equal(expected, PathAssert.Describe(SvgPathParser.Parse(d)));

    [Fact]
    public void ArcsMatchExactGeometry()
    {
        // A half circle of radius 10 from (0,0) to (20,0), sweep 1 goes through y = +10 in SVG (y down).
        var p = SvgPathParser.Parse("M0,0A10,10 0 0 1 20,0");
        Assert.Equal(new PointF(20, 0), p.Points.Last());
        foreach (var poly in PathFlattener.Flatten(p, 0.001f))
            foreach (var pt in poly.Points)
            {
                Assert.InRange(Math.Sqrt((pt.X - 10) * (pt.X - 10) + pt.Y * pt.Y), 9.98, 10.02);
                Assert.True(pt.Y <= 0.001, $"sweep-flag 1 should go through negative y here, got {pt}");
            }
        var q = SvgPathParser.Parse("M0,0A10,10 0 0 0 20,0");
        Assert.Contains(PathFlattener.Flatten(q, 0.001f)[0].Points, pt => pt.Y > 9.9);
    }

    [Fact]
    public void ArcFlagsCompactAndRadiiScaled()
    {
        // Compact flags "011" (large-arc 0, sweep 1, then x) as written by minifiers.
        var compact = SvgPathParser.Parse("M0,0a5,5 0 0110,0");
        var spaced = SvgPathParser.Parse("M0,0a5,5 0 0 1 10,0");
        PathAssert.SameGeometry(spaced, compact, 1e-4f);
        // Radii too small are scaled up: same as exact half circle.
        PathAssert.SameGeometry(spaced, SvgPathParser.Parse("M0,0A1,1 0 0 1 10,0"), 1e-3f);
        // Zero radius is a straight line.
        Assert.Equal("M0,0L10,0", PathAssert.Describe(SvgPathParser.Parse("M0,0A0,5 0 0 1 10,0")));
    }

    [Fact]
    public void RotatedEllipticalArcMatchesParametricEllipse()
    {
        // Full ellipse rx 20, ry 10 rotated 30°, drawn as two arcs.
        double phi = Math.PI / 6;
        double c = Math.Cos(phi), s = Math.Sin(phi);
        PointF At(double t) => new((float)(50 + 20 * Math.Cos(t) * c - 10 * Math.Sin(t) * s), (float)(50 + 20 * Math.Cos(t) * s + 10 * Math.Sin(t) * c));
        var a = At(0);
        var b = At(Math.PI);
        var p = SvgPathParser.Parse(FormattableString.Invariant($"M{a.X},{a.Y}A20,10 30 1 1 {b.X},{b.Y}A20,10 30 1 1 {a.X},{a.Y}Z"));
        var expected = new PathF();
        expected.MoveTo(a);
        for (int i = 1; i <= 720; i++) expected.LineTo(At(i * Math.PI / 360));
        expected.Close();
        PathAssert.SameGeometry(expected, p, 0.02f);
    }

    [Fact]
    public void RoundTripsD3Output()
    {
        var arc = D3.Arc().InnerRadius(0).OuterRadius(50);
        var d = arc.Invoke(new ArcDatum { StartAngle = 0.2, EndAngle = 4 });
        var viaString = SvgPathParser.Parse(d);
        var direct = arc.ToPathF(new ArcDatum { StartAngle = 0.2, EndAngle = 4 });
        PathAssert.SameGeometry(viaString, direct, 0.01f);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("none")]
    public void EmptyOrInvalidGivesEmptyPath(string? d) => Assert.Equal(0, SvgPathParser.Parse(d).Count);

    [Fact]
    public void ErrorKeepsSegmentsBeforeIt()
    {
        var p = new PathF();
        Assert.False(SvgPathParser.Append(p, "M0,0L10,10L20,x"));
        Assert.Equal("M0,0L10,10", PathAssert.Describe(p));
        Assert.True(SvgPathParser.Append(new PathF(), "M0,0"));
    }
}
