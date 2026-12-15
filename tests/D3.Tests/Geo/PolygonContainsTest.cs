// Port of d3-geo/test/polygonContains-test.js
namespace D3Net.Tests;

public class GeoPolygonContainsTest
{
    private static int PolygonContains(IEnumerable<IEnumerable<double[]>> polygon, double[] point) =>
          GeoPolygonContains.Contains(polygon.Select(RingRadians).ToList(), PointRadians(point));

    private static List<double[]> RingRadians(IEnumerable<double[]> ring)
    {
          var r = ring.Select(PointRadians).ToList();
          r.RemoveAt(r.Count - 1);
          return r;
    }

    private static double[] PointRadians(double[] point) => [point[0] * Math.PI / 180, point[1] * Math.PI / 180];

    private static double[][] Rev(double[][] a) => Enumerable.Reverse(a).ToArray();

    private static List<double[]> Rev(List<double[]> a)
    {
          a.Reverse();
          return a;
    }

    // it("geoPolygonContains(empty, point) returns false")
    [Fact]
    public void GeoPolygonContainsEmptyPointReturnsFalse()
    {
        Assert.Equal(0, PolygonContains([], [0, 0]));
    }

    // it("geoPolygonContains(simple, point) returns the expected value")
    [Fact]
    public void GeoPolygonContainsSimplePointReturnsTheExpectedValue()
    {
        double[][][] polygon = [[[0, 0], [0, 1], [1, 1], [1, 0], [0, 0]]];
        Assert.Equal(0, PolygonContains(polygon, [0.1, 2]));
        Assert.Equal(1, PolygonContains(polygon, [0.1, 0.1]));
    }

    // it("geoPolygonContains(smallCircle, point) returns the expected value")
    [Fact]
    public void GeoPolygonContainsSmallCirclePointReturnsTheExpectedValue()
    {
        var polygon = D3.GeoCircle().Radius(60).Invoke().Coordinates;
        Assert.Equal(0, PolygonContains(polygon, [-180, 0]));
        Assert.Equal(1, PolygonContains(polygon, [1, 1]));
    }

    // it("geoPolygonContains wraps longitudes")
    [Fact]
    public void GeoPolygonContainsWrapsLongitudes()
    {
        var polygon = D3.GeoCircle().Center([300, 0]).Invoke().Coordinates;
        Assert.Equal(1, PolygonContains(polygon, [300, 0]));
        Assert.Equal(1, PolygonContains(polygon, [-60, 0]));
        Assert.Equal(1, PolygonContains(polygon, [-420, 0]));
    }

    // it("geoPolygonContains(southPole, point) returns the expected value")
    [Fact]
    public void GeoPolygonContainsSouthPolePointReturnsTheExpectedValue()
    {
        double[][][] polygon = [[[-60, -80], [60, -80], [180, -80], [-60, -80]]];
        Assert.Equal(0, PolygonContains(polygon, [0, 0]));
        Assert.Equal(1, PolygonContains(polygon, [0, -85]));
        Assert.Equal(1, PolygonContains(polygon, [0, -90]));
    }

    // it("geoPolygonContains(northPole, point) returns the expected value")
    [Fact]
    public void GeoPolygonContainsNorthPolePointReturnsTheExpectedValue()
    {
        double[][][] polygon = [[[60, 80], [-60, 80], [-180, 80], [60, 80]]];
        Assert.Equal(0, PolygonContains(polygon, [0, 0]));
        Assert.Equal(1, PolygonContains(polygon, [0, 85]));
        Assert.Equal(1, PolygonContains(polygon, [0, 90]));
        Assert.Equal(1, PolygonContains(polygon, [-100, 90]));
        Assert.Equal(0, PolygonContains(polygon, [0, -90]));
    }

    // it("geoPolygonContains(touchingPole, Pole) returns true (issue #105)")
    [Fact]
    public void GeoPolygonContainsTouchingPolePoleReturnsTrueIssue105()
    {
        double[][][] polygon = [[[0, -30], [120, -30], [0, -90], [0, -30]]];
        Assert.Equal(0, PolygonContains(polygon, [0, -90]));
        Assert.Equal(0, PolygonContains(polygon, [-60, -90]));
        Assert.Equal(0, PolygonContains(polygon, [60, -90]));
        double[][][] polygon2 = [[[0, 30], [-120, 30], [0, 90], [0, 30]]];
        Assert.Equal(0, PolygonContains(polygon2, [0, 90]));
        Assert.Equal(0, PolygonContains(polygon2, [-60, 90]));
        Assert.Equal(0, PolygonContains(polygon2, [60, 90]));
    }

