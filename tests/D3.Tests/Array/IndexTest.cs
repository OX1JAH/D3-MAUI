// Port of d3-array/test/index-test.js
namespace D3Net.Tests;

public class IndexTest
{
    private sealed record Row(string Name, double Amount, string Date);

    private static readonly Row[] Data =
    [
        new("jim", 34.0, "11/12/2015"),
        new("carl", 120.11, "11/12/2015"),
        new("stacy", 12.01, "01/04/2016"),
        new("stacy", 34.05, "01/04/2016")
    ];

    // it("indexes(data, ...keys) returns the expected nested arrays")
    [Fact]
    public void IndexesDataKeysReturnsTheExpectedNestedArrays()
    {
        ArrayAssert.DeepStrictEqual(
            new object[]
            {
                (34.0, new Row("jim", 34.0, "11/12/2015")),
                (120.11, new Row("carl", 120.11, "11/12/2015")),
                (12.01, new Row("stacy", 12.01, "01/04/2016")),
                (34.05, new Row("stacy", 34.05, "01/04/2016"))
            },
            D3.Indexes(Data, d => d.Amount));
        ArrayAssert.DeepStrictEqual(
            new object[]
            {
                ("jim", new object[] { (34.0, new Row("jim", 34.0, "11/12/2015")) }),
                ("carl", new object[] { (120.11, new Row("carl", 120.11, "11/12/2015")) }),
                ("stacy", new object[]
                {
                    (12.01, new Row("stacy", 12.01, "01/04/2016")),
                    (34.05, new Row("stacy", 34.05, "01/04/2016"))
                })
            },
            D3.Indexes(Data, d => d.Name, d => d.Amount));
    }

    // it("index(data, ...keys) returns the expected map")
    [Fact]
    public void IndexDataKeysReturnsTheExpectedMap()
    {
        // entries(map, depth): maps compare as lists of [key, value] entries.
        ArrayAssert.DeepStrictEqual(
            D3.Indexes(Data, d => d.Amount),
            D3.Index(Data, d => d.Amount));
        ArrayAssert.DeepStrictEqual(
            D3.Indexes(Data, d => d.Name, d => d.Amount),
            D3.Index(Data, d => d.Name, d => d.Amount));
    }

    // it("index(data, ...keys) throws on a non-unique key")
    [Fact]
    public void IndexDataKeysThrowsOnANonUniqueKey()
    {
        Assert.ThrowsAny<Exception>(() => D3.Index(Data, d => d.Name));
        Assert.ThrowsAny<Exception>(() => D3.Index(Data, d => d.Date));
    }
}
