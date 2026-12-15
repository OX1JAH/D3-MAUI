// Port of d3-path/test/path-test.js
namespace D3Net.Tests;

public class PathTest
{
    // it("path is an instanceof path")
    [Fact]
    public void PathIsAnInstanceofPath()
    {
        var p = D3.Path();
        Assert.IsType<D3Net.Path>(p);
        PathAssert.AssertPathEqual(p, "");
    }

    // it("path.moveTo(x, y) appends an M command")
    [Fact]
    public void PathMoveToXYAppendsAnMCommand()
    {
        var p = D3.Path(); p.MoveTo(150, 50);
        PathAssert.AssertPathEqual(p, "M150,50");
        p.LineTo(200, 100);
        PathAssert.AssertPathEqual(p, "M150,50L200,100");
        p.MoveTo(100, 50);
        PathAssert.AssertPathEqual(p, "M150,50L200,100M100,50");
    }

    // it("path.closePath() appends a Z command")
    [Fact]
    public void PathClosePathAppendsAZCommand()
    {
        var p = D3.Path(); p.MoveTo(150, 50);
        PathAssert.AssertPathEqual(p, "M150,50");
        p.ClosePath();
        PathAssert.AssertPathEqual(p, "M150,50Z");
        p.ClosePath();
        PathAssert.AssertPathEqual(p, "M150,50ZZ");
    }

    // it("path.closePath() does nothing if the path is empty")
    [Fact]
    public void PathClosePathDoesNothingIfThePathIsEmpty()
    {
        var p = D3.Path();
        PathAssert.AssertPathEqual(p, "");
        p.ClosePath();
        PathAssert.AssertPathEqual(p, "");
    }

    // it("path.lineTo(x, y) appends an L command")
    [Fact]
    public void PathLineToXYAppendsAnLCommand()
    {
        var p = D3.Path(); p.MoveTo(150, 50);
        PathAssert.AssertPathEqual(p, "M150,50");
        p.LineTo(200, 100);
        PathAssert.AssertPathEqual(p, "M150,50L200,100");
        p.LineTo(100, 50);
        PathAssert.AssertPathEqual(p, "M150,50L200,100L100,50");
    }

    // it("path.quadraticCurveTo(x1, y1, x, y) appends a Q command")
    [Fact]
    public void PathQuadraticCurveToX1Y1XYAppendsAQCommand()
    {
        var p = D3.Path(); p.MoveTo(150, 50);
        PathAssert.AssertPathEqual(p, "M150,50");
        p.QuadraticCurveTo(100, 50, 200, 100);
        PathAssert.AssertPathEqual(p, "M150,50Q100,50,200,100");
    }

    // it("path.bezierCurveTo(x1, y1, x, y) appends a C command")
    [Fact]
    public void PathBezierCurveToX1Y1XYAppendsACCommand()
    {
        var p = D3.Path(); p.MoveTo(150, 50);
        PathAssert.AssertPathEqual(p, "M150,50");
        p.BezierCurveTo(100, 50, 0, 24, 200, 100);
        PathAssert.AssertPathEqual(p, "M150,50C100,50,0,24,200,100");
    }

    // it("path.arc(x, y, radius, startAngle, endAngle) throws an error if the radius is negative")
    [Fact]
    public void PathArcXYRadiusStartAngleEndAngleThrowsAnErrorIfTheRadiusIsNegative()
    {
        var p = D3.Path(); p.MoveTo(150, 100);
        Assert.Contains("negative radius", Assert.Throws<ArgumentException>(() => p.Arc(100, 100, -50, 0, Math.PI / 2)).Message);
    }

    // it("path.arc(x, y, radius, startAngle, endAngle) may append only an M command if the radius is zero")
    [Fact]
    public void PathArcXYRadiusStartAngleEndAngleMayAppendOnlyAnMCommandIfTheRadiusIsZero()
    {
        var p = D3.Path(); p.Arc(100, 100, 0, 0, Math.PI / 2);
        PathAssert.AssertPathEqual(p, "M100,100");
    }