    // it("geoPolygonContains(southHemispherePoly) returns the expected value")
    [Fact]
    public void GeoPolygonContainsSouthHemispherePolyReturnsTheExpectedValue()
    {
        double[][][] polygon = [[[0, 0], [10, -40], [-10, -40], [0, 0]]];
        Assert.Equal(1, PolygonContains(polygon, [0,-40.2]));
        Assert.Equal(0, PolygonContains(polygon, [0,-40.5]));
    }

    // it("geoPolygonContains(largeNearOrigin, point) returns the expected value")
    [Fact]
    public void GeoPolygonContainsLargeNearOriginPointReturnsTheExpectedValue()
    {
        double[][][] polygon = [[[0, 0], [1, 0], [1, 1], [0, 1], [0, 0]]];
        Assert.Equal(0, PolygonContains(polygon, [0.1, 0.1]));
        Assert.Equal(1, PolygonContains(polygon, [2, 0.1]));
    }

    // it("geoPolygonContains(largeNearSouthPole, point) returns the expected value")
    [Fact]
    public void GeoPolygonContainsLargeNearSouthPolePointReturnsTheExpectedValue()
    {
        double[][][] polygon = [[[-60, 80], [60, 80], [180, 80], [-60, 80]]];
        Assert.Equal(0, PolygonContains(polygon, [0, 85]));
        Assert.Equal(1, PolygonContains(polygon, [0, 0]));
    }

    // it("geoPolygonContains(largeNearNorthPole, point) returns the expected value")
    [Fact]
    public void GeoPolygonContainsLargeNearNorthPolePointReturnsTheExpectedValue()
    {
        double[][][] polygon = [[[60, -80], [-60, -80], [-180, -80], [60, -80]]];
        Assert.Equal(0, PolygonContains(polygon, [0, -85]));
        Assert.Equal(1, PolygonContains(polygon, [0, 0]));
    }

    // it("geoPolygonContains(largeCircle, point) returns the expected value")
    [Fact]
    public void GeoPolygonContainsLargeCirclePointReturnsTheExpectedValue()
    {
        var polygon = D3.GeoCircle().Radius(120).Invoke().Coordinates;
        Assert.Equal(0, PolygonContains(polygon, [-180, 0]));
        Assert.Equal(1, PolygonContains(polygon, [-90, 0]));
    }

    // it("geoPolygonContains(largeNarrowStripHole, point) returns the expected value")
    [Fact]
    public void GeoPolygonContainsLargeNarrowStripHolePointReturnsTheExpectedValue()
    {
        double[][][] polygon = [[[-170, -1], [0, -1], [170, -1], [170, 1], [0, 1], [-170, 1], [-170, -1]]];
        Assert.Equal(0, PolygonContains(polygon, [0, 0]));
        Assert.Equal(1, PolygonContains(polygon, [0, 20]));
    }

    // it("geoPolygonContains(largeNarrowEquatorialHole, point) returns the expected value")
    [Fact]
    public void GeoPolygonContainsLargeNarrowEquatorialHolePointReturnsTheExpectedValue()
    {
        var circle = D3.GeoCircle().Center([0, -90]);
          var ring0 = circle.Radius(90 - 0.01).Invoke().Coordinates[0];
          var ring1 = Rev(circle.Radius(90 + 0.01).Invoke().Coordinates[0]);
          List<double[]>[] polygon = [ring0, ring1];
        Assert.Equal(0, PolygonContains(polygon, [0, 0]));
        Assert.Equal(1, PolygonContains(polygon, [0, -90]));
    }

    // it("geoPolygonContains(largeNarrowEquatorialStrip, point) returns the expected value")
    [Fact]
    public void GeoPolygonContainsLargeNarrowEquatorialStripPointReturnsTheExpectedValue()
    {
        var circle = D3.GeoCircle().Center([0, -90]);
          var ring0 = circle.Radius(90 + 0.01).Invoke().Coordinates[0];
          var ring1 = Rev(circle.Radius(90 - 0.01).Invoke().Coordinates[0]);
          List<double[]>[] polygon = [ring0, ring1];
        Assert.Equal(0, PolygonContains(polygon, [0, -90]));
        Assert.Equal(1, PolygonContains(polygon, [0, 0]));
    }

    // it("geoPolygonContains(ringNearOrigin, point) returns the expected value")
    [Fact]
    public void GeoPolygonContainsRingNearOriginPointReturnsTheExpectedValue()
    {
        double[][] ring0 = [[0, 0], [0, 1], [1, 1], [1, 0], [0, 0]];
          double[][] ring1 = [[0.4, 0.4], [0.6, 0.4], [0.6, 0.6], [0.4, 0.6], [0.4, 0.4]];
          double[][][] polygon = [ring0, ring1];
        Assert.Equal(0, PolygonContains(polygon, [0.5, 0.5]));
        Assert.Equal(1, PolygonContains(polygon, [0.1, 0.5]));
    }

