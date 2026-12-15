// Port of d3-array/test/rollup-test.js
namespace D3Net.Tests;

public class RollupTest
{
    private sealed record Row(string Name, string Amount, string Date);

    private static readonly Row[] Data =
    [
        new("jim", "3400", "11/12/2015"),
        new("carl", "12011", "11/12/2015"),
        new("stacy", "1201", "01/04/2016"),
        new("stacy", "3405", "01/04/2016")
    ];

    // it("rollup(data, reduce, accessor) returns the expected map")
    [Fact]
    public void RollupDataReduceAccessorReturnsTheExpectedMap()
    {
        ArrayAssert.DeepStrictEqual(
            new object[] { ("jim", 1), ("carl", 1), ("stacy", 2) },
            D3.Rollup(Data, v => v.Count, d => d.Name));
        ArrayAssert.DeepStrictEqual(
            new object[] { ("jim", 3400), ("carl", 12011), ("stacy", 4606) },
            D3.Rollup(Data, v => D3.Sum(v, d => d.Amount), d => d.Name));
    }

    // it("rollup(data, reduce, accessor, accessor) returns the expected map")
    [Fact]
    public void RollupDataReduceAccessorAccessorReturnsTheExpectedMap()
    {
        ArrayAssert.DeepStrictEqual(
            new object[]
            {
                ("jim", new object[] { ("3400", 1) }),
                ("carl", new object[] { ("12011", 1) }),
                ("stacy", new object[] { ("1201", 1), ("3405", 1) })
            },
            D3.Rollup(Data, v => v.Count, d => d.Name, d => d.Amount));
    }
}
