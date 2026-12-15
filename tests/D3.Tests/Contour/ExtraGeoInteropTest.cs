// Extra tests (no JS file): d3-contour output passed straight to d3-geo, as JS does (d3.geoPath()(contour),
// path.area(contour), d3.geoArea(contour), d3.geoStream(contour, stream), projection.fitSize(size, contour)…).
// ContourMultiPolygon implements IGeoJsonMultiPolygon (src/D3/Core), which the Geo overloads accept. Gated on Geo:
// the isolated Contour work project may not compile it; the full test project and .work/Contour define HAS_GEO.
#if HAS_GEO
using System.Text.Json;

namespace D3Net.Tests;

public class ContourGeoInteropTest
{
    private static readonly Lazy<JsonElement> Data = new(() =>
        JsonDocument.Parse(File.ReadAllText(TestPaths.Data("Contour", "data", "extra-contour-geo.json"))).RootElement);

    private static string S(double v) => Js.IsNegativeZero(v) ? "-0" : Js.NumberToString(v);
    private static string[] Ss(IEnumerable<double> v) => v.Select(S).ToArray();
    private static string[] Strs(JsonElement e) => e.EnumerateArray().Select(x => x.GetString()!).ToArray();

    // expected value from node d3@7.9.2 (data/gen-contour-geo.cjs)
    [Fact]
    public void GeoFunctionsAcceptContoursDirectlyLikeJs()
    {
        var values = Data.Value.GetProperty("values").EnumerateArray().Select(v => v.GetDouble()).ToArray();
        var contours = D3.Contours().Size([8, 6]).Thresholds([0, 3, 6]).Invoke(values);
        var expected = Data.Value.GetProperty("out").EnumerateArray().ToArray();
        Assert.Equal(expected.Length, contours.Count);
        var path = D3.GeoPath();
        for (var i = 0; i < contours.Count; i++)
        {
            ContourMultiPolygon c = contours[i];
            var e = expected[i];
            Assert.Equal(e.GetProperty("value").GetDouble(), c.Value);
            Assert.Equal(e.GetProperty("path").GetString(), path.Invoke(c));
            Assert.Equal(e.GetProperty("area").GetString(), S(path.Area(c)));
            Assert.Equal(Strs(e.GetProperty("bounds")), Ss(path.Bounds(c).SelectMany(p => p)));
            Assert.Equal(Strs(e.GetProperty("centroid")), Ss(path.Centroid(c)));
            Assert.Equal(e.GetProperty("measure").GetString(), S(path.Measure(c)));
            Assert.Equal(e.GetProperty("geoArea").GetString(), S(D3.GeoArea(c)));
            Assert.Equal(Strs(e.GetProperty("geoBounds")), Ss(D3.GeoBounds(c).SelectMany(p => p)));
            Assert.Equal(Strs(e.GetProperty("geoCentroid")), Ss(D3.GeoCentroid(c)));
            Assert.Equal(e.GetProperty("geoLength").GetString(), S(D3.GeoLength(c)));
            Assert.Equal(e.GetProperty("geoContains").GetBoolean(), D3.GeoContains(c, [3.5, 2.5]));

            var stream = new List<string>();
            D3.GeoStream(c, new GeoStreamObject
            {
                Point = (x, y, _) => stream.Add("p" + S(x) + "," + S(y)),
                LineStart = () => stream.Add("ls"),
                LineEnd = () => stream.Add("le"),
                PolygonStart = () => stream.Add("ps"),
                PolygonEnd = () => stream.Add("pe"),
                Sphere = () => stream.Add("s"),
            });
            Assert.Equal(e.GetProperty("stream").GetString(), string.Join(" ", stream));

            // JS pointRadius((d, a) => …) is called with the contour object itself and the extra arguments.
            object?[]? radiusArgs = null;
            D3.GeoPath().PointRadius(args => { radiusArgs = args; return 1; }).Invoke(c, "extra");
            var ra = e.GetProperty("radiusArg");
            Assert.True(ra[0].GetBoolean());
            Assert.Same(c, radiusArgs![0]);
            Assert.Equal(ra[1].GetDouble(), ((ContourMultiPolygon)radiusArgs[0]!).Value);
            Assert.Equal(ra[2].GetString(), radiusArgs[1]);

            var fit = D3.GeoIdentity().FitSize([100, 50], c);
            Assert.Equal(Strs(e.GetProperty("fit")), Ss([fit.Scale(), .. fit.Translate()]));

            // The same results as the explicit wrapper, which shares the coordinates.
            Assert.Equal(path.Invoke(new GeoMultiPolygon(c.Coordinates)), path.Invoke(c));
        }
    }

    [Fact]
    public void TypedGeoObjectPointRadiusAccessorSeesTheContourAsAGeoMultiPolygon()
    {
        var c = D3.Contours().Size([2, 2]).Thresholds([0.5]).Invoke(new double[] { 0, 1, 1, 0 })[0];
        GeoObject? seen = null;
        D3.GeoPath().PointRadius((GeoObject? d) => { seen = d; return 2; }).Invoke(c);
        var mp = Assert.IsType<GeoMultiPolygon>(seen);
        Assert.Same(c.Coordinates, mp.Coordinates);
    }
}
#endif