    // it("geoPolygonContains(ringEquatorial, point) returns the expected value")
    [Fact]
    public void GeoPolygonContainsRingEquatorialPointReturnsTheExpectedValue()
    {
        double[][] ring0 = [[0, -10], [-120, -10], [120, -10], [0, -10]];
          double[][] ring1 = [[0, 10], [120, 10], [-120, 10], [0, 10]];
          double[][][] polygon = [ring0, ring1];
        Assert.Equal(0, PolygonContains(polygon, [0, 20]));
        Assert.Equal(1, PolygonContains(polygon, [0, 0]));
    }

    // it("geoPolygonContains(ringExcludingBothPoles, point) returns the expected value")
    [Fact]
    public void GeoPolygonContainsRingExcludingBothPolesPointReturnsTheExpectedValue()
    {
        double[][] ring0 = [[10, 10], [-10, 10], [-10, -10], [10, -10], [10, 10]];
          double[][] ring1 = [[170, 10], [170, -10], [-170, -10], [-170, 10], [170, 10]];
          double[][][] polygon = [Rev(ring0), Rev(ring1)];
        Assert.Equal(0, PolygonContains(polygon, [0, 90]));
        Assert.Equal(1, PolygonContains(polygon, [0, 0]));
    }

    // it("geoPolygonContains(ringContainingBothPoles, point) returns the expected value")
    [Fact]
    public void GeoPolygonContainsRingContainingBothPolesPointReturnsTheExpectedValue()
    {
        double[][] ring0 = [[10, 10], [-10, 10], [-10, -10], [10, -10], [10, 10]];
          double[][] ring1 = [[170, 10], [170, -10], [-170, -10], [-170, 10], [170, 10]];
          double[][][] polygon = [ring0, ring1];
        Assert.Equal(0, PolygonContains(polygon, [0, 0]));
        Assert.Equal(1, PolygonContains(polygon, [0, 20]));
    }

    // it("geoPolygonContains(ringContainingSouthPole, point) returns the expected value")
    [Fact]
    public void GeoPolygonContainsRingContainingSouthPolePointReturnsTheExpectedValue()
    {
        double[][] ring0 = [[10, 10], [-10, 10], [-10, -10], [10, -10], [10, 10]];
          double[][] ring1 = [[0, 80], [120, 80], [-120, 80], [0, 80]];
          double[][][] polygon = [ring0, ring1];
        Assert.Equal(0, PolygonContains(polygon, [0, 90]));
        Assert.Equal(1, PolygonContains(polygon, [0, -90]));
    }

    // it("geoPolygonContains(ringContainingNorthPole, point) returns the expected value")
    [Fact]
    public void GeoPolygonContainsRingContainingNorthPolePointReturnsTheExpectedValue()
    {
        double[][] ring0 = [[10, 10], [-10, 10], [-10, -10], [10, -10], [10, 10]];
          double[][] ring1 = [[0, 80], [120, 80], [-120, 80], [0, 80]];
          double[][][] polygon = [Rev(ring0), Rev(ring1)];
        Assert.Equal(0, PolygonContains(polygon, [0, -90]));
        Assert.Equal(1, PolygonContains(polygon, [0, 90]));
    }

    // it("geoPolygonContains(selfIntersectingNearOrigin, point) returns the expected value")
    [Fact]
    public void GeoPolygonContainsSelfIntersectingNearOriginPointReturnsTheExpectedValue()
    {
        double[][][] polygon = [[[0, 0], [1, 0], [1, 3], [3, 3], [3, 1], [0, 1], [0, 0]]];
        Assert.Equal(0, PolygonContains(polygon, [15, 0.5]));
        Assert.Equal(0, PolygonContains(polygon, [12, 2]));
        Assert.Equal(1, PolygonContains(polygon, [0.5, 0.5]));
        Assert.Equal(1, PolygonContains(polygon, [2, 2]));
    }

    // it("geoPolygonContains(selfIntersectingNearSouthPole, point) returns the expected value")
    [Fact]
    public void GeoPolygonContainsSelfIntersectingNearSouthPolePointReturnsTheExpectedValue()
    {
        double[][][] polygon = [[[-10, -80], [120, -80], [-120, -80], [10, -85], [10, -75], [-10, -75], [-10, -80]]];
        Assert.Equal(0, PolygonContains(polygon, [0, 0]));
        Assert.Equal(1, PolygonContains(polygon, [0, -76]));
        Assert.Equal(1, PolygonContains(polygon, [0, -89]));
    }

