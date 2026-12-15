// Port of d3-contour/test/asserts.js, plus exact (deepStrictEqual-style) comparison of contour geometries with JSON.
using System.Text.Json;

namespace D3Net.Tests;

/// <summary>Assertions for the contour tests.</summary>
public static class ContourAssert
{
    /// <summary>assertInDelta(actual, expected, delta = 1e-6).</summary>
    public static void InDelta(double actual, double expected, double delta = 1e-6)
    {
        Assert.True(actual >= expected - delta && actual <= expected + delta, $"expected {expected} ± {delta}, got {actual}");
    }

    /// <summary>assertInDelta for arrays.</summary>
    public static void InDelta(IReadOnlyList<double> actual, IReadOnlyList<double> expected, double delta = 1e-6)
    {
        Assert.Equal(expected.Count, actual.Count);
        for (var i = 0; i < expected.Count; ++i) InDelta(actual[i], expected[i], delta);
    }

    /// <summary>
    /// Decodes a JSON number as written by gen-data.mjs: a number, or one of "NaN", "Infinity", "-Infinity", "-0".
    /// </summary>
    public static double Num(JsonElement e) => e.ValueKind switch
    {
        JsonValueKind.Number => e.GetDouble(),
        JsonValueKind.String => e.GetString() switch
        {
            "NaN" => double.NaN,
            "Infinity" => double.PositiveInfinity,
            "-Infinity" => double.NegativeInfinity,
            "-0" => -0.0,
            var s => throw new InvalidOperationException("bad number " + s)
        },
        _ => throw new InvalidOperationException("bad number kind " + e.ValueKind)
    };

    /// <summary>Decodes a JSON array of numbers (null = JS null).</summary>
    public static double?[] Nums(JsonElement e) =>
        e.EnumerateArray().Select(x => x.ValueKind == JsonValueKind.Null ? (double?)null : Num(x)).ToArray();

    /// <summary>Object.is on doubles.</summary>
    public static void Same(double expected, double actual, string where)
    {
        Assert.True(expected.Equals(actual) && double.IsNegative(expected) == double.IsNegative(actual),
            $"{where}: expected {Js.NumberToString(expected)} ({BitConverter.DoubleToInt64Bits(expected):x16}), got {Js.NumberToString(actual)} ({BitConverter.DoubleToInt64Bits(actual):x16})");
    }

    /// <summary>
    /// Asserts that the contour equals the expected JSON object <c>{value, coordinates}</c> (the "type" key, if
    /// present, must be "MultiPolygon"), comparing every number exactly (Object.is).
    /// </summary>
    public static void Equal(JsonElement expected, ContourMultiPolygon actual, string where = "")
    {
        Assert.Equal("MultiPolygon", actual.Type);
        if (expected.TryGetProperty("type", out var type)) Assert.Equal(type.GetString(), actual.Type);
        Same(Num(expected.GetProperty("value")), actual.Value, where + " value");
        var polygons = expected.GetProperty("coordinates");
        Assert.True(polygons.GetArrayLength() == actual.Coordinates.Count,
            $"{where}: expected {polygons.GetArrayLength()} polygons, got {actual.Coordinates.Count}");
        var p = 0;
        foreach (var polygon in polygons.EnumerateArray())
        {
            var actualPolygon = actual.Coordinates[p];
            Assert.True(polygon.GetArrayLength() == actualPolygon.Count,
                $"{where} polygon {p}: expected {polygon.GetArrayLength()} rings, got {actualPolygon.Count}");
            var r = 0;
            foreach (var ring in polygon.EnumerateArray())
            {
                var actualRing = actualPolygon[r];
                Assert.True(ring.GetArrayLength() == actualRing.Count,
                    $"{where} polygon {p} ring {r}: expected {ring.GetArrayLength()} points, got {actualRing.Count}");
                var i = 0;
                foreach (var point in ring.EnumerateArray())
                {
                    Assert.Equal(2, actualRing[i].Length);
                    Same(Num(point[0]), actualRing[i][0], $"{where} polygon {p} ring {r} point {i} x");
                    Same(Num(point[1]), actualRing[i][1], $"{where} polygon {p} ring {r} point {i} y");
                    ++i;
                }
                ++r;
            }
            ++p;
        }
    }

    /// <summary>Asserts that the contours equal the expected JSON array of geometry objects.</summary>
    public static void Equal(JsonElement expected, IReadOnlyList<ContourMultiPolygon> actual, string where = "")
    {
        Assert.True(expected.GetArrayLength() == actual.Count, $"{where}: expected {expected.GetArrayLength()} contours, got {actual.Count}");
        var i = 0;
        foreach (var e in expected.EnumerateArray()) Equal(e, actual[i], $"{where} [{i++}]");
    }

    /// <summary>deepStrictEqual of a contour against a JSON literal (as written in the upstream tests).</summary>
    public static void Equal(string expectedJson, ContourMultiPolygon actual)
    {
        using var doc = JsonDocument.Parse(expectedJson);
        Equal(doc.RootElement, actual);
    }

    /// <summary>deepStrictEqual of contours against a JSON literal (as written in the upstream tests).</summary>
    public static void Equal(string expectedJson, IReadOnlyList<ContourMultiPolygon> actual)
    {
        using var doc = JsonDocument.Parse(expectedJson);
        Equal(doc.RootElement, actual);
    }
}