    // it("path.arc(x, y, radius, startAngle, endAngle) may append only an L command if the radius is zero")
    [Fact]
    public void PathArcXYRadiusStartAngleEndAngleMayAppendOnlyAnLCommandIfTheRadiusIsZero()
    {
        var p = D3.Path(); p.MoveTo(0, 0); p.Arc(100, 100, 0, 0, Math.PI / 2);
        PathAssert.AssertPathEqual(p, "M0,0L100,100");
    }

    // it("path.arc(x, y, radius, startAngle, endAngle) may append only an M command if the angle is zero")
    [Fact]
    public void PathArcXYRadiusStartAngleEndAngleMayAppendOnlyAnMCommandIfTheAngleIsZero()
    {
        var p = D3.Path(); p.Arc(100, 100, 0, 0, 0);
        PathAssert.AssertPathEqual(p, "M100,100");
    }

    // it("path.arc(x, y, radius, startAngle, endAngle) may append only an M command if the angle is near zero")
    [Fact]
    public void PathArcXYRadiusStartAngleEndAngleMayAppendOnlyAnMCommandIfTheAngleIsNearZero()
    {
        var p = D3.Path(); p.Arc(100, 100, 0, 0, 1e-16);
        PathAssert.AssertPathEqual(p, "M100,100");
    }

    // it("path.arc(x, y, radius, startAngle, endAngle) may append an M command if the path was empty")
    [Fact]
    public void PathArcXYRadiusStartAngleEndAngleMayAppendAnMCommandIfThePathWasEmpty()
    {
        var p1 = D3.Path(); p1.Arc(100, 100, 50, 0, Math.PI * 2);
        PathAssert.AssertPathEqual(p1, "M150,100A50,50,0,1,1,50,100A50,50,0,1,1,150,100");
        var p2 = D3.Path(); p2.Arc(0, 50, 50, -Math.PI / 2, 0);
        PathAssert.AssertPathEqual(p2, "M0,0A50,50,0,0,1,50,50");
    }

    // it("path.arc(x, y, radius, startAngle, endAngle) may append an L command if the arc doesn’t start at the current point")
    [Fact]
    public void PathArcXYRadiusStartAngleEndAngleMayAppendAnLCommandIfTheArcDoesntStartAtTheCurrentPoint()
    {
        var p = D3.Path(); p.MoveTo(100, 100); p.Arc(100, 100, 50, 0, Math.PI * 2);
        PathAssert.AssertPathEqual(p, "M100,100L150,100A50,50,0,1,1,50,100A50,50,0,1,1,150,100");
    }

    // it("path.arc(x, y, radius, startAngle, endAngle) appends a single A command if the angle is less than π")
    [Fact]
    public void PathArcXYRadiusStartAngleEndAngleAppendsASingleACommandIfTheAngleIsLessThanPi()
    {
        var p = D3.Path(); p.MoveTo(150, 100); p.Arc(100, 100, 50, 0, Math.PI / 2);
        PathAssert.AssertPathEqual(p, "M150,100A50,50,0,0,1,100,150");
    }

    // it("path.arc(x, y, radius, startAngle, endAngle) appends a single A command if the angle is less than τ")
    [Fact]
    public void PathArcXYRadiusStartAngleEndAngleAppendsASingleACommandIfTheAngleIsLessThanTau()
    {
        var p = D3.Path(); p.MoveTo(150, 100); p.Arc(100, 100, 50, 0, Math.PI * 1);
        PathAssert.AssertPathEqual(p, "M150,100A50,50,0,1,1,50,100");
    }

    // it("path.arc(x, y, radius, startAngle, endAngle) appends two A commands if the angle is greater than τ")
    [Fact]
    public void PathArcXYRadiusStartAngleEndAngleAppendsTwoACommandsIfTheAngleIsGreaterThanTau()
    {
        var p = D3.Path(); p.MoveTo(150, 100); p.Arc(100, 100, 50, 0, Math.PI * 2);
        PathAssert.AssertPathEqual(p, "M150,100A50,50,0,1,1,50,100A50,50,0,1,1,150,100");
    }

    // it("path.arc(x, y, radius, 0, π/2, false) draws a small clockwise arc")
    [Fact]
    public void PathArcXYRadius0Pi2FalseDrawsASmallClockwiseArc()
    {
        var p = D3.Path(); p.MoveTo(150, 100); p.Arc(100, 100, 50, 0, Math.PI / 2, false);
        PathAssert.AssertPathEqual(p, "M150,100A50,50,0,0,1,100,150");
    }

