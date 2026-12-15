// Port of d3-geo/src/clip/buffer.js
namespace D3Net;

/// <summary>Buffers the lines streamed to it as arrays of [x, y, m] points (m = the stream's third argument).</summary>
internal sealed class GeoClipBuffer : GeoClipLine
{
    private List<List<double[]>> _lines = [];
    private List<double[]>? _line;

    internal GeoClipBuffer()
    {
        Point = (x, y, m) => _line!.Add([x, y, m]);
        LineStart = () => _lines.Add(_line = []);
        LineEnd = GeoNoop.Noop;
    }

    internal void Rejoin()
    {
        if (_lines.Count > 1)
        {
            var last = _lines[^1];
            _lines.RemoveAt(_lines.Count - 1);
            var first = _lines[0];
            _lines.RemoveAt(0);
            _lines.Add([.. last, .. first]);
        }
    }

    internal List<List<double[]>> Result()
    {
        var result = _lines;
        _lines = [];
        _line = null;
        return result;
    }
}

/// <summary>
/// A clip line stream (the object returned by a clip's <c>clipLine(stream)</c>): <c>lineStart</c>, <c>point</c>,
/// <c>lineEnd</c> and <c>clean()</c>, which returns 0 if there were intersections or the line was empty, 1 if there
/// were no intersections, 2 if there were intersections and the first and last segments should be rejoined.
/// </summary>
internal class GeoClipLine : GeoStreamObject
{
    internal Func<int> Clean { get; set; } = () => throw new InvalidOperationException("clean is not a function");
}

/// <summary><c>interpolate(from, to, direction, stream)</c> of a clip: interpolates along the clip edge.</summary>
internal delegate void GeoClipInterpolate(double[]? from, double[]? to, double direction, IGeoStream stream);
