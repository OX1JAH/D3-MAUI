// Port of d3-array/test/superset-test.js
namespace D3Net.Tests;

public class SupersetTest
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

    // it("superset(values, other) returns true if values is a superset of others")
    [Fact]
    public void SupersetValuesOtherReturnsTrueIfValuesIsASupersetOfOthers()
    {
        Assert.True(D3.Superset(new double[] { 1, 2 }, new double[] { 2 }));
        Assert.False(D3.Superset(new double[] { 2, 3 }, new double[] { 3, 4 }));
        Assert.True(D3.Superset(new double[] { 1 }, new double[] { }));
    }

    // it("superset(values, other) allows values to be infinite")
    [Fact]
    public void SupersetValuesOtherAllowsValuesToBeInfinite()
    {
        Assert.True(D3.Superset(Odds(), new double[] { 1, 3, 5 }));
    }

    // it("superset(values, other) allows other to be infinite")
    [Fact]
    public void SupersetValuesOtherAllowsOtherToBeInfinite()
    {
        Assert.False(D3.Superset(new double[] { 1, 3, 5 }, Repeat(1, 3, 2)));
    }

    // it("superset(values, other) performs interning")
    [Fact]
    public void SupersetValuesOtherPerformsInterning()
    {
        Assert.True(D3.Superset(new[] { Date("2021-01-01"), Date("2021-01-02") }, new[] { Date("2021-01-02") }));
        Assert.False(D3.Superset(new[] { Date("2021-01-02"), Date("2021-01-03") }, new[] { Date("2021-01-03"), Date("2021-01-04") }));
        Assert.True(D3.Superset(new[] { Date("2021-01-01") }, new DateTime[] { }));
    }
}
