using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

/// <summary>
/// An <see cref="IPathContext"/> that builds a <see cref="PathF"/>, so every D3 generator that accepts a context
/// (line, area, arc, pie slices, symbols, links, curves, <c>geoPath</c>, chord ribbons, contours, Delaunay/Voronoi)
/// draws straight to MAUI Graphics without going through SVG path strings:
/// <code>
/// var path = new PathF();
/// line.Context(new MauiPathContext(path)).Invoke(data);
/// canvas.DrawPath(path);
/// </code>
/// The methods follow the HTML canvas path semantics exactly (the "context" D3 was written against): <c>lineTo</c>
/// without a current point starts a subpath, <c>arc</c> lines to its start point, full circles and
/// counter-clockwise sweeps follow the canvas rules, <c>arcTo</c> draws the tangent arc, and <c>rect</c> leaves the
/// current point at its origin. Arcs are emitted as cubic Béziers (at most 90° each), because <see cref="PathF"/>'s
/// own arc segment uses different conventions on different platforms.
/// </summary>
public sealed class MauiPathContext : IPathContext
{
    private double _x0 = double.NaN, _y0 = double.NaN; // start of the current subpath
    private double _x1 = double.NaN, _y1 = double.NaN; // current point
    private bool _needsMove; // after closePath: the next segment must restart at the subpath start

    /// <summary>Creates a context that appends to <paramref name="path"/> (a new <see cref="PathF"/> when null).</summary>
    public MauiPathContext(PathF? path = null) => Path = path ?? new PathF();

    /// <summary>The path being built.</summary>
    public PathF Path { get; }

    /// <summary>Whether a current point exists (canvas "has a subpath").</summary>
    private bool HasPoint => !double.IsNaN(_x1);

    /// <inheritdoc/>
    public void MoveTo(double x, double y)
    {
        Path.MoveTo((float)x, (float)y);
        _x0 = _x1 = x;
        _y0 = _y1 = y;
        _needsMove = false;
    }

    /// <inheritdoc/>
    public void ClosePath()
    {
        if (!HasPoint) return;
        Path.Close();
        _x1 = _x0;
        _y1 = _y0;
        _needsMove = true;
    }

    /// <inheritdoc/>
    public void LineTo(double x, double y)
    {
        if (!EnsureSubpath(x, y)) return;
        Path.LineTo((float)x, (float)y);
        _x1 = x;
        _y1 = y;
    }

    /// <inheritdoc/>
    public void QuadraticCurveTo(double x1, double y1, double x, double y)
    {
        EnsureSubpath(x1, y1);
        Path.QuadTo((float)x1, (float)y1, (float)x, (float)y);
        _x1 = x;
        _y1 = y;
    }

    /// <inheritdoc/>
    public void BezierCurveTo(double x1, double y1, double x2, double y2, double x, double y)
    {
        EnsureSubpath(x1, y1);
        Path.CurveTo((float)x1, (float)y1, (float)x2, (float)y2, (float)x, (float)y);
        _x1 = x;
        _y1 = y;
    }

    /// <inheritdoc/>
    public void ArcTo(double x1, double y1, double x2, double y2, double r)
    {
        if (r < 0) throw new ArgumentOutOfRangeException(nameof(r), r, "negative radius");
        if (!HasPoint)
        {
            MoveTo(x1, y1);
            return;
        }
        if (_needsMove) Restart();
        double x0 = _x1, y0 = _y1;
        double x21 = x2 - x1, y21 = y2 - y1, x01 = x0 - x1, y01 = y0 - y1;
        double l01_2 = x01 * x01 + y01 * y01;
        const double epsilon = 1e-6;
        if ((x0 == x1 && y0 == y1) || (x1 == x2 && y1 == y2) || r == 0 || l01_2 <= epsilon
            || Math.Abs(y01 * x21 - y21 * x01) <= epsilon)
        {
            LineTo(x1, y1);
            return;
        }
        double x20 = x2 - x0, y20 = y2 - y0;
        double l21_2 = x21 * x21 + y21 * y21, l20_2 = x20 * x20 + y20 * y20;
        double l21 = Math.Sqrt(l21_2), l01 = Math.Sqrt(l01_2);
        double l = r * Math.Tan((Math.PI - Math.Acos((l21_2 + l01_2 - l20_2) / (2 * l21 * l01))) / 2);
        double t01 = l / l01, t21 = l / l21;
        double sx = x1 + t01 * x01, sy = y1 + t01 * y01; // tangent point on p0-p1
        double ex = x1 + t21 * x21, ey = y1 + t21 * y21; // tangent point on p1-p2
        if (Math.Abs(t01 - 1) > epsilon) LineTo(sx, sy);
        // As d3-path: a small arc of radius r whose sweep flag is the turn direction (y down).
        ArcGeometry.AppendSvgArc(Path, sx, sy, r, r, 0, largeArc: false, sweepFlag: y01 * x20 > x01 * y20, ex, ey);
        _x1 = ex;
        _y1 = ey;
    }

    /// <inheritdoc/>
    public void Arc(double x, double y, double r, double a0, double a1, bool ccw = false)
    {
        if (r < 0) throw new ArgumentOutOfRangeException(nameof(r), r, "negative radius");
        double sx = x + r * Math.Cos(a0), sy = y + r * Math.Sin(a0);
        if (!HasPoint) MoveTo(sx, sy);
        else LineTo(sx, sy);
        if (r == 0) return;
        double sweep = ArcGeometry.CanvasSweep(a0, a1, ccw);
        if (sweep == 0) return;
        ArcGeometry.AppendCircularArc(Path, x, y, r, a0, sweep);
        double end = a0 + sweep;
        _x1 = x + r * Math.Cos(end);
        _y1 = y + r * Math.Sin(end);
    }

    /// <inheritdoc/>
    public void Rect(double x, double y, double w, double h)
    {
        MoveTo(x, y);
        Path.LineTo((float)(x + w), (float)y);
        Path.LineTo((float)(x + w), (float)(y + h));
        Path.LineTo((float)x, (float)(y + h));
        ClosePath(); // canvas: the next subpath starts at (x, y), emitted lazily so no stray moveTo is left
    }

    /// <summary>
    /// Canvas "ensure there is a subpath": without a current point the segment's first point becomes a moveTo.
    /// Returns false when that moveTo is all the call does (<c>lineTo</c> on an empty path).
    /// </summary>
    private bool EnsureSubpath(double x, double y)
    {
        if (!HasPoint)
        {
            MoveTo(x, y);
            return false;
        }
        if (_needsMove) Restart();
        return true;
    }

    private void Restart()
    {
        Path.MoveTo((float)_x0, (float)_y0);
        _x1 = _x0;
        _y1 = _y0;
        _needsMove = false;
    }
}
