// Port of d3-array/test/flatRollup-test.js
namespace D3Net.Tests;

public class FlatRollupTest
{
    private sealed record Row(string Name, string Amount, string Date);

    private static readonly Row[] Data =
    [
        new("jim", "34.0", "11/12/2015"),
        new("carl", "120.11", "11/12/2015"),
        new("stacy", "12.01", "01/04/2016"),
        new("stacy", "34.05", "01/04/2016")
    ];

    // it("flatRollup(data, reduce, accessor) returns the expected array")
    [Fact]
    public void FlatRollupDataReduceAccessorReturnsTheExpectedArray()
    {
        ArrayAssert.DeepStrictEqual(
            new object[] { ("jim", 1), ("carl", 1), ("stacy", 2) },
            D3.FlatRollup(Data, v => v.Count, d => d.Name));
    }

    // it("flatRollup(data, reduce, accessor, accessor) returns the expected array")
    [Fact]
    public void FlatRollupDataReduceAccessorAccessorReturnsTheExpectedArray()
    {
        ArrayAssert.DeepStrictEqual(
            new object[]
            {
                ("jim", "34.0", 1),
                ("carl", "120.11", 1),
                ("stacy", "12.01", 1),
                ("stacy", "34.05", 1)
            },
            D3.FlatRollup(Data, v => v.Count, d => d.Name, d => d.Amount));
        // The untyped variadic form gives the same result.
        ArrayAssert.DeepStrictEqual(
            D3.FlatRollup(Data, v => v.Count, d => d.Name, d => d.Amount),
            D3.FlatRollup(Data, v => v.Count, (d, _, _) => d.Name, (d, _, _) => d.Amount));
    }
}
