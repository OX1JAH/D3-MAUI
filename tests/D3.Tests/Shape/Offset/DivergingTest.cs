// Port of d3-shape/test/offset/diverging-test.js
namespace D3Net.Tests;

public class ShapeOffsetDivergingTest
{
    // it("stackOffsetDiverging(series, order) applies a zero baseline, ignoring existing offsets")
    [Fact]
    public void stackOffsetDiverging_series_order_applies_a_zero_baseline_ignoring_existing_offsets()
    {
        var series = ShapeAssert.Series([
          [[1, 2], [2, 4], [3, 4]],
          [[0, 3], [0, 4], [0, 2]],
          [[0, 5], [0, 2], [0, 4]]
        ]);
        D3.StackOffsetDiverging(series, D3.StackOrderNone(series));
        ShapeAssert.DeepEqual([
          [[0, 1], [0, 2], [0, 1]],
          [[1, 4], [2, 6], [1, 3]],
          [[4, 9], [6, 8], [3, 7]]
        ], ShapeAssert.ToArrays(series));
    }

    // it("stackOffsetDiverging(series, order) handles a single series")
    [Fact]
    public void stackOffsetDiverging_series_order_handles_a_single_series()
    {
        var series = ShapeAssert.Series([
          [[1, 2], [2, 4], [3, 4]]
        ]);
        D3.StackOffsetDiverging(series, D3.StackOrderNone(series));
        ShapeAssert.DeepEqual([
          [[0, 1], [0, 2], [0, 1]]
        ], ShapeAssert.ToArrays(series));
    }

    // it("stackOffsetDiverging(series, order) treats NaN as zero")
    [Fact]
    public void stackOffsetDiverging_series_order_treats_NaN_as_zero()
    {
        var series = ShapeAssert.Series([
          [[0, 1], [0,   2], [0, 1]],
          [[0, 3], [0, double.NaN], [0, 2]],
          [[0, 5], [0,   2], [0, 4]]
        ]);
        D3.StackOffsetDiverging(series, D3.StackOrderNone(series));
        Assert.True(double.IsNaN(series[1][1][1]));
        // (JS replaces the double.NaN with double.NaN before deepStrictEqual; ShapeAssert.DeepEqual compares with Object.is, so double.NaN equals double.NaN)
        ShapeAssert.DeepEqual([
          [[0, 1], [0,     2], [0, 1]],
          [[1, 4], [0, double.NaN], [1, 3]],
          [[4, 9], [2,     4], [3, 7]]
        ], ShapeAssert.ToArrays(series));
    }

    // it("stackOffsetDiverging(series, order) observes the specified order")
    [Fact]
    public void stackOffsetDiverging_series_order_observes_the_specified_order()
    {
        var series = ShapeAssert.Series([
          [[0, 1], [0, 2], [0, 1]],
          [[0, 3], [0, 4], [0, 2]],
          [[0, 5], [0, 2], [0, 4]]
        ]);
        D3.StackOffsetDiverging(series, D3.StackOrderReverse(series));
        ShapeAssert.DeepEqual([
          [[8, 9], [6, 8], [6, 7]],
          [[5, 8], [2, 6], [4, 6]],
          [[0, 5], [0, 2], [0, 4]]
        ], ShapeAssert.ToArrays(series));
    }

    // it("stackOffsetDiverging(series, order) puts negative values below zero, in order")
    [Fact]
    public void stackOffsetDiverging_series_order_puts_negative_values_below_zero_in_order()
    {
        var series = ShapeAssert.Series([
          [[0,  1], [0, -2], [0, -1]],
          [[0, -3], [0, -4], [0, -2]],
          [[0, -5], [0, -2], [0,  4]]
        ]);
        D3.StackOffsetDiverging(series, D3.StackOrderNone(series));
        ShapeAssert.DeepEqual([
          [[ 0,  1], [-2,  0], [-1,  0]],
          [[-3,  0], [-6, -2], [-3, -1]],
          [[-8, -3], [-8, -6], [ 0,  4]]
        ], ShapeAssert.ToArrays(series));
    }

    // it("stackOffsetDiverging(series, order) puts zero values at zero, in order")
    [Fact]
    public void stackOffsetDiverging_series_order_puts_zero_values_at_zero_in_order()
    {
        var series = ShapeAssert.Series([
          [[0, 1], [0, 2], [0, -1]],
          [[0, 3], [0, 0], [0, 0]],
          [[0, 5], [0, 2], [0, 4]]
        ]);
        D3.StackOffsetDiverging(series, D3.StackOrderNone(series));
        ShapeAssert.DeepEqual([
          [[0, 1], [0, 2], [-1, 0]],
          [[1, 4], [0, 0], [0, 0]],
          [[4, 9], [2, 4], [0, 4]]
        ], ShapeAssert.ToArrays(series));
    }
}
