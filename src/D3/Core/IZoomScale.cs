// Lives in Core (moved from src/D3/Zoom/Transform.cs by Cleanup 4) so that d3-scale's continuous scales can implement
// it without d3-scale depending on d3-zoom (and vice versa), matching the upstream dependency graph.
// No JS source file: this interface is the C# form of what d3-zoom's transform.rescaleX/rescaleY duck-type on a scale.
namespace D3Net;

/// <summary>
/// What <c>ZoomTransform.RescaleX</c> and <c>ZoomTransform.RescaleY</c> need from a continuous scale (JS duck typing:
/// <c>x.copy().domain(x.range().map(this.invertX, this).map(x.invert, x))</c>). Implemented by the invertible
/// continuous scales of d3-scale (linear, pow, sqrt, log, symlog, time, utc, identity, radial).
/// </summary>
/// <typeparam name="TScale">The scale type itself, so that the rescaled copy keeps its type.</typeparam>
public interface IZoomScale<TScale> where TScale : IZoomScale<TScale>
{
    /// <summary>JS <c>scale.copy()</c>: an independent copy of the scale.</summary>
    TScale Copy();

    /// <summary>JS <c>scale.range()</c>, as numbers (the values <c>invertX</c>/<c>invertY</c> coerce with JS <c>+</c>).</summary>
    IReadOnlyList<double> Range();

    /// <summary>JS <c>scale.invert(value)</c>: the domain value for a range value (a number, or a date for time scales).</summary>
    object? Invert(double value);

    /// <summary>JS <c>scale.domain(values)</c>: sets the domain from the inverted values and returns the scale.</summary>
    TScale Domain(IEnumerable<object?> domain);
}
