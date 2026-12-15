// Port of d3-array/test/difference-test.js
namespace D3Net.Tests;

public class DifferenceTest
{
    private static DateTime Date(string iso) => DateTime.Parse(iso + "T00:00:00Z", null, System.Globalization.DateTimeStyles.AdjustToUniversal);

    // it("difference(values, other) returns a set of values")
    [Fact]
    public void DifferenceValuesOtherReturnsASetOfValues()
    {
        ArrayAssert.SetEqual(D3.Difference(new double[] { 1, 2, 3 }, new double[] { 2, 1 }), new double[] { 3 });
        ArrayAssert.SetEqual(D3.Difference(new double[] { 1, 2 }, new double[] { 2, 3, 1 }), new double[] { });
        ArrayAssert.SetEqual(D3.Difference(new double[] { 2, 1, 3 }, new double[] { 4, 3, 1 }), new double[] { 2 });
    }

    // it("difference(...values) accepts iterables")
    [Fact]
    public void DifferenceValuesAcceptsIterables()
    {
        ArrayAssert.SetEqual(D3.Difference(new InternSet<double>(new double[] { 1, 2, 3 }), new InternSet<double>(new double[] { 1 })), new double[] { 2, 3 });
    }

    // it("difference(values, other) performs interning")
    [Fact]
    public void DifferenceValuesOtherPerformsInterning()
    {
        ArrayAssert.SetEqual(D3.Difference(new[] { Date("2021-01-01"), Date("2021-01-02"), Date("2021-01-03") }, new[] { Date("2021-01-02"), Date("2021-01-01") }), new[] { Date("2021-01-03") });
        ArrayAssert.SetEqual(D3.Difference(new[] { Date("2021-01-01"), Date("2021-01-02") }, new[] { Date("2021-01-02"), Date("2021-01-03"), Date("2021-01-01") }), new DateTime[] { });
        ArrayAssert.SetEqual(D3.Difference(new[] { Date("2021-01-02"), Date("2021-01-01"), Date("2021-01-03") }, new[] { Date("2021-01-04"), Date("2021-01-03"), Date("2021-01-01") }), new[] { Date("2021-01-02") });
    }
}