    // it("geoPolygonContains(selfIntersectingNearNorthPole, point) returns the expected value")
    [Fact]
    public void GeoPolygonContainsSelfIntersectingNearNorthPolePointReturnsTheExpectedValue()
    {
        double[][][] polygon = [[[-10, 80], [-10, 75], [10, 75], [10, 85], [-120, 80], [120, 80], [-10, 80]]];
        Assert.Equal(0, PolygonContains(polygon, [0, 0]));
        Assert.Equal(1, PolygonContains(polygon, [0, 76]));
        Assert.Equal(1, PolygonContains(polygon, [0, 89]));
    }

    // it("geoPolygonContains(hemisphereTouchingTheSouthPole, point) returns the expected value")
    [Fact]
    public void GeoPolygonContainsHemisphereTouchingTheSouthPolePointReturnsTheExpectedValue()
    {
        var polygon = D3.GeoCircle().Radius(90).Invoke().Coordinates;
        Assert.Equal(1, PolygonContains(polygon, [0, 0]));
    }

    // it("geoPolygonContains(triangleTouchingTheSouthPole, point) returns the expected value")
    [Fact]
    public void GeoPolygonContainsTriangleTouchingTheSouthPolePointReturnsTheExpectedValue()
    {
        double[][][] polygon = [[[180, -90], [-45, 0], [45, 0], [180, -90]]];
        Assert.Equal(0, PolygonContains(polygon, [-46, 0]));
        Assert.Equal(0, PolygonContains(polygon, [0, 1]));
        Assert.Equal(0, PolygonContains(polygon, [-90, -80]));
        Assert.Equal(1, PolygonContains(polygon, [-44, 0]));
        Assert.Equal(1, PolygonContains(polygon, [0, 0]));
        Assert.Equal(1, PolygonContains(polygon, [0, -30]));
        Assert.Equal(1, PolygonContains(polygon, [30, -80]));
    }

    // it("geoPolygonContains(triangleTouchingTheSouthPole2, point) returns the expected value")
    [Fact]
    public void GeoPolygonContainsTriangleTouchingTheSouthPole2PointReturnsTheExpectedValue()
    {
        double[][][] polygon = [[[-45, 0], [45, 0], [180, -90], [-45, 0]]];
        Assert.Equal(0, PolygonContains(polygon, [-46, 0]));
        Assert.Equal(0, PolygonContains(polygon, [0, 1]));
        Assert.Equal(0, PolygonContains(polygon, [-90, -80]));
        Assert.Equal(1, PolygonContains(polygon, [-44, 0]));
        Assert.Equal(1, PolygonContains(polygon, [0, 0]));
        Assert.Equal(1, PolygonContains(polygon, [0, -30]));
        Assert.Equal(1, PolygonContains(polygon, [30, -80]));
    }

    // it("geoPolygonContains(triangleTouchingTheSouthPole3, point) returns the expected value")
    [Fact]
    public void GeoPolygonContainsTriangleTouchingTheSouthPole3PointReturnsTheExpectedValue()
    {
        double[][][] polygon = [[[180, -90], [-135, 0], [135, 0], [180, -90]]];
        Assert.Equal(0, PolygonContains(polygon, [180, 0]));
        Assert.Equal(0, PolygonContains(polygon, [150, 0]));
        Assert.Equal(0, PolygonContains(polygon, [180, -30]));
        Assert.Equal(0, PolygonContains(polygon, [150, -80]));
        Assert.Equal(1, PolygonContains(polygon, [0, 0]));
        Assert.Equal(1, PolygonContains(polygon, [180, 1]));
        Assert.Equal(1, PolygonContains(polygon, [-90, -80]));
    }

    // it("geoPolygonContains(triangleTouchingTheNorthPole, point) returns the expected value")
    [Fact]
    public void GeoPolygonContainsTriangleTouchingTheNorthPolePointReturnsTheExpectedValue()
    {
        double[][][] polygon = [[[180, 90], [45, 0], [-45, 0], [180, 90]]];
        Assert.Equal(0, PolygonContains(polygon, [-90, 0]));
        Assert.Equal(0, PolygonContains(polygon, [0, -1]));
        Assert.Equal(0, PolygonContains(polygon, [0, -80]));
        Assert.Equal(0, PolygonContains(polygon, [-90, 1]));
        Assert.Equal(0, PolygonContains(polygon, [-90, 80]));
        Assert.Equal(1, PolygonContains(polygon, [-44, 10]));
        Assert.Equal(1, PolygonContains(polygon, [0, 10]));
        Assert.Equal(1, PolygonContains(polygon, [30, 80]));
    }

}
