// Port of d3-geo/test/path/test-context.js
namespace D3Net.Tests;

/// <summary>A recorded context call of <see cref="GeoTestContext"/>: JS <c>{type, x, y, r}</c> (absent fields are null).</summary>
public sealed record GeoContextCall(string Type, double? X = null, double? Y = null, double? R = null);

/// <summary>JS <c>testContext()</c>: records moveTo/lineTo/arc/closePath with coordinates rounded by Math.round.</summary>
public sealed class GeoTestContext : IPathContext
{
    private List<GeoContextCall> _buffer = [];

    public void Arc(double x, double y, double r, double a0, double a1, bool ccw = false) =>
        _buffer.Add(new GeoContextCall("arc", Js.Round(x), Js.Round(y), r));

    public void MoveTo(double x, double y) => _buffer.Add(new GeoContextCall("moveTo", Js.Round(x), Js.Round(y)));

    public void LineTo(double x, double y) => _buffer.Add(new GeoContextCall("lineTo", Js.Round(x), Js.Round(y)));

    public void ClosePath() => _buffer.Add(new GeoContextCall("closePath"));

    public void QuadraticCurveTo(double x1, double y1, double x, double y) => throw new NotSupportedException();

    public void BezierCurveTo(double x1, double y1, double x2, double y2, double x, double y) => throw new NotSupportedException();

    public void ArcTo(double x1, double y1, double x2, double y2, double r) => throw new NotSupportedException();

    public void Rect(double x, double y, double w, double h) => throw new NotSupportedException();

    public List<GeoContextCall> Result()
    {
        var result = _buffer;
        _buffer = [];
        return result;
    }
}
