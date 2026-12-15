// Extra tests for d3-array ticks / tickIncrement / tickStep / nice / range with non-finite or huge arguments (not in
// upstream). Where JS `new Array(n)` throws RangeError "Invalid array length", C# throws ArgumentOutOfRangeException
// with the same Message (rules §3 "Exceptions"). Every expected value below was produced by running d3-array
// (d3@7.9.2) in node; doubles are compared bit for bit (-0 distinct from 0, any NaN equal to any NaN).
// Not covered: valid lengths in roughly [1e8, 2^32 - 1] (e.g. ticks(0, 1, 2e9), range(2 ** 31 - 1)), where node
// aborts with a fatal "JavaScript heap out of memory" and .NET allocates or throws OutOfMemoryException.
namespace D3Net.Tests;

public class ArrayExtraTicksNonFiniteTest
{
    private static void AssertSame(double expected, double actual) =>
        Assert.True(double.IsNaN(expected) ? double.IsNaN(actual) : BitConverter.DoubleToInt64Bits(expected) == BitConverter.DoubleToInt64Bits(actual),
            $"expected {(Js.IsNegativeZero(expected) ? "-0" : Js.NumberToString(expected))} got {(Js.IsNegativeZero(actual) ? "-0" : Js.NumberToString(actual))}");

    private static void AssertSame(double[] expected, double[] actual)
    {
        Assert.Equal(expected.Length, actual.Length);
        for (var i = 0; i < expected.Length; ++i) AssertSame(expected[i], actual[i]);
    }

