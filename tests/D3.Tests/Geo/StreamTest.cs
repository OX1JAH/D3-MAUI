// Port of d3-geo/test/stream-test.js
// Note: JS `arguments.length` checks have no C# equivalent; the arity is fixed by the delegate
// signatures (Action for sphere/lineStart/…, GeoPointFunction(x, y, z) for point), and z is checked explicitly.
namespace D3Net.Tests;

public class GeoStreamTest
{
    private static GeoObject? J(string json) => GeoJson.Parse(json);

    // it("geoStream(object) ignores unknown types")
    [Fact]
    public void GeoStreamObjectIgnoresUnknownTypes()
    {
        D3.GeoStream(J("""{"type": "Unknown"}"""), new GeoStreamObject());
        D3.GeoStream(J("""{"type": "Feature", "geometry": {"type": "Unknown"}}"""), new GeoStreamObject());
        D3.GeoStream(J("""{"type": "FeatureCollection", "features": [{"type": "Feature", "geometry": {"type": "Unknown"}}]}"""), new GeoStreamObject());
        D3.GeoStream(J("""{"type": "GeometryCollection", "geometries": [{"type": "Unknown"}]}"""), new GeoStreamObject());
    }

    // it("geoStream(object) ignores null geometries")
    [Fact]
    public void GeoStreamObjectIgnoresNullGeometries()
    {
        D3.GeoStream(null, new GeoStreamObject());
        D3.GeoStream(J("""{"type": "Feature", "geometry": null }"""), new GeoStreamObject());
        D3.GeoStream(J("""{"type": "FeatureCollection", "features": [{"type": "Feature", "geometry": null }]}"""), new GeoStreamObject());
        D3.GeoStream(J("""{"type": "GeometryCollection", "geometries": [null]}"""), new GeoStreamObject());
    }

    // it("geoStream(object) returns void")
    // D3.GeoStream is declared void, so the "returns undefined" check is enforced by the compiler; we just call it.
    [Fact]
    public void GeoStreamObjectReturnsVoid() =>
        D3.GeoStream(J("""{"type": "Point", "coordinates": [1, 2]}"""), new GeoStreamObject { Point = (x, y, z) => { } });

    // it("geoStream(object) allows empty multi-geometries")
    [Fact]
    public void GeoStreamObjectAllowsEmptyMultiGeometries()
    {
        D3.GeoStream(J("""{"type": "MultiPoint", "coordinates": []}"""), new GeoStreamObject());
        D3.GeoStream(J("""{"type": "MultiLineString", "coordinates": []}"""), new GeoStreamObject());
        D3.GeoStream(J("""{"type": "MultiPolygon", "coordinates": []}"""), new GeoStreamObject());
    }

    // it("geoStream(Sphere) ↦ sphere")
    [Fact]
    public void GeoStreamSphereMapsToSphere()
    {
        var calls = 0;
        D3.GeoStream(J("""{"type": "Sphere"}"""), new GeoStreamObject
        {
            Sphere = () => Assert.Equal(1, ++calls)
        });
        Assert.Equal(1, calls);
    }

    // it("geoStream(Point) ↦ point")
    [Fact]
    public void GeoStreamPointMapsToPoint()
    {
        int calls = 0, coordinates = 0;
        D3.GeoStream(J("""{"type": "Point", "coordinates": [1, 2, 3]}"""), new GeoStreamObject
        {
            Point = (x, y, z) =>
            {
                Assert.Equal(++coordinates, x);
                Assert.Equal(++coordinates, y);
                Assert.Equal(++coordinates, z);
                Assert.Equal(1, ++calls);
            }
        });
        Assert.Equal(1, calls);
    }

    // it("geoStream(MultiPoint) ↦ point*")
    [Fact]
    public void GeoStreamMultiPointMapsToPointStar()
    {
        int calls = 0, coordinates = 0;
        D3.GeoStream(J("""{"type": "MultiPoint", "coordinates": [[1, 2, 3], [4, 5, 6]]}"""), new GeoStreamObject
        {
            Point = (x, y, z) =>
            {
                Assert.Equal(++coordinates, x);
                Assert.Equal(++coordinates, y);
                Assert.Equal(++coordinates, z);
                Assert.True(1 <= ++calls && calls <= 2);
            }
        });
        Assert.Equal(2, calls);
    }

    // it("geoStream(LineString) ↦ lineStart, point{2,}, lineEnd")
    [Fact]
    public void GeoStreamLineStringMapsToLineStartPoint2LineEnd()
    {
        int calls = 0, coordinates = 0;
        D3.GeoStream(J("""{"type": "LineString", "coordinates": [[1, 2, 3], [4, 5, 6]]}"""), new GeoStreamObject
        {
            LineStart = () => Assert.Equal(1, ++calls),
            Point = (x, y, z) =>
            {
                Assert.Equal(++coordinates, x);
                Assert.Equal(++coordinates, y);
                Assert.Equal(++coordinates, z);
                Assert.True(2 <= ++calls && calls <= 3);
            },
            LineEnd = () => Assert.Equal(4, ++calls)
        });
        Assert.Equal(4, calls);
    }

