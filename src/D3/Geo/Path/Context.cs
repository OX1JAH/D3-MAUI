// Port of d3-geo/src/path/context.js
using static D3Net.GeoMath;

namespace D3Net;

/// <summary>The stream that <see cref="GeoPath"/> renders into: <see cref="GeoPathContext"/> or <see cref="GeoPathString"/>.</summary>
internal interface IGeoPathRenderStream : IGeoStream
{
    void PointRadius(double radius);

    string? Result();
}

/// <summary>Renders a stream to an <see cref="IPathContext"/> (JS <c>PathContext</c>).</summary>
internal sealed class GeoPathContext(IPathContext context) : IGeoPathRenderStream
{
    private readonly IPathContext _context = context;
    private double _radius = 4.5;
    private double _line = double.NaN; // JS undefined
    private double _point = double.NaN; // JS undefined

    public void PointRadius(double _) => _radius = _;

    public void PolygonStart() => _line = 0;

    public void PolygonEnd() => _line = double.NaN;

    public void LineStart() => _point = 0;

    public void LineEnd()
    {
        if (_line == 0) _context.ClosePath();
        _point = double.NaN;
    }

    public void Point(double x, double y, double z = double.NaN)
    {
        switch (_point)
        {
            case 0:
                _context.MoveTo(x, y);
                _point = 1;
                break;
            case 1:
                _context.LineTo(x, y);
                break;
            default:
                _context.MoveTo(x + _radius, y);
                _context.Arc(x, y, _radius, 0, Tau);
                break;
        }
    }

    public void Sphere() => throw new InvalidOperationException("stream.sphere is not a function");

    public string? Result() => null; // JS: result: noop
}