    // it("path.arc(x, y, radius, -π/2, 0, false) draws a small clockwise arc")
    [Fact]
    public void PathArcXYRadiusPi20FalseDrawsASmallClockwiseArc()
    {
        var p = D3.Path(); p.MoveTo(100, 50); p.Arc(100, 100, 50, -Math.PI / 2, 0, false);
        PathAssert.AssertPathEqual(p, "M100,50A50,50,0,0,1,150,100");
    }

    // it("path.arc(x, y, radius, 0, ε, true) draws an anticlockwise circle")
    [Fact]
    public void PathArcXYRadius0EpsilonTrueDrawsAnAnticlockwiseCircle()
    {
        var p = D3.Path(); p.MoveTo(150, 100); p.Arc(100, 100, 50, 0, 1e-16, true);
        PathAssert.AssertPathEqual(p, "M150,100A50,50,0,1,0,50,100A50,50,0,1,0,150,100");
    }

    // it("path.arc(x, y, radius, 0, ε, false) draws nothing")
    [Fact]
    public void PathArcXYRadius0EpsilonFalseDrawsNothing()
    {
        var p = D3.Path(); p.MoveTo(150, 100); p.Arc(100, 100, 50, 0, 1e-16, false);
        PathAssert.AssertPathEqual(p, "M150,100");
    }

    // it("path.arc(x, y, radius, 0, -ε, true) draws nothing")
    [Fact]
    public void PathArcXYRadius0EpsilonTrueDrawsNothing()
    {
        var p = D3.Path(); p.MoveTo(150, 100); p.Arc(100, 100, 50, 0, -1e-16, true);
        PathAssert.AssertPathEqual(p, "M150,100");
    }

    // it("path.arc(x, y, radius, 0, -ε, false) draws a clockwise circle")
    [Fact]
    public void PathArcXYRadius0EpsilonFalseDrawsAClockwiseCircle()
    {
        var p = D3.Path(); p.MoveTo(150, 100); p.Arc(100, 100, 50, 0, -1e-16, false);
        PathAssert.AssertPathEqual(p, "M150,100A50,50,0,1,1,50,100A50,50,0,1,1,150,100");
    }

    // it("path.arc(x, y, radius, 0, τ, true) draws an anticlockwise circle")
    [Fact]
    public void PathArcXYRadius0TauTrueDrawsAnAnticlockwiseCircle()
    {
        var p = D3.Path(); p.MoveTo(150, 100); p.Arc(100, 100, 50, 0, 2 * Math.PI, true);
        PathAssert.AssertPathEqual(p, "M150,100A50,50,0,1,0,50,100A50,50,0,1,0,150,100");
    }

    // it("path.arc(x, y, radius, 0, τ, false) draws a clockwise circle")
    [Fact]
    public void PathArcXYRadius0TauFalseDrawsAClockwiseCircle()
    {
        var p = D3.Path(); p.MoveTo(150, 100); p.Arc(100, 100, 50, 0, 2 * Math.PI, false);
        PathAssert.AssertPathEqual(p, "M150,100A50,50,0,1,1,50,100A50,50,0,1,1,150,100");
    }

    // it("path.arc(x, y, radius, 0, τ + ε, true) draws an anticlockwise circle")
    [Fact]
    public void PathArcXYRadius0TauEpsilonTrueDrawsAnAnticlockwiseCircle()
    {
        var p = D3.Path(); p.MoveTo(150, 100); p.Arc(100, 100, 50, 0, 2 * Math.PI + 1e-13, true);
        PathAssert.AssertPathEqual(p, "M150,100A50,50,0,1,0,50,100A50,50,0,1,0,150,100");
    }

    // it("path.arc(x, y, radius, 0, τ - ε, false) draws a clockwise circle")
    [Fact]
    public void PathArcXYRadius0TauEpsilonFalseDrawsAClockwiseCircle()
    {
        var p = D3.Path(); p.MoveTo(150, 100); p.Arc(100, 100, 50, 0, 2 * Math.PI - 1e-13, false);
        PathAssert.AssertPathEqual(p, "M150,100A50,50,0,1,1,50,100A50,50,0,1,1,150,100");
    }

