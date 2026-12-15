// Port of d3-array/test/intersection-test.js
namespace D3Net.Tests;

public class IntersectionTest
{
    private static DateTime Date(string iso) => DateTime.Parse(iso + "T00:00:00Z", null, System.Globalization.DateTimeStyles.AdjustToUniversal);

    // it("intersection(values) returns a set of values")
    [Fact]
    public void IntersectionValuesReturnsASetOfValues()
    {
        ArrayAssert.SetEqual(D3.Intersection(new double[] { 1, 2, 3, 2, 1 }), new double[] { 1, 2, 3 });
    }

    // it("intersection(values, other) returns a set of values")
    [Fact]
    public void IntersectionValuesOtherReturnsASetOfValues()
    {
        ArrayAssert.SetEqual(D3.Intersection(new double[] { 1, 2 }, new double[] { 2, 3, 1 }), new double[] { 1, 2 });
        ArrayAssert.SetEqual(D3.Intersection(new double[] { 2, 1, 3 }, new double[] { 4, 3, 1 }), new double[] { 1, 3 });
    }

    // it("intersection(...values) returns a set of values")
    [Fact]
    public void IntersectionValuesReturnsASetOfValues2()
    {
        ArrayAssert.SetEqual(D3.Intersection(new double[] { 1, 2 }, new double[] { 2, 1 }, new double[] { 2, 3 }), new double[] { 2 });
    }

    // it("intersection(...values) accepts iterables")
    [Fact]
    public void IntersectionValuesAcceptsIterables()
    {
        ArrayAssert.SetEqual(D3.Intersection(new InternSet<double>(new double[] { 1, 2, 3 })), new double[] { 1, 2, 3 });
    }

    // it("intersection(...values) performs interning")
    [Fact]
    public void IntersectionValuesPerformsInterning()
    {
        ArrayAssert.SetEqual(D3.Intersection(new[] { Date("2021-01-01"), Date("2021-01-03") }, new[] { Date("2021-01-01"), Date("2021-01-02") }), new[] { Date("2021-01-01") });
    }
}