    // it("geoStream(MultiLineString) ↦ (lineStart, point{2,}, lineEnd)*")
    [Fact]
    public void GeoStreamMultiLineStringMapsToLineStartPoint2LineEndStar()
    {
        int calls = 0, coordinates = 0;
        D3.GeoStream(J("""{"type": "MultiLineString", "coordinates": [[[1, 2, 3], [4, 5, 6]], [[7, 8, 9], [10, 11, 12]]]}"""), new GeoStreamObject
        {
            LineStart = () => Assert.True(++calls == 1 || calls == 5),
            Point = (x, y, z) =>
            {
                Assert.Equal(++coordinates, x);
                Assert.Equal(++coordinates, y);
                Assert.Equal(++coordinates, z);
                Assert.True(2 <= ++calls && calls <= 3 || 6 <= calls && calls <= 7);
            },
            LineEnd = () => Assert.True(++calls == 4 || calls == 8)
        });
        Assert.Equal(8, calls);
    }

    // it("geoStream(Polygon) ↦ polygonStart, lineStart, point{2,}, lineEnd, polygonEnd")
    [Fact]
    public void GeoStreamPolygonMapsToPolygonStartLineStartPoint2LineEndPolygonEnd()
    {
        int calls = 0, coordinates = 0;
        D3.GeoStream(J("""{"type": "Polygon", "coordinates": [[[1, 2, 3], [4, 5, 6], [1, 2, 3]], [[7, 8, 9], [10, 11, 12], [7, 8, 9]]]}"""), new GeoStreamObject
        {
            PolygonStart = () => Assert.True(++calls == 1),
            LineStart = () => Assert.True(++calls == 2 || calls == 6),
            Point = (x, y, z) =>
            {
                Assert.Equal(++coordinates, x);
                Assert.Equal(++coordinates, y);
                Assert.Equal(++coordinates, z);
                Assert.True(3 <= ++calls && calls <= 4 || 7 <= calls && calls <= 8);
            },
            LineEnd = () => Assert.True(++calls == 5 || calls == 9),
            PolygonEnd = () => Assert.True(++calls == 10)
        });
        Assert.Equal(10, calls);
    }

    // it("geoStream(MultiPolygon) ↦ (polygonStart, lineStart, point{2,}, lineEnd, polygonEnd)*")
    [Fact]
    public void GeoStreamMultiPolygonMapsToPolygonStartLineStartPoint2LineEndPolygonEndStar()
    {
        int calls = 0, coordinates = 0;
        D3.GeoStream(J("""{"type": "MultiPolygon", "coordinates": [[[[1, 2, 3], [4, 5, 6], [1, 2, 3]]], [[[7, 8, 9], [10, 11, 12], [7, 8, 9]]]]}"""), new GeoStreamObject
        {
            PolygonStart = () => Assert.True(++calls == 1 || calls == 7),
            LineStart = () => Assert.True(++calls == 2 || calls == 8),
            Point = (x, y, z) =>
            {
                Assert.Equal(++coordinates, x);
                Assert.Equal(++coordinates, y);
                Assert.Equal(++coordinates, z);
                Assert.True(3 <= ++calls && calls <= 4 || 9 <= calls && calls <= 10);
            },
            LineEnd = () => Assert.True(++calls == 5 || calls == 11),
            PolygonEnd = () => Assert.True(++calls == 6 || calls == 12)
        });
        Assert.Equal(12, calls);
    }

    private static void AssertSinglePoint123(string json)
    {
        int calls = 0, coordinates = 0;
        D3.GeoStream(J(json), new GeoStreamObject
        {
            Point = (x, y, z) =>
            {
                Assert.Equal(++coordinates, x);
                Assert.Equal(++coordinates, y);
                Assert.Equal(++coordinates, z);
                Assert.Equal(1, ++calls);
            }
        });
        Assert.Equal(1, calls);
    }

    // it("geoStream(Feature) ↦ .*")
    [Fact]
    public void GeoStreamFeatureMapsToAny() =>
        AssertSinglePoint123("""{"type": "Feature", "geometry": {"type": "Point", "coordinates": [1, 2, 3]}}""");

    // it("geoStream(FeatureCollection) ↦ .*")
    [Fact]
    public void GeoStreamFeatureCollectionMapsToAny() =>
        AssertSinglePoint123("""{"type": "FeatureCollection", "features": [{"type": "Feature", "geometry": {"type": "Point", "coordinates": [1, 2, 3]}}]}""");

    // it("geoStream(GeometryCollection) ↦ .*")
    [Fact]
    public void GeoStreamGeometryCollectionMapsToAny() =>
        AssertSinglePoint123("""{"type": "GeometryCollection", "geometries": [{"type": "Point", "coordinates": [1, 2, 3]}]}""");
}
