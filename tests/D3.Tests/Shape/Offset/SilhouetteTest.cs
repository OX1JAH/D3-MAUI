// Port of d3-shape/test/offset/silhouette-test.js
namespace D3Net.Tests;

public class ShapeOffsetSilhouetteTest
{
    // it("stackOffsetSilhouette(series, order) centers the stack around zero")
    [Fact]
    public void stackOffsetSilhouette_series_order_centers_the_stack_around_zero()
    {
        var series = ShapeAssert.Series([
          [[0, 1], [0, 2], [0, 1]],
          [[0, 3], [0, 4], [0, 2]],
          [[0, 5], [0, 2], [0, 4]]
        ]);
        D3.StackOffsetSilhouette(series, D3.StackOrderNone(series));
        ShapeAssert.DeepEqual([
          [[0 - 9.0 / 2, 1 - 9.0 / 2], [0 - 8.0 / 2, 2 - 8.0 / 2], [0 - 7.0 / 2, 1 - 7.0 / 2]],
          [[1 - 9.0 / 2, 4 - 9.0 / 2], [2 - 8.0 / 2, 6 - 8.0 / 2], [1 - 7.0 / 2, 3 - 7.0 / 2]],
          [[4 - 9.0 / 2, 9 - 9.0 / 2], [6 - 8.0 / 2, 8 - 8.0 / 2], [3 - 7.0 / 2, 7 - 7.0 / 2]]
        ], ShapeAssert.ToArrays(series));
    }

    // it("stackOffsetSilhouette(series, order) treats NaN as zero")
    [Fact]
    public void stackOffsetSilhouette_series_order_treats_NaN_as_zero()
    {
        var series = ShapeAssert.Series([
          [[0, 1], [0,   2], [0, 1]],
          [[0, 3], [0, double.NaN], [0, 2]],
          [[0, 5], [0,   2], [0, 4]]
        ]);
        D3.StackOffsetSilhouette(series, D3.StackOrderNone(series));
        Assert.True(double.IsNaN(series[1][1][1]));
        // (JS replaces the double.NaN with double.NaN before deepStrictEqual; ShapeAssert.DeepEqual compares with Object.is, so double.NaN equals double.NaN)
        ShapeAssert.DeepEqual([
          [[0 - 9.0 / 2, 1 - 9.0 / 2], [0 - 4.0 / 2, 2 - 4.0 / 2], [0 - 7.0 / 2, 1 - 7.0 / 2]],
          [[1 - 9.0 / 2, 4 - 9.0 / 2], [2 - 4.0 / 2,     double.NaN], [1 - 7.0 / 2, 3 - 7.0 / 2]],
          [[4 - 9.0 / 2, 9 - 9.0 / 2], [2 - 4.0 / 2, 4 - 4.0 / 2], [3 - 7.0 / 2, 7 - 7.0 / 2]]
        ], ShapeAssert.ToArrays(series));
    }

    // it("stackOffsetSilhouette(series, order) observes the specified order")
    [Fact]
    public void stackOffsetSilhouette_series_order_observes_the_specified_order()
    {
        var series = ShapeAssert.Series([
          [[0, 1], [0, 2], [0, 1]],
          [[0, 3], [0, 4], [0, 2]],
          [[0, 5], [0, 2], [0, 4]]
        ]);
        D3.StackOffsetSilhouette(series, D3.StackOrderReverse(series));
        ShapeAssert.DeepEqual([
          [[8 - 9.0 / 2, 9 - 9.0 / 2], [6 - 8.0 / 2, 8 - 8.0 / 2], [6 - 7.0 / 2, 7 - 7.0 / 2]],
          [[5 - 9.0 / 2, 8 - 9.0 / 2], [2 - 8.0 / 2, 6 - 8.0 / 2], [4 - 7.0 / 2, 6 - 7.0 / 2]],
          [[0 - 9.0 / 2, 5 - 9.0 / 2], [0 - 8.0 / 2, 2 - 8.0 / 2], [0 - 7.0 / 2, 4 - 7.0 / 2]]
        ], ShapeAssert.ToArrays(series));
    }
}
