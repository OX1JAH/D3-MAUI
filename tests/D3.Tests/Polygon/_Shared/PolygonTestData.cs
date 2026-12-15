namespace D3Net.Tests;

/// <summary>Shared fixtures for the d3-polygon tests.</summary>
public static class PolygonTestData
{
    /// <summary>The "very large polygon" built inline by area-test.js and centroid-test.js.</summary>
    public static List<double[]> VeryLargePolygon()
    {
        const double stop = 1e8;
        const double step = 1e4;
        var points = new List<double[]>();
        for (double value = 0; value < stop; value += step) points.Add([0, value]);
        for (double value = 0; value < stop; value += step) points.Add([value, stop]);
        for (double value = stop - step; value >= 0; value -= step) points.Add([stop, value]);
        for (double value = stop - step; value >= 0; value -= step) points.Add([value, 0]);
        return points;
    }
}
