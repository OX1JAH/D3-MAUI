// Port of d3-array/test/subset-test.js
namespace D3Net.Tests;

public class SubsetTest
{
    private static DateTime Date(string iso) => DateTime.Parse(iso + "T00:00:00Z", null, System.Globalization.DateTimeStyles.AdjustToUniversal);

    // it("subset(values, other) returns true if values is a subset of others")
    [Fact]
    public void SubsetValuesOtherReturnsTrueIfValuesIsASubsetOfOthers()
    {
        Assert.True(D3.Subset(new double[] { 2 }, new double[] { 1, 2 }));
        Assert.False(D3.Subset(new double[] { 3, 4 }, new double[] { 2, 3 }));
        Assert.True(D3.Subset(new double[] { }, new double[] { 1 }));
    }

    // it("subset(values, other) performs interning")
    [Fact]
    public void SubsetValuesOtherPerformsInterning()
    {
        Assert.True(D3.Subset(new[] { Date("2021-01-02") }, new[] { Date("2021-01-01"), Date("2021-01-02") }));
        Assert.False(D3.Subset(new[] { Date("2021-01-03"), Date("2021-01-04") }, new[] { Date("2021-01-02"), Date("2021-01-03") }));
        Assert.True(D3.Subset(new DateTime[] { }, new[] { Date("2021-01-01") }));
    }
}
