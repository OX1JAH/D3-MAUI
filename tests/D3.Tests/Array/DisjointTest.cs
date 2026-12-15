// Port of d3-array/test/disjoint-test.js
namespace D3Net.Tests;

public class DisjointTest
{
    private static DateTime Date(string iso) => DateTime.Parse(iso + "T00:00:00Z", null, System.Globalization.DateTimeStyles.AdjustToUniversal);

    private static IEnumerable<double> Odds()
    {
        for (var i = 1; true; i += 2)
        {
            yield return i;
        }
    }

    private static IEnumerable<double> Repeat(params double[] values)
    {
        while (true)
        {
            foreach (var v in values) yield return v;
        }
    }

    // it("disjoint(values, other) returns true if sets are disjoint")
    [Fact]
    public void DisjointValuesOtherReturnsTrueIfSetsAreDisjoint()
    {
        Assert.True(D3.Disjoint(new double[] { 1 }, new double[] { 2 }));
        Assert.False(D3.Disjoint(new double[] { 2, 3 }, new double[] { 3, 4 }));
        Assert.True(D3.Disjoint(new double[] { 1 }, new double[] { }));
    }

    // it("disjoint(values, other) allows values to be infinite")
    [Fact]
    public void DisjointValuesOtherAllowsValuesToBeInfinite()
    {
        Assert.False(D3.Disjoint(Odds(), new double[] { 0, 2, 4, 5 }));
    }

    // it("disjoint(values, other) allows other to be infinite")
    [Fact]
    public void DisjointValuesOtherAllowsOtherToBeInfinite()
    {
        Assert.False(D3.Disjoint(new double[] { 2 }, Repeat(1, 3, 2)));
    }

    // it("disjoint(values, other) performs interning")
    [Fact]
    public void DisjointValuesOtherPerformsInterning()
    {
        Assert.True(D3.Disjoint(new[] { Date("2021-01-01") }, new[] { Date("2021-01-02") }));
        Assert.False(D3.Disjoint(new[] { Date("2021-01-02"), Date("2021-01-03") }, new[] { Date("2021-01-03"), Date("2021-01-04") }));
        Assert.True(D3.Disjoint(new[] { Date("2021-01-01") }, new DateTime[] { }));
    }
}
