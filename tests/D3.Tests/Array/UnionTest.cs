// Port of d3-array/test/union-test.js
namespace D3Net.Tests;

public class UnionTest
{
    private static DateTime Date(string iso) => DateTime.Parse(iso + "T00:00:00Z", null, System.Globalization.DateTimeStyles.AdjustToUniversal);

    // it("union(values) returns a set of values")
    [Fact]
    public void UnionValuesReturnsASetOfValues()
    {
        ArrayAssert.SetEqual(D3.Union(new double[] { 1, 2, 3, 2, 1 }), new double[] { 1, 2, 3 });
    }

    // it("union(values, other) returns a set of values")
    [Fact]
    public void UnionValuesOtherReturnsASetOfValues()
    {
        ArrayAssert.SetEqual(D3.Union(new double[] { 1, 2 }, new double[] { 2, 3, 1 }), new double[] { 1, 2, 3 });
    }

    // it("union(...values) returns a set of values")
    [Fact]
    public void UnionValuesReturnsASetOfValues2()
    {
        ArrayAssert.SetEqual(D3.Union(new double[] { 1 }, new double[] { 2 }, new double[] { 2, 3 }, new double[] { 1 }), new double[] { 1, 2, 3 });
    }

    // it("union(...values) accepts iterables")
    [Fact]
    public void UnionValuesAcceptsIterables()
    {
        ArrayAssert.SetEqual(D3.Union(new InternSet<double>(new double[] { 1, 2, 3 })), new double[] { 1, 2, 3 });
        ArrayAssert.SetEqual(D3.Union(new byte[] { 1, 2, 3 }), new byte[] { 1, 2, 3 });
    }

    // it("union(...values) performs interning")
    [Fact]
    public void UnionValuesPerformsInterning()
    {
        ArrayAssert.SetEqual(D3.Union(new[] { Date("2021-01-01"), Date("2021-01-01"), Date("2021-01-02") }), new[] { Date("2021-01-01"), Date("2021-01-02") });
        ArrayAssert.SetEqual(D3.Union(new[] { Date("2021-01-01"), Date("2021-01-03") }, new[] { Date("2021-01-01"), Date("2021-01-02") }), new[] { Date("2021-01-01"), Date("2021-01-02"), Date("2021-01-03") });
    }
}
