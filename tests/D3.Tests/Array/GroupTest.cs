// Port of d3-array/test/group-test.js
namespace D3Net.Tests;

public class GroupTest
{
    private sealed record Row(string Name, string Amount, string Date);

    private static readonly Row[] Data =
    [
        new("jim", "34.0", "11/12/2015"),
        new("carl", "120.11", "11/12/2015"),
        new("stacy", "12.01", "01/04/2016"),
        new("stacy", "34.05", "01/04/2016")
    ];

    // it("group(data, accessor) returns the expected map")
    [Fact]
    public void GroupDataAccessorReturnsTheExpectedMap()
    {
        // entries(map, 1): the map compares as a list of [key, value] entries.
        ArrayAssert.DeepStrictEqual(
            new object[]
            {
                ("jim", new[] { new Row("jim", "34.0", "11/12/2015") }),
                ("carl", new[] { new Row("carl", "120.11", "11/12/2015") }),
                ("stacy", new[] { new Row("stacy", "12.01", "01/04/2016"), new Row("stacy", "34.05", "01/04/2016") })
            },
            D3.Group(Data, d => d.Name));
    }

    // it("group(data, accessor, accessor) returns the expected map")
    [Fact]
    public void GroupDataAccessorAccessorReturnsTheExpectedMap()
    {
        ArrayAssert.DeepStrictEqual(
            new object[]
            {
                ("jim", new object[] { ("34.0", new[] { new Row("jim", "34.0", "11/12/2015") }) }),
                ("carl", new object[] { ("120.11", new[] { new Row("carl", "120.11", "11/12/2015") }) }),
                ("stacy", new object[]
                {
                    ("12.01", new[] { new Row("stacy", "12.01", "01/04/2016") }),
                    ("34.05", new[] { new Row("stacy", "34.05", "01/04/2016") })
                })
            },
            D3.Group(Data, d => d.Name, d => d.Amount));
    }

    // it("group(data, accessor) interns keys")
    [Fact]
    public void GroupDataAccessorInternsKeys()
    {
        var a1 = new DateTime(2001, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var a2 = new DateTime(2001, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var b = new DateTime(2002, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var data = new (DateTime, double)[] { (a1, 1), (a2, 2), (b, 3) };
        // Keys typed as object so that a key can be looked up by its millisecond timestamp (+date), like JS.
        var map = D3.Group(data, d => (object)d.Item1);
        ArrayAssert.DeepStrictEqual(new[] { (a1, 1.0), (a2, 2.0) }, map.Get(a1));
        ArrayAssert.DeepStrictEqual(new[] { (a1, 1.0), (a2, 2.0) }, map.Get(a2));
        ArrayAssert.DeepStrictEqual(new[] { (b, 3.0) }, map.Get(b));
        ArrayAssert.DeepStrictEqual(new[] { (a1, 1.0), (a2, 2.0) }, map.Get(978307200000.0)); // +a1
        ArrayAssert.DeepStrictEqual(new[] { (a1, 1.0), (a2, 2.0) }, map.Get(978307200000.0)); // +a2
        ArrayAssert.DeepStrictEqual(new[] { (b, 3.0) }, map.Get(1009843200000.0)); // +b
        Assert.Equal(a1, map.Keys().ElementAt(0));
        Assert.Equal(b, map.Keys().ElementAt(1));
    }
}
