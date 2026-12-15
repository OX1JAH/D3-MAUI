// Port of d3-geo/test/snapshots.js
// The JS functions render to a node-canvas Canvas; here they render to a recording IPathContext (the core library
// has no canvas). Each path call becomes one line ("M x y", "L x y", "Z", "A x y r a0 a1", numbers via
// Js.NumberToString = JS String(x), i.e. exact), and each path(...) invocation starts with "P <name>" — the same
// format as tests/D3.Tests/Geo/data/snapshots/gen-snapshots.mjs, which records the real d3-geo in node.
namespace D3Net.Tests;

/// <summary>Records the drawing calls of a geoPath as lines of text.</summary>
public sealed class GeoRecordingContext : IPathContext
{
    public List<string> Lines { get; } = [];

    private static string N(double x) => Js.NumberToString(x);

    public void Begin(string name) => Lines.Add("P " + name);

    public void MoveTo(double x, double y) => Lines.Add($"M {N(x)} {N(y)}");

    public void LineTo(double x, double y) => Lines.Add($"L {N(x)} {N(y)}");

    public void ClosePath() => Lines.Add("Z");

    public void Arc(double x, double y, double r, double a0, double a1, bool ccw = false) =>
        Lines.Add($"A {N(x)} {N(y)} {N(r)} {N(a0)} {N(a1)}");

    public void QuadraticCurveTo(double x1, double y1, double x, double y) => throw new NotSupportedException();

    public void BezierCurveTo(double x1, double y1, double x2, double y2, double x, double y) => throw new NotSupportedException();

    public void ArcTo(double x1, double y1, double x2, double y2, double r) => throw new NotSupportedException();

    public void Rect(double x, double y, double w, double h) => throw new NotSupportedException();
}

/// <summary>The snapshot render functions of snapshots.js.</summary>
public static class GeoSnapshots
{
    private const double Width = 960;
    private const double Height = 500;

    private static List<string> RenderWorld(IGeoStreamTransform projection)
    {
        var world = GeoTestData.World50m;
        var context = new GeoRecordingContext();
        var graticule = D3.GeoGraticule();
        var sphere = new GeoSphere();
        var path = D3.GeoPath(projection, context);
        context.Begin("land"); path.Invoke(TopoJson.Feature(world, world.Objects["land"]));
        context.Begin("graticule"); path.Invoke(graticule.Invoke());
        context.Begin("sphere"); path.Invoke(sphere);
        return context.Lines;
    }

    private static List<string> RenderUs(IGeoStreamTransform projection)
    {
        var us = GeoTestData.Us10m;
        var context = new GeoRecordingContext();
        var path = D3.GeoPath(projection, context);
        context.Begin("land"); path.Invoke(TopoJson.Feature(us, us.Objects["land"]));
        context.Begin("counties"); path.Invoke(TopoJson.Mesh(us, us.Objects["counties"], (a, b) => a != b && (Js.ToInt32(Id(a) / 1000) ^ Js.ToInt32(Id(b) / 1000)) == 0));
        context.Begin("states"); path.Invoke(TopoJson.Mesh(us, us.Objects["states"], (a, b) => a != b));
        return context.Lines;
    }

    private static double Id(TopoGeometry g) => g.Id switch
    {
        double d => d,
        string s => Js.ToNumber(s),
        _ => double.NaN
    };

    public static List<string> AzimuthalEqualArea() => RenderWorld(D3.GeoAzimuthalEqualArea().Precision(0.1));

    public static List<string> AzimuthalEquidistant() => RenderWorld(D3.GeoAzimuthalEquidistant().Precision(0.1));

    public static List<string> ConicConformal() => RenderWorld(D3.GeoConicConformal().Precision(0.1));

    public static List<string> ConicEqualArea() => RenderWorld(D3.GeoConicEqualArea().Precision(0.1));

    public static List<string> ConicEquidistant() => RenderWorld(D3.GeoConicEquidistant().Precision(0.1));

    public static List<string> EqualEarth() => RenderWorld(D3.GeoEqualEarth().Precision(0.1));

    public static List<string> Equirectangular() => RenderWorld(D3.GeoEquirectangular().Precision(0.1));

    public static List<string> Gnomonic() => RenderWorld(D3.GeoGnomonic().Precision(0.1));

    public static List<string> Mercator() => RenderWorld(D3.GeoMercator().Precision(0.1));

    public static List<string> NaturalEarth1() => RenderWorld(D3.GeoNaturalEarth1().Precision(0.1));

    public static List<string> Angleorient30() => RenderWorld(D3.GeoEquirectangular().ClipAngle(90).Angle(-30).Precision(0.1).FitExtent([[0, 0], [Width, Height]], new GeoSphere()));

    public static List<string> Orthographic() => RenderWorld(D3.GeoOrthographic().Precision(0.1));

    public static List<string> Stereographic() => RenderWorld(D3.GeoStereographic().Precision(0.1));

    public static List<string> TransverseMercator() => RenderWorld(D3.GeoTransverseMercator().Precision(0.1));

    public static List<string> Albers() => RenderUs(D3.GeoAlbers().Precision(0.1));

    public static List<string> AlbersUsa() => RenderUs(D3.GeoAlbersUsa().Precision(0.1));
}