    // start, stop, count, ticks (null: JS throws RangeError "Invalid array length"), tickIncrement, tickStep, nice
    public static readonly TheoryData<double, double, double, double[]?, double, double, double[]> TickCases = new()
    {
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(0, 1, Infinity)
        { 0.0, 1.0, double.PositiveInfinity, new double[0], double.NegativeInfinity, 0.0, new double[] { 0.0, 1.0 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(1, 0, Infinity)
        { 1.0, 0.0, double.PositiveInfinity, new double[0], double.NegativeInfinity, -0.0, new double[] { 1.0, 0.0 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(-1, 0, Infinity)
        { -1.0, 0.0, double.PositiveInfinity, new double[0], double.NegativeInfinity, 0.0, new double[] { -1.0, 0.0 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(0, 1, NaN)
        { 0.0, 1.0, double.NaN, new double[0], double.NaN, double.NaN, new double[] { 0.0, 1.0 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(0, 1, -Infinity)
        { 0.0, 1.0, double.NegativeInfinity, new double[0], double.PositiveInfinity, double.PositiveInfinity, new double[] { 0.0, 1.0 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(0, 0, Infinity)
        { 0.0, 0.0, double.PositiveInfinity, new double[] { 0.0 }, double.NegativeInfinity, 0.0, new double[] { 0.0, 0.0 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(1, 1, NaN)
        { 1.0, 1.0, double.NaN, new double[0], double.NaN, double.NaN, new double[] { 1.0, 1.0 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(1, 1, Infinity)
        { 1.0, 1.0, double.PositiveInfinity, new double[] { 1.0 }, double.NegativeInfinity, 0.0, new double[] { 1.0, 1.0 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(Infinity, Infinity, 1)
        { double.PositiveInfinity, double.PositiveInfinity, 1.0, new double[] { double.PositiveInfinity }, double.NaN, double.NaN, new double[] { double.PositiveInfinity, double.PositiveInfinity } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(-Infinity, -Infinity, 1)
        { double.NegativeInfinity, double.NegativeInfinity, 1.0, new double[] { double.NegativeInfinity }, double.NaN, double.NaN, new double[] { double.NegativeInfinity, double.NegativeInfinity } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(NaN, 1, 1)
        { double.NaN, 1.0, 1.0, new double[0], double.NaN, double.NaN, new double[] { double.NaN, 1.0 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(0, 1, 5e-324)
        { 0.0, 1.0, 5e-324, new double[] { double.NaN }, double.PositiveInfinity, double.PositiveInfinity, new double[] { 0.0, 1.0 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(0, 1, 0.5)
        { 0.0, 1.0, 0.5, new double[] { 0.0 }, 2.0, 2.0, new double[] { 0.0, 1e+308 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(0, 1, 1e-300)
        { 0.0, 1.0, 1e-300, new double[] { 0.0 }, 1e+300, 1e+300, new double[] { 0.0, 1e+300 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(1e+308, -1e+308, 1)
        { 1e+308, -1e+308, 1.0, new double[] { double.NaN }, double.NaN, double.NegativeInfinity, new double[] { 1e+308, -1e+308 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(-1e+308, 1e+308, 10)
        { -1e+308, 1e+308, 10.0, new double[] { double.NaN }, double.PositiveInfinity, double.PositiveInfinity, new double[] { -1e+308, 1e+308 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(0, 1e-320, 10)
        { 0.0, 1e-320, 10.0, new double[0], double.NegativeInfinity, 0.0, new double[] { 0.0, 1e-320 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(0, 5e-324, 1)
        { 0.0, 5e-324, 1.0, new double[0], double.NegativeInfinity, 0.0, new double[] { 0.0, 5e-324 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(1, 2, -Infinity)
        { 1.0, 2.0, double.NegativeInfinity, new double[0], double.PositiveInfinity, double.PositiveInfinity, new double[] { 1.0, 2.0 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(1, 2, NaN)
        { 1.0, 2.0, double.NaN, new double[0], double.NaN, double.NaN, new double[] { 1.0, 2.0 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(-Infinity, 0, 1)
        { double.NegativeInfinity, 0.0, 1.0, new double[0], double.PositiveInfinity, double.PositiveInfinity, new double[] { double.NegativeInfinity, 0.0 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(0, Infinity, 1)
        { 0.0, double.PositiveInfinity, 1.0, new double[0], double.PositiveInfinity, double.PositiveInfinity, new double[] { 0.0, double.PositiveInfinity } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(0, Infinity, 10)
        { 0.0, double.PositiveInfinity, 10.0, new double[0], double.PositiveInfinity, double.PositiveInfinity, new double[] { 0.0, double.PositiveInfinity } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(-Infinity, Infinity, 10)
        { double.NegativeInfinity, double.PositiveInfinity, 10.0, new double[0], double.PositiveInfinity, double.PositiveInfinity, new double[] { double.NegativeInfinity, double.PositiveInfinity } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(0, NaN, 10)
        { 0.0, double.NaN, 10.0, new double[0], double.NaN, double.NaN, new double[] { 0.0, double.NaN } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(NaN, NaN, 10)
        { double.NaN, double.NaN, 10.0, new double[0], double.NaN, double.NaN, new double[] { double.NaN, double.NaN } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(0, 1e+300, 10)
        { 0.0, 1e+300, 10.0, new double[] { 0.0, 1e+299, 2e+299, 3e+299, 4e+299, 5e+299, 6e+299, 7e+299, 8e+299, 9e+299, 1e+300 }, 1e+299, 1e+299, new double[] { 0.0, 1e+300 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(1, 2, Infinity); ticks throws RangeError: Invalid array length
        { 1.0, 2.0, double.PositiveInfinity, null, double.NegativeInfinity, 0.0, new double[] { 1.0, 2.0 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(2, 1, Infinity); ticks throws RangeError: Invalid array length
        { 2.0, 1.0, double.PositiveInfinity, null, double.NegativeInfinity, -0.0, new double[] { 2.0, 1.0 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(-2, -1, Infinity); ticks throws RangeError: Invalid array length
        { -2.0, -1.0, double.PositiveInfinity, null, double.NegativeInfinity, 0.0, new double[] { -2.0, -1.0 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(-1, 1, Infinity); ticks throws RangeError: Invalid array length
        { -1.0, 1.0, double.PositiveInfinity, null, double.NegativeInfinity, 0.0, new double[] { -1.0, 1.0 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(1e-300, 1, Infinity); ticks throws RangeError: Invalid array length
        { 1e-300, 1.0, double.PositiveInfinity, null, double.NegativeInfinity, 0.0, new double[] { 1e-300, 1.0 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(0.5, 1.5, Infinity); ticks throws RangeError: Invalid array length
        { 0.5, 1.5, double.PositiveInfinity, null, double.NegativeInfinity, 0.0, new double[] { 0.5, 1.5 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(5, 10, Infinity); ticks throws RangeError: Invalid array length
        { 5.0, 10.0, double.PositiveInfinity, null, double.NegativeInfinity, 0.0, new double[] { 5.0, 10.0 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(1e-300, 1e-299, Infinity); ticks throws RangeError: Invalid array length
        { 1e-300, 1e-299, double.PositiveInfinity, null, double.NegativeInfinity, 0.0, new double[] { 1e-300, 1e-299 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(0, 1, 1e+300); ticks throws RangeError: Invalid array length
        { 0.0, 1.0, 1e+300, null, -1e+300, 1e-300, new double[] { 0.0, 1.0 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(1, 0, 1e+300); ticks throws RangeError: Invalid array length
        { 1.0, 0.0, 1e+300, null, double.NaN, -1e-300, new double[] { 1.0, 0.0 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(0, 1, 100000000000000000000); ticks throws RangeError: Invalid array length
        { 0.0, 1.0, 100000000000000000000.0, null, -100000000000000000000.0, 1e-20, new double[] { 0.0, 1.0 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(0, 1, 10000000000000000); ticks throws RangeError: Invalid array length
        { 0.0, 1.0, 10000000000000000.0, null, -10000000000000000.0, 1e-16, new double[] { 0.0, 1.0 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(0, 1, 1000000000000000); ticks throws RangeError: Invalid array length
        { 0.0, 1.0, 1000000000000000.0, null, -1000000000000000.0, 1e-15, new double[] { 0.0, 1.0 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(0, 1, 10000000000); ticks throws RangeError: Invalid array length
        { 0.0, 1.0, 10000000000.0, null, -10000000000.0, 1e-10, new double[] { 0.0, 1.0 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(0, 1, 4294967296); ticks throws RangeError: Invalid array length
        { 0.0, 1.0, 4294967296.0, null, -5000000000.0, 2e-10, new double[] { 0.0, 1.0 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(0, 1, 4294967295); ticks throws RangeError: Invalid array length
        { 0.0, 1.0, 4294967295.0, null, -5000000000.0, 2e-10, new double[] { 0.0, 1.0 } },
        // expected value from node d3@7.9.2: ticks/tickIncrement/tickStep/nice(0, 1e+308, 1e+308); ticks throws RangeError: Invalid array length
        { 0.0, 1e+308, 1e+308, null, 1.0, 1.0, new double[] { 0.0, 1e+308 } },
    };

    [Theory]
    [MemberData(nameof(TickCases))]
    public void TicksTickIncrementTickStepAndNiceMatchJs(double start, double stop, double count, double[]? ticks, double inc, double step, double[] nice)
    {
        if (ticks is null)
        {
            var e = Assert.Throws<ArgumentOutOfRangeException>(() => D3.Ticks(start, stop, count));
            Assert.Equal("Invalid array length", e.Message);
        }
        else AssertSame(ticks, D3.Ticks(start, stop, count));
        AssertSame(inc, D3.TickIncrement(start, stop, count));
        AssertSame(step, D3.TickStep(start, stop, count));
        AssertSame(nice, D3.Nice(start, stop, count));
    }

    // arguments of d3.range(...) (1, 2 or 3 of them), result (null: JS throws RangeError "Invalid array length")
    public static readonly TheoryData<double[], double[]?> RangeCases = new()
    {
        // expected value from node d3@7.9.2: d3.range(2147483648) throws RangeError: Invalid array length
        { new double[] { 2147483648.0 }, null },
        // expected value from node d3@7.9.2: d3.range(4294967299)
        { new double[] { 4294967299.0 }, new double[] { 0.0, 1.0, 2.0 } },
        // expected value from node d3@7.9.2: d3.range(Infinity)
        { new double[] { double.PositiveInfinity }, new double[0] },
        // expected value from node d3@7.9.2: d3.range(-Infinity)
        { new double[] { double.NegativeInfinity }, new double[0] },
        // expected value from node d3@7.9.2: d3.range(NaN)
        { new double[] { double.NaN }, new double[0] },
        // expected value from node d3@7.9.2: d3.range(0, 2147483648) throws RangeError: Invalid array length
        { new double[] { 0.0, 2147483648.0 }, null },
        // expected value from node d3@7.9.2: d3.range(0, 4294967296)
        { new double[] { 0.0, 4294967296.0 }, new double[0] },
        // expected value from node d3@7.9.2: d3.range(0, 4294967298)
        { new double[] { 0.0, 4294967298.0 }, new double[] { 0.0, 1.0 } },
        // expected value from node d3@7.9.2: d3.range(0, 1, 0)
        { new double[] { 0.0, 1.0, 0.0 }, new double[0] },
        // expected value from node d3@7.9.2: d3.range(0, 1, 0)
        { new double[] { 0.0, 1.0, -0.0 }, new double[0] },
        // expected value from node d3@7.9.2: d3.range(0, 1, Infinity)
        { new double[] { 0.0, 1.0, double.PositiveInfinity }, new double[0] },
        // expected value from node d3@7.9.2: d3.range(0, Infinity, 1)
        { new double[] { 0.0, double.PositiveInfinity, 1.0 }, new double[0] },
        // expected value from node d3@7.9.2: d3.range(0, -Infinity, -1)
        { new double[] { 0.0, double.NegativeInfinity, -1.0 }, new double[0] },
        // expected value from node d3@7.9.2: d3.range(2147483647.5) throws RangeError: Invalid array length
        { new double[] { 2147483647.5 }, null },
        // expected value from node d3@7.9.2: d3.range(-1, 4294967297)
        { new double[] { -1.0, 4294967297.0 }, new double[] { -1.0, 0.0 } },
        // expected value from node d3@7.9.2: d3.range(0, 8589934596, 2)
        { new double[] { 0.0, 8589934596.0, 2.0 }, new double[] { 0.0, 2.0 } },
        // expected value from node d3@7.9.2: d3.range(0, 1, NaN)
        { new double[] { 0.0, 1.0, double.NaN }, new double[0] },
        // expected value from node d3@7.9.2: d3.range(5, 1, -1)
        { new double[] { 5.0, 1.0, -1.0 }, new double[] { 5.0, 4.0, 3.0, 2.0 } },
        // expected value from node d3@7.9.2: d3.range(0, -2147483648)
        { new double[] { 0.0, -2147483648.0 }, new double[0] },
        // expected value from node d3@7.9.2: d3.range(0, 2147483648, -1)
        { new double[] { 0.0, 2147483648.0, -1.0 }, new double[0] },
        // expected value from node d3@7.9.2: d3.range(-2147483648, 0) throws RangeError: Invalid array length
        { new double[] { -2147483648.0, 0.0 }, null },
    };

    [Theory]
    [MemberData(nameof(RangeCases))]
    public void RangeMatchesJs(double[] args, double[]? expected)
    {
        Func<double[]> call = args.Length switch
        {
            1 => () => D3.Range(args[0]),
            2 => () => D3.Range(args[0], args[1]),
            _ => () => D3.Range(args[0], args[1], args[2]),
        };
        if (expected is null)
        {
            var e = Assert.Throws<ArgumentOutOfRangeException>(call);
            Assert.Equal("Invalid array length", e.Message);
        }
        else AssertSame(expected, call());
    }
}