    // it("path.arc(x, y, radius, τ, 0, true) draws an anticlockwise circle")
    [Fact]
    public void PathArcXYRadiusTau0TrueDrawsAnAnticlockwiseCircle()
    {
        var p = D3.Path(); p.MoveTo(150, 100); p.Arc(100, 100, 50, 0, 2 * Math.PI, true);
        PathAssert.AssertPathEqual(p, "M150,100A50,50,0,1,0,50,100A50,50,0,1,0,150,100");
    }

    // it("path.arc(x, y, radius, τ, 0, false) draws a clockwise circle")
    [Fact]
    public void PathArcXYRadiusTau0FalseDrawsAClockwiseCircle()
    {
        var p = D3.Path(); p.MoveTo(150, 100); p.Arc(100, 100, 50, 0, 2 * Math.PI, false);
        PathAssert.AssertPathEqual(p, "M150,100A50,50,0,1,1,50,100A50,50,0,1,1,150,100");
    }

    // it("path.arc(x, y, radius, 0, 13π/2, false) draws a clockwise circle")
    [Fact]
    public void PathArcXYRadius013Pi2FalseDrawsAClockwiseCircle()
    {
        var p = D3.Path(); p.MoveTo(150, 100); p.Arc(100, 100, 50, 0, 13 * Math.PI / 2, false);
        PathAssert.AssertPathEqual(p, "M150,100A50,50,0,1,1,50,100A50,50,0,1,1,150,100");
    }

    // it("path.arc(x, y, radius, 13π/2, 0, false) draws a big clockwise arc")
    [Fact]
    public void PathArcXYRadius13Pi20FalseDrawsABigClockwiseArc()
    {
        var p = D3.Path(); p.MoveTo(100, 150); p.Arc(100, 100, 50, 13 * Math.PI / 2, 0, false);
        PathAssert.AssertPathEqual(p, "M100,150A50,50,0,1,1,150,100");
    }

    // it("path.arc(x, y, radius, π/2, 0, false) draws a big clockwise arc")
    [Fact]
    public void PathArcXYRadiusPi20FalseDrawsABigClockwiseArc()
    {
        var p = D3.Path(); p.MoveTo(100, 150); p.Arc(100, 100, 50, Math.PI / 2, 0, false);
        PathAssert.AssertPathEqual(p, "M100,150A50,50,0,1,1,150,100");
    }

    // it("path.arc(x, y, radius, 3π/2, 0, false) draws a small clockwise arc")
    [Fact]
    public void PathArcXYRadius3Pi20FalseDrawsASmallClockwiseArc()
    {
        var p = D3.Path(); p.MoveTo(100, 50); p.Arc(100, 100, 50, 3 * Math.PI / 2, 0, false);
        PathAssert.AssertPathEqual(p, "M100,50A50,50,0,0,1,150,100");
    }

    // it("path.arc(x, y, radius, 15π/2, 0, false) draws a small clockwise arc")
    [Fact]
    public void PathArcXYRadius15Pi20FalseDrawsASmallClockwiseArc()
    {
        var p = D3.Path(); p.MoveTo(100, 50); p.Arc(100, 100, 50, 15 * Math.PI / 2, 0, false);
        PathAssert.AssertPathEqual(p, "M100,50A50,50,0,0,1,150,100");
    }

    // it("path.arc(x, y, radius, 0, π/2, true) draws a big anticlockwise arc")
    [Fact]
    public void PathArcXYRadius0Pi2TrueDrawsABigAnticlockwiseArc()
    {
        var p = D3.Path(); p.MoveTo(150, 100); p.Arc(100, 100, 50, 0, Math.PI / 2, true);
        PathAssert.AssertPathEqual(p, "M150,100A50,50,0,1,0,100,150");
    }

    // it("path.arc(x, y, radius, -π/2, 0, true) draws a big anticlockwise arc")
    [Fact]
    public void PathArcXYRadiusPi20TrueDrawsABigAnticlockwiseArc()
    {
        var p = D3.Path(); p.MoveTo(100, 50); p.Arc(100, 100, 50, -Math.PI / 2, 0, true);
        PathAssert.AssertPathEqual(p, "M100,50A50,50,0,1,0,150,100");
    }

