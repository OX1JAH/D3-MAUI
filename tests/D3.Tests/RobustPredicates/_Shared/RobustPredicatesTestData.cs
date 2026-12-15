// Test helpers for the robust-predicates port (no JS counterpart; replaces node:fs + Number parsing + Math.sign).
using System.Globalization;

namespace D3Net.Tests;

/// <summary>Loads the RobustPredicates test fixtures and node-generated expected-value files.</summary>
public static class RobustPredicatesTestData
{
    /// <summary>Path of a file in tests/D3.Tests/RobustPredicates/data.</summary>
    public static string Path(params string[] parts) =>
        TestPaths.Data(new[] { "RobustPredicates", "data" }.Concat(parts).ToArray());

    /// <summary>
    /// Reads an upstream fixture file exactly as the JS test does:
    /// <c>readFileSync(...).trim().split(/\r?\n/)</c>, then <c>line.split(' ').map(Number)</c>.
    /// The decimal strings are plain decimal literals, for which .NET's invariant double parsing is correctly
    /// rounded like JS <c>Number</c> (verified bit-for-bit by ExtraRobustPredicatesTest).
    /// </summary>
    public static List<(string Line, double[] Values)> Fixture(string name)
    {
        var text = File.ReadAllText(Path("fixtures", name + ".txt")).Trim();
        var result = new List<(string, double[])>();
        foreach (var line in text.Split('\n'))
        {
            var l = line.TrimEnd('\r');
            result.Add((l, l.Split(' ').Select(s => double.Parse(s, NumberStyles.Float, CultureInfo.InvariantCulture)).ToArray()));
        }
        return result;
    }

    /// <summary>Reads a node-generated data file whose lines are space-separated 16-hex-digit IEEE-754 bit patterns.</summary>
    public static List<double[]> Hex(string file)
    {
        var result = new List<double[]>();
        foreach (var line in File.ReadAllLines(Path(file)))
        {
            if (line.Length == 0) continue;
            result.Add(line.Split(' ').Select(h => BitConverter.UInt64BitsToDouble(ulong.Parse(h, NumberStyles.HexNumber, CultureInfo.InvariantCulture))).ToArray());
        }
        return result;
    }

    /// <summary>JS <c>Math.sign</c>: NaN for NaN, ±0 for ±0, otherwise ±1 (System.Math.Sign throws on NaN).</summary>
    public static double JsSign(double x) => double.IsNaN(x) ? double.NaN : x > 0 ? 1 : x < 0 ? -1 : x;

    /// <summary>Exact bitwise equality (distinguishes -0 from 0 and treats NaN payloads as equal only if identical).</summary>
    public static bool SameBits(double a, double b) => BitConverter.DoubleToInt64Bits(a) == BitConverter.DoubleToInt64Bits(b);

    /// <summary>The npm <c>nextafter(x, y)</c> package: the next representable double after x in the direction of y.</summary>
    public static double NextAfter(double x, double y) =>
        double.IsNaN(x) || double.IsNaN(y) ? double.NaN : x == y ? y : y > x ? Math.BitIncrement(x) : Math.BitDecrement(x);
}
