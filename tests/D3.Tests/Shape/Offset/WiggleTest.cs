// Port of d3-shape/test/offset/wiggle-test.js
namespace D3Net.Tests;

public class ShapeOffsetWiggleTest
{
    // JS series.map(roundSeries): Math.round(value * 1e6) / 1e6 (NaN stays NaN)
    private static double[][][] RoundAll(double[][][] series) =>
        series.Select(s => s.Select(p => p.Select(ShapeAssert.Round6).ToArray()).ToArray()).ToArray();

    // it("stackOffsetWiggle(series, order) minimizes weighted wiggle")
    [Fact]
    public void stackOffsetWiggle_series_order_minimizes_weighted_wiggle()
    {
        var series = ShapeAssert.Series([
          [[0, 1], [0, 2], [0, 1]],
          [[0, 3], [0, 4], [0, 2]],
          [[0, 5], [0, 2], [0, 4]]
        ]);
        D3.StackOffsetWiggle(series, D3.StackOrderNone(series));
        ShapeAssert.DeepEqual(RoundAll([
          [[0, 1], [-1, 1], [0.7857143, 1.7857143]],
          [[1, 4], [ 1, 5], [1.7857143, 3.7857143]],
          [[4, 9], [ 5, 7], [3.7857143, 7.7857143]]
        ]), RoundAll(ShapeAssert.ToArrays(series)));
    }

    // it("stackOffsetWiggle(series, order) treats NaN as zero")
    [Fact]
    public void stackOffsetWiggle_series_order_treats_NaN_as_zero()
    {
        var series = ShapeAssert.Series([
          [[0,   1], [0,   2], [0,   1]],
          [[0, double.NaN], [0, double.NaN], [0, double.NaN]],
          [[0,   3], [0,   4], [0,   2]],
          [[0,   5], [0,   2], [0,   4]]
        ]);
        D3.StackOffsetWiggle(series, D3.StackOrderNone(series));
        Assert.True(double.IsNaN(series[1][0][1]));
        // JS-only: assert(isNaN(series[1][0][2])) reads a missing element (undefined), always NaN in JS; no C# equivalent
        // JS-only: assert(isNaN(series[1][0][3])) reads a missing element (undefined), always NaN in JS; no C# equivalent
        // (JS replaces the NaNs with "NaN" before deepStrictEqual; ShapeAssert.DeepEqual compares with Object.is, so NaN equals NaN)
        ShapeAssert.DeepEqual(RoundAll([
          [[0,     1], [-1,     1], [0.7857143, 1.7857143]],
          [[1, double.NaN], [ 1, double.NaN], [1.7857143,     double.NaN]],
          [[1,     4], [ 1,     5], [1.7857143, 3.7857143]],
          [[4,     9], [ 5,     7], [3.7857143, 7.7857143]]
        ]), RoundAll(ShapeAssert.ToArrays(series)));
    }

    // it("stackOffsetWiggle(series, order) observes the specified order")
    [Fact]
    public void stackOffsetWiggle_series_order_observes_the_specified_order()
    {
        var series = ShapeAssert.Series([
          [[0, 1], [0, 2], [0, 1]],
          [[0, 3], [0, 4], [0, 2]],
          [[0, 5], [0, 2], [0, 4]]
        ]);
        D3.StackOffsetWiggle(series, D3.StackOrderReverse(series));
        ShapeAssert.DeepEqual(RoundAll([
          [[8, 9], [8, 10], [7.21428571, 8.21428571]],
          [[5, 8], [4,  8], [5.21428571, 7.21428571]],
          [[0, 5], [2,  4], [1.21428571, 5.21428571]]
        ]), RoundAll(ShapeAssert.ToArrays(series)));
    }
}