    // it("path.arc(x, y, radius, -13π/2, 0, true) draws a big anticlockwise arc")
    [Fact]
    public void PathArcXYRadius13Pi20TrueDrawsABigAnticlockwiseArc()
    {
        var p = D3.Path(); p.MoveTo(100, 50); p.Arc(100, 100, 50, -13 * Math.PI / 2, 0, true);
        PathAssert.AssertPathEqual(p, "M100,50A50,50,0,1,0,150,100");
    }

    // it("path.arc(x, y, radius, -13π/2, 0, false) draws a big clockwise arc")
    [Fact]
    public void PathArcXYRadius13Pi20FalseDrawsABigClockwiseArc2()
    {
        var p = D3.Path(); p.MoveTo(150, 100); p.Arc(100, 100, 50, 0, -13 * Math.PI / 2, false);
        PathAssert.AssertPathEqual(p, "M150,100A50,50,0,1,1,100,50");
    }

    // it("path.arc(x, y, radius, 0, 13π/2, true) draws a big anticlockwise arc")
    [Fact]
    public void PathArcXYRadius013Pi2TrueDrawsABigAnticlockwiseArc()
    {
        var p = D3.Path(); p.MoveTo(150, 100); p.Arc(100, 100, 50, 0, 13 * Math.PI / 2, true);
        PathAssert.AssertPathEqual(p, "M150,100A50,50,0,1,0,100,150");
    }

    // it("path.arc(x, y, radius, π/2, 0, true) draws a small anticlockwise arc")
    [Fact]
    public void PathArcXYRadiusPi20TrueDrawsASmallAnticlockwiseArc()
    {
        var p = D3.Path(); p.MoveTo(100, 150); p.Arc(100, 100, 50, Math.PI / 2, 0, true);
        PathAssert.AssertPathEqual(p, "M100,150A50,50,0,0,0,150,100");
    }

    // it("path.arc(x, y, radius, 3π/2, 0, true) draws a big anticlockwise arc")
    [Fact]
    public void PathArcXYRadius3Pi20TrueDrawsABigAnticlockwiseArc()
    {
        var p = D3.Path(); p.MoveTo(100, 50); p.Arc(100, 100, 50, 3 * Math.PI / 2, 0, true);
        PathAssert.AssertPathEqual(p, "M100,50A50,50,0,1,0,150,100");
    }

    // it("path.arc(x, y, radius, π/2, 0, truthy) draws a small anticlockwise arc")
    [Fact]
    public void PathArcXYRadiusPi20TruthyDrawsASmallAnticlockwiseArc()
    {
        foreach (object? trueish in new object?[] { 1, "1", true, 10, "3", "string" })
        {
            var p = D3.Path(); p.MoveTo(100, 150); p.Arc(100, 100, 50, Math.PI / 2, 0, trueish);
            PathAssert.AssertPathEqual(p, "M100,150A50,50,0,0,0,150,100");
        }
    }

    // it("path.arc(x, y, radius, 0, π/2, falsy) draws a small clockwise arc")
    [Fact]
    public void PathArcXYRadius0Pi2FalsyDrawsASmallClockwiseArc()
    {
        foreach (object? falseish in new object?[] { 0, null, null /* undefined */ })
        {
            var p = D3.Path(); p.MoveTo(150, 100); p.Arc(100, 100, 50, 0, Math.PI / 2, falseish);
            PathAssert.AssertPathEqual(p, "M150,100A50,50,0,0,1,100,150");
        }
    }

    // it("path.arcTo(x1, y1, x2, y2, radius) throws an error if the radius is negative")
    [Fact]
    public void PathArcToX1Y1X2Y2RadiusThrowsAnErrorIfTheRadiusIsNegative()
    {
        var p = D3.Path(); p.MoveTo(150, 100);
        Assert.Contains("negative radius", Assert.Throws<ArgumentException>(() => p.ArcTo(270, 39, 163, 100, -53)).Message);
    }

    // it("path.arcTo(x1, y1, x2, y2, radius) appends an M command if the path was empty")
    [Fact]
    public void PathArcToX1Y1X2Y2RadiusAppendsAnMCommandIfThePathWasEmpty()
    {
        var p = D3.Path(); p.ArcTo(270, 39, 163, 100, 53);
        PathAssert.AssertPathEqual(p, "M270,39");
    }

