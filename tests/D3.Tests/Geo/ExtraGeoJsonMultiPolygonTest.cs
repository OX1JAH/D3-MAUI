// Extra tests (no JS file): the IGeoJsonMultiPolygon overloads (Cleanup 4). JS d3-geo duck-types GeoJSON, so any
// {type: "MultiPolygon", coordinates} object (e.g. a d3-contour result) is accepted as is; d3-geo ignores objects of
// unknown type. These tests use a stand-alone implementation (Geo does not reference Contour).
namespace D3Net.Tests;

public class GeoExtraMultiPolygonInterfaceTest
{
    private sealed class Shape(string type, List<List<List<double[]>>> coordinates) : IGeoJsonMultiPolygon
    {
        public string Type { get; } = type;
        public List<List<List<double[]>>> Coordinates { get; } = coordinates;
    }

    private static List<List<List<double[]>>> Squares() =>
    [
        [[[0, 0], [0, 10], [10, 10], [10, 0], [0, 0]], [[2, 2], [8, 2], [8, 8], [2, 8], [2, 2]]],
        [[[20, 0], [20, 5], [25, 5], [25, 0], [20, 0]]],
    ];

    [Fact]
    public void EveryOverloadMatchesTheGeoMultiPolygonResult()
    {
        var shape = new Shape("MultiPolygon", Squares());
        var geo = new GeoMultiPolygon(Squares());
        var path = D3.GeoPath();
        Assert.Equal(path.Invoke(geo), path.Invoke(shape));
        Assert.Equal("M0,0L0,10L10,10L10,0ZM2,2L8,2L8,8L2,8ZM20,0L20,5L25,5L25,0Z", path.Invoke(shape));
        Assert.Equal(path.Area(geo), path.Area(shape));
        Assert.Equal(path.Bounds(geo), path.Bounds(shape));
        Assert.Equal(path.Centroid(geo), path.Centroid(shape));
        Assert.Equal(path.Measure(geo), path.Measure(shape));
        Assert.Equal(D3.GeoArea(geo), D3.GeoArea(shape));
        Assert.Equal(D3.GeoBounds(geo), D3.GeoBounds(shape));
        Assert.Equal(D3.GeoCentroid(geo), D3.GeoCentroid(shape));
        Assert.Equal(D3.GeoLength(geo), D3.GeoLength(shape));
        Assert.Equal(D3.GeoContains(geo, [5, 1]), D3.GeoContains(shape, [5, 1]));
        Assert.Equal(D3.GeoContains(geo, [5, 5]), D3.GeoContains(shape, [5, 5]));
        Assert.Equal(D3.GeoIdentity().FitSize([100, 100], geo).Scale(), D3.GeoIdentity().FitSize([100, 100], shape).Scale());
        Assert.Equal(D3.GeoMercator().FitExtent([[10, 10], [90, 90]], geo).Translate(), D3.GeoMercator().FitExtent([[10, 10], [90, 90]], shape).Translate());
        Assert.Equal(D3.GeoAlbersUsa().FitWidth(500, geo).Scale(), D3.GeoAlbersUsa().FitWidth(500, shape).Scale());
        var n = 0;
        D3.GeoStream(shape, new GeoStreamObject { Point = (_, _, _) => n++, LineStart = () => { }, LineEnd = () => { }, PolygonStart = () => { }, PolygonEnd = () => { } });
        Assert.Equal(12, n); // each closed ring streams its points without the closing one
    }

    [Fact]
    public void TheCoordinatesAreNotCopied()
    {
        var shape = new Shape("MultiPolygon", Squares());
        var path = D3.GeoPath();
        var before = path.Invoke(shape);
        shape.Coordinates[1][0][1][1] = 7; // [20, 5] -> [20, 7]
        Assert.NotEqual(before, path.Invoke(shape));
        Assert.Equal("M0,0L0,10L10,10L10,0ZM2,2L8,2L8,8L2,8ZM20,0L20,7L25,5L25,0Z", path.Invoke(shape));
    }

    [Fact]
    public void AnObjectOfAnotherTypeIsIgnoredLikeAnUnknownType()
    {
        var shape = new Shape("Unknown", Squares());
        Assert.Null(D3.GeoPath().Invoke(shape));
        Assert.Equal(0, D3.GeoPath().Area(shape));
        Assert.Equal(0, D3.GeoArea(shape));
    }

    [Fact]
    public void NullStillBindsToTheGeoObjectOverloads()
    {
        Assert.Null(D3.GeoPath().Invoke(null));
        Assert.Null(D3.GeoPath().Invoke((IGeoJsonMultiPolygon?)null));
        D3.GeoStream(null, new GeoStreamObject());
        Assert.Equal(0, D3.GeoArea(null));
    }
}
