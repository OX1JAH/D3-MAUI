// Port of d3-geo/src/clip/extent.js
namespace D3Net;

/// <summary>
/// A rectangular clip transform returned by the deprecated <see cref="D3.GeoClipExtent"/>
/// (use <c>D3.GeoIdentity().ClipExtent(…)</c> instead).
/// </summary>
public sealed class GeoClipExtent : IGeoStreamTransform
{
    private double _x0 = 0,
        _y0 = 0,
        _x1 = 960,
        _y1 = 500;
    private IGeoStream? _cache, _cacheStream;

    internal GeoClipExtent() { }

    /// <summary>Returns a clipping stream for the specified output stream (cached for the same output stream).</summary>
    public IGeoStream Stream(IGeoStream stream) =>
        _cache != null && _cacheStream == stream ? _cache : _cache = GeoClipRectangleImpl.ClipRectangle(_x0, _y0, _x1, _y1)(_cacheStream = stream);

    /// <summary>Returns the clip extent [[x0, y0], [x1, y1]], which defaults to [[0, 0], [960, 500]].</summary>
    public double[][] Extent() => [[_x0, _y0], [_x1, _y1]];

    /// <summary>Sets the clip extent [[x0, y0], [x1, y1]].</summary>
    public GeoClipExtent Extent(double[][] _)
    {
        _x0 = _[0][0]; _y0 = _[0][1]; _x1 = _[1][0]; _y1 = _[1][1]; _cache = _cacheStream = null;
        return this;
    }
}

public static partial class D3
{
    /// <summary>DEPRECATED (use <c>D3.GeoIdentity().ClipExtent(…)</c>): returns a rectangular clip transform.</summary>
    public static D3Net.GeoClipExtent GeoClipExtent() => new();
}
