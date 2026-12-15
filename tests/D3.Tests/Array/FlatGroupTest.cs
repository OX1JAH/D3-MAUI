// Port of d3-array/test/flatGroup-test.js
namespace D3Net.Tests;

public class FlatGroupTest
{
    private sealed record Row(string Name, string Amount, string Date);

    private static readonly Row[] Data =
    [
        new("jim", "34.0", "11/12/2015"),
        new("carl", "120.11", "11/12/2015"),
        new("stacy", "12.01", "01/04/2016"),
        new("stacy", "34.05", "01/04/2016")
    ];

    // it("flatGroup(data, accessor, accessor) returns the expected array")
    [Fact]
    public void FlatGroupDataAccessorAccessorReturnsTheExpectedArray()
    {
        ArrayAssert.DeepStrictEqual(
            new object[]
            {
                ("jim", "34.0", new[] { new Row("jim", "34.0", "11/12/2015") }),
                ("carl", "120.11", new[] { new Row("carl", "120.11", "11/12/2015") }),
                ("stacy", "12.01", new[] { new Row("stacy", "12.01", "01/04/2016") }),
                ("stacy", "34.05", new[] { new Row("stacy", "34.05", "01/04/2016") })
            },
            D3.FlatGroup(Data, d => d.Name, d => d.Amount));
        // The untyped variadic form gives the same result.
        ArrayAssert.DeepStrictEqual(
            D3.FlatGroup(Data, d => d.Name, d => d.Amount),
            D3.FlatGroup(Data, (d, _, _) => d.Name, (d, _, _) => d.Amount));
    }
}
