// Port of d3-geo/src/projection/mercator.js
using static D3Net.GeoMath;

namespace D3Net;

internal static class GeoMercator
{
    private static double[] MercatorRaw(double lambda, double phi) => [lambda, Log(Tan((HalfPi + phi) / 2))];

    private static double[] MercatorInvert(double x, double y) => [x, 2 * Atan(Exp(y)) - HalfPi];

    internal static readonly GeoRawProjection Raw = new(MercatorRaw, MercatorInvert);
}

/// <summary>
/// A Mercator-type projection (JS <c>mercatorProjection(project)</c>): its clip extent is automatically intersected
/// with the extent of the projected world, and updated whenever the scale, translate or center change.
/// </summary>
public abstract class GeoMercatorProjection<TSelf> : GeoProjection<TSelf> where TSelf : GeoMercatorProjection<TSelf>
{
    private readonly GeoRawProjection _project;
    private double? _x0 = null, _y0, _x1, _y1; // clip extent

    /// <summary>Creates a Mercator-type projection for the specified raw projection.</summary>
    protected GeoMercatorProjection(GeoRawProjection project)
    {
        _project = project;
        Mutate(project);
        // JS calls reclip() before any subclass overrides m.rotate, so use the base rotate here.
        Reclip(useBaseRotate: true);
    }

    /// <inheritdoc/>
    public override TSelf Scale(double _)
    {
        base.Scale(_);
        return Reclip();
    }

    /// <inheritdoc/>
    public override TSelf Translate(double[] _)
    {
        base.Translate(_);
        return Reclip();
    }

    /// <inheritdoc/>
    public override TSelf Center(double[] _)
    {
        base.Center(_);
        return Reclip();
    }

    /// <inheritdoc/>
    public override double[][]? ClipExtent() => _x0 == null ? null : [[_x0.Value, _y0!.Value], [_x1!.Value, _y1!.Value]];

    /// <summary>
    /// Sets the clip extent; it is intersected with the automatic clip extent (the projected world). null restores
    /// the automatic clip extent only.
    /// </summary>
    public override TSelf ClipExtent(double[][]? _)
    {
        if (_ == null) { _x0 = _y0 = _x1 = _y1 = null; }
        else { _x0 = _[0][0]; _y0 = _[0][1]; _x1 = _[1][0]; _y1 = _[1][1]; }
        return Reclip();
    }

    private TSelf Reclip(bool useBaseRotate = false)
    {
        double k = Pi * base.Scale();
        var t = Invoke(new GeoRotation(useBaseRotate ? base.Rotate() : Rotate()).Invert([0, 0]));
        return base.ClipExtent(_x0 == null
            ? [[t[0] - k, t[1] - k], [t[0] + k, t[1] + k]] : _project == GeoMercator.Raw
            ? [[Js.Max(t[0] - k, _x0.Value), _y0!.Value], [Js.Min(t[0] + k, _x1!.Value), _y1!.Value]]
            : [[_x0.Value, Js.Max(t[1] - k, _y0!.Value)], [_x1!.Value, Js.Min(t[1] + k, _y1!.Value)]]);
    }
}

/// <summary>The spherical Mercator projection returned by <see cref="D3.GeoMercator"/>.</summary>
public sealed class GeoMercatorProjection : GeoMercatorProjection<GeoMercatorProjection>
{
    internal GeoMercatorProjection(GeoRawProjection project) : base(project) { }
}

public static partial class D3
{
    /// <summary>The raw spherical Mercator projection.</summary>
    public static GeoRawProjection GeoMercatorRaw => D3Net.GeoMercator.Raw;

    /// <summary>
    /// The spherical Mercator projection. Defines a default clipExtent such that the world is projected to a square,
    /// clipped to approximately ±85° latitude.
    /// </summary>
    public static GeoMercatorProjection GeoMercator() =>
        new GeoMercatorProjection(D3Net.GeoMercator.Raw)
            .Scale(961 / GeoMath.Tau);
}