    // it("path.arcTo(x1, y1, x2, y2, radius) does nothing if the previous point was ⟨x1,y1⟩")
    [Fact]
    public void PathArcToX1Y1X2Y2RadiusDoesNothingIfThePreviousPointWasX1Y1()
    {
        var p = D3.Path(); p.MoveTo(270, 39); p.ArcTo(270, 39, 163, 100, 53);
        PathAssert.AssertPathEqual(p, "M270,39");
    }

    // it("path.arcTo(x1, y1, x2, y2, radius) appends an L command if the previous point, ⟨x1,y1⟩ and ⟨x2,y2⟩ are collinear")
    [Fact]
    public void PathArcToX1Y1X2Y2RadiusAppendsAnLCommandIfThePreviousPointX1Y1AndX2Y2AreCollinear()
    {
        var p = D3.Path(); p.MoveTo(100, 50); p.ArcTo(101, 51, 102, 52, 10);
        PathAssert.AssertPathEqual(p, "M100,50L101,51");
    }

    // it("path.arcTo(x1, y1, x2, y2, radius) appends an L command if ⟨x1,y1⟩ and ⟨x2,y2⟩ are coincident")
    [Fact]
    public void PathArcToX1Y1X2Y2RadiusAppendsAnLCommandIfX1Y1AndX2Y2AreCoincident()
    {
        var p = D3.Path(); p.MoveTo(100, 50); p.ArcTo(101, 51, 101, 51, 10);
        PathAssert.AssertPathEqual(p, "M100,50L101,51");
    }

    // it("path.arcTo(x1, y1, x2, y2, radius) appends an L command if the radius is zero")
    [Fact]
    public void PathArcToX1Y1X2Y2RadiusAppendsAnLCommandIfTheRadiusIsZero()
    {
        var p = D3.Path(); p.MoveTo(270, 182); p.ArcTo(270, 39, 163, 100, 0);
        PathAssert.AssertPathEqual(p, "M270,182L270,39");
    }

    // it("path.arcTo(x1, y1, x2, y2, radius) appends L and A commands if the arc does not start at the current point")
    [Fact]
    public void PathArcToX1Y1X2Y2RadiusAppendsLAndACommandsIfTheArcDoesNotStartAtTheCurrentPoint()
    {
        var p1 = D3.Path(); p1.MoveTo(270, 182); p1.ArcTo(270, 39, 163, 100, 53);
        PathAssert.AssertPathEqual(p1, "M270,182L270,130.222686A53,53,0,0,0,190.750991,84.179342");
        var p2 = D3.Path(); p2.MoveTo(270, 182); p2.ArcTo(270, 39, 363, 100, 53);
        PathAssert.AssertPathEqual(p2, "M270,182L270,137.147168A53,53,0,0,1,352.068382,92.829799");
    }

    // it("path.arcTo(x1, y1, x2, y2, radius) appends only an A command if the arc starts at the current point")
    [Fact]
    public void PathArcToX1Y1X2Y2RadiusAppendsOnlyAnACommandIfTheArcStartsAtTheCurrentPoint()
    {
        var p = D3.Path(); p.MoveTo(100, 100); p.ArcTo(200, 100, 200, 200, 100);
        PathAssert.AssertPathEqual(p, "M100,100A100,100,0,0,1,200,200");
    }

    // it("path.arcTo(x1, y1, x2, y2, radius) sets the last point to be the end tangent of the arc")
    [Fact]
    public void PathArcToX1Y1X2Y2RadiusSetsTheLastPointToBeTheEndTangentOfTheArc()
    {
        var p = D3.Path(); p.MoveTo(100, 100); p.ArcTo(200, 100, 200, 200, 50); p.Arc(150, 150, 50, 0, Math.PI);
        PathAssert.AssertPathEqual(p, "M100,100L150,100A50,50,0,0,1,200,150A50,50,0,1,1,100,150");
    }

    // it("path.rect(x, y, w, h) appends M, h, v, h, and Z commands")
    [Fact]
    public void PathRectXYWHAppendsMHVHAndZCommands()
    {
        var p = D3.Path(); p.MoveTo(150, 100); p.Rect(100, 200, 50, 25);
        PathAssert.AssertPathEqual(p, "M150,100M100,200h50v25h-50Z");
    }
}
