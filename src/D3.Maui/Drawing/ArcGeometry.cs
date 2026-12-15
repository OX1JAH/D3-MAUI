using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

/// <summary>
/// Converts circular and elliptical arcs to cubic Bézier curves, so arcs are exact (to within 0.03% of the radius)
/// whatever the platform's own arc primitive does. Each piece spans at most 90°.
/// </summary>
internal static class ArcGeometry
{
    private const double Tau = 2 * Math.PI;

    /// <summary>
    /// Appends a circular arc around (<paramref name="cx"/>, <paramref name="cy"/>) from angle <paramref name="a0"/>
    /// sweeping by <paramref name="sweep"/> radians (positive = clockwise on a y-down canvas). The path must already
    /// be at the arc's start point.
    /// </summary>
    public static void AppendCircularArc(PathF path, double cx, double cy, double r, double a0, double sweep) =>
        AppendEllipticalArc(path, cx, cy, r, r, 0, a0, sweep);

    /// <summary>
    /// Appends the arc of the ellipse centred at (<paramref name="cx"/>, <paramref name="cy"/>) with radii
    /// <paramref name="rx"/>, <paramref name="ry"/> rotated by <paramref name="phi"/> radians, from parametric angle
    /// <paramref name="theta0"/> sweeping by <paramref name="sweep"/>.
    /// </summary>
    public static void AppendEllipticalArc(PathF path, double cx, double cy, double rx, double ry, double phi, double theta0, double sweep)
    {
        if (sweep == 0 || double.IsNaN(sweep)) return;
        int segments = Math.Max(1, (int)Math.Ceiling(Math.Abs(sweep) / (Math.PI / 2) - 1e-9));
        double delta = sweep / segments;
        double k = 4.0 / 3.0 * Math.Tan(delta / 4);
        double cosPhi = Math.Cos(phi), sinPhi = Math.Sin(phi);
        double t = theta0;
        double cos0 = Math.Cos(t), sin0 = Math.Sin(t);
        for (int i = 0; i < segments; i++)
        {
            double t1 = t + delta;
            double cos1 = Math.Cos(t1), sin1 = Math.Sin(t1);
            // Control points on the unit circle, then scaled, rotated and translated.
            var (c1x, c1y) = Map(cos0 - k * sin0, sin0 + k * cos0);
            var (c2x, c2y) = Map(cos1 + k * sin1, sin1 - k * cos1);
            var (ex, ey) = Map(cos1, sin1);
            path.CurveTo((float)c1x, (float)c1y, (float)c2x, (float)c2y, (float)ex, (float)ey);
            t = t1;
            cos0 = cos1;
            sin0 = sin1;
        }

        (double X, double Y) Map(double ux, double uy)
        {
            double x = ux * rx, y = uy * ry;
            return (cx + x * cosPhi - y * sinPhi, cy + x * sinPhi + y * cosPhi);
        }
    }

    /// <summary>
    /// The canvas <c>arc()</c> sweep: a full turn when the requested span reaches 2π in the drawing direction,
    /// otherwise the angle from <paramref name="a0"/> to <paramref name="a1"/> in that direction, in [0, 2π).
    /// Positive is clockwise (y down).
    /// </summary>
    public static double CanvasSweep(double a0, double a1, bool ccw)
    {
        if (!ccw)
        {
            if (a1 - a0 >= Tau) return Tau;
            double s = (a1 - a0) % Tau;
            return s < 0 ? s + Tau : s;
        }
        else
        {
            if (a0 - a1 >= Tau) return -Tau;
            double s = (a0 - a1) % Tau;
            return -(s < 0 ? s + Tau : s);
        }
    }

    /// <summary>
    /// Appends an SVG elliptical arc (path command <c>A</c>) from (<paramref name="x1"/>, <paramref name="y1"/>) to
    /// (<paramref name="x2"/>, <paramref name="y2"/>), following the SVG implementation notes (F.6.5/F.6.6): radii
    /// are made absolute and scaled up when too small; zero radii become a line.
    /// </summary>
    public static void AppendSvgArc(PathF path, double x1, double y1, double rx, double ry, double angleDegrees,
        bool largeArc, bool sweepFlag, double x2, double y2)
    {
        if (x1 == x2 && y1 == y2) return;
        rx = Math.Abs(rx);
        ry = Math.Abs(ry);
        if (rx == 0 || ry == 0)
        {
            path.LineTo((float)x2, (float)y2);
            return;
        }
        double phi = (angleDegrees % 360) * Math.PI / 180;
        double cosPhi = Math.Cos(phi), sinPhi = Math.Sin(phi);
        double dx2 = (x1 - x2) / 2, dy2 = (y1 - y2) / 2;
        double x1p = cosPhi * dx2 + sinPhi * dy2;
        double y1p = -sinPhi * dx2 + cosPhi * dy2;
        double lambda = x1p * x1p / (rx * rx) + y1p * y1p / (ry * ry);
        if (lambda > 1)
        {
            double s = Math.Sqrt(lambda);
            rx *= s;
            ry *= s;
        }
        double rx2 = rx * rx, ry2 = ry * ry;
        double num = rx2 * ry2 - rx2 * y1p * y1p - ry2 * x1p * x1p;
        double den = rx2 * y1p * y1p + ry2 * x1p * x1p;
        double coef = den == 0 ? 0 : Math.Sqrt(Math.Max(0, num / den));
        if (largeArc == sweepFlag) coef = -coef;
        double cxp = coef * rx * y1p / ry;
        double cyp = -coef * ry * x1p / rx;
        double cx = cosPhi * cxp - sinPhi * cyp + (x1 + x2) / 2;
        double cy = sinPhi * cxp + cosPhi * cyp + (y1 + y2) / 2;
        double ux = (x1p - cxp) / rx, uy = (y1p - cyp) / ry;
        double vx = (-x1p - cxp) / rx, vy = (-y1p - cyp) / ry;
        double theta1 = Angle(1, 0, ux, uy);
        double dtheta = Angle(ux, uy, vx, vy);
        if (!sweepFlag && dtheta > 0) dtheta -= Tau;
        else if (sweepFlag && dtheta < 0) dtheta += Tau;
        AppendEllipticalArc(path, cx, cy, rx, ry, phi, theta1, dtheta);
        // Land exactly on the requested end point.
        path.SetPoint(path.LastPointIndex, (float)x2, (float)y2);
    }

    private static double Angle(double ux, double uy, double vx, double vy)
    {
        double dot = ux * vx + uy * vy;
        double len = Math.Sqrt((ux * ux + uy * uy) * (vx * vx + vy * vy));
        double a = Math.Acos(Math.Clamp(len == 0 ? 1 : dot / len, -1, 1));
        return ux * vy - uy * vx < 0 ? -a : a;
    }
}
