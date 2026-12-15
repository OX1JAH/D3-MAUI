// Lives in Core (moved from src/D3/Path by the orchestrator) so that modules which do not depend on d3-path
// (d3-geo, d3-delaunay) can accept the same drawing context as d3-shape/d3-chord.
// No JS source file: this interface is the C# form of the implicit "context" protocol of d3-path
// (the subset of CanvasRenderingContext2D path methods that d3-path's Path implements).
namespace D3Net;

/// <summary>
/// A path drawing context: the subset of the HTML canvas <c>CanvasRenderingContext2D</c> path API that D3 draws with.
/// </summary>
/// <remarks>
/// <para>
/// In JavaScript, d3-shape (<c>line</c>, <c>area</c>, <c>arc</c>, <c>pie</c>, <c>symbol</c>, <c>link</c>, curves),
/// d3-geo (<c>geoPath</c>), d3-chord (<c>ribbon</c>), d3-delaunay (<c>render</c>, <c>renderCell</c>…) and d3-contour
/// draw into any object that has these methods ("duck typing"): either a canvas 2D context or a
/// <see cref="D3Net.Path"/> from <see cref="D3.Path"/>, which serializes the same calls to an SVG path data string.
/// </para>
/// <para>
/// In this port that protocol is this interface. Generators that accept a JS <c>.context(context)</c> take an
/// <c>IPathContext?</c> (null = no context: the generator builds a <see cref="D3Net.Path"/> and returns its string).
/// <see cref="D3Net.Path"/> implements it to produce SVG path strings; a UI layer (e.g. a MAUI implementation over
/// <c>Microsoft.Maui.Graphics.PathF</c> / <c>ICanvas</c>) can implement it to draw shapes straight onto a canvas.
/// The core library has no UI dependency.
/// </para>
/// <para>
/// Semantics are those of the canvas API: angles are in radians, measured clockwise from the positive x axis
/// in a y-down coordinate system; <see cref="Arc"/> draws a line from the current point to the start of the arc
/// when the path is not empty.
/// </para>
/// </remarks>
public interface IPathContext
{
    /// <summary>Moves to the specified point ⟨x, y⟩ (starts a new subpath). Canvas <c>moveTo</c>.</summary>
    void MoveTo(double x, double y);

    /// <summary>
    /// Ends the current subpath and causes an automatic straight line to be drawn from the current point to the
    /// initial point of the current subpath. Canvas <c>closePath</c>.
    /// </summary>
    void ClosePath();

    /// <summary>Draws a straight line from the current point to the specified point ⟨x, y⟩. Canvas <c>lineTo</c>.</summary>
    void LineTo(double x, double y);

    /// <summary>
    /// Draws a quadratic Bézier segment from the current point to the specified point ⟨x, y⟩, with the specified
    /// control point ⟨x1, y1⟩. Canvas <c>quadraticCurveTo</c>.
    /// </summary>
    void QuadraticCurveTo(double x1, double y1, double x, double y);

    /// <summary>
    /// Draws a cubic Bézier segment from the current point to the specified point ⟨x, y⟩, with the specified control
    /// points ⟨x1, y1⟩ and ⟨x2, y2⟩. Canvas <c>bezierCurveTo</c>.
    /// </summary>
    void BezierCurveTo(double x1, double y1, double x2, double y2, double x, double y);

    /// <summary>
    /// Draws a circular arc segment with the specified radius that starts tangent to the line between the current
    /// point and the specified point ⟨x1, y1⟩ and ends tangent to the line between the specified points ⟨x1, y1⟩ and
    /// ⟨x2, y2⟩. Canvas <c>arcTo</c>.
    /// </summary>
    void ArcTo(double x1, double y1, double x2, double y2, double r);

    /// <summary>
    /// Draws a circular arc segment with the specified center ⟨x, y⟩, radius, startAngle and endAngle (radians).
    /// If <paramref name="ccw"/> is true, the arc is drawn in the anticlockwise direction; otherwise clockwise.
    /// Canvas <c>arc</c>.
    /// </summary>
    void Arc(double x, double y, double r, double a0, double a1, bool ccw = false);

    /// <summary>
    /// Creates a new subpath containing just the four points ⟨x, y⟩, ⟨x + w, y⟩, ⟨x + w, y + h⟩, ⟨x, y + h⟩, with those
    /// four points connected by straight lines, and then marks the subpath as closed. Canvas <c>rect</c>.
    /// </summary>
    void Rect(double x, double y, double w, double h);
}
