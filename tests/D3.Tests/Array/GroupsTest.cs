// Port of d3-array/test/groups-test.js
namespace D3Net.Tests;

public class GroupsTest
{
    private sealed record Row(string Name, string Amount, string Date);

    private static readonly Row[] Data =
    [
        new("jim", "34.0", "11/12/2015"),
        new("carl", "120.11", "11/12/2015"),
        new("stacy", "12.01", "01/04/2016"),
        new("stacy", "34.05", "01/04/2016")
    ];

    // it("groups(data, accessor) returns the expected array")
    [Fact]
    public void GroupsDataAccessorReturnsTheExpectedArray()
    {
        ArrayAssert.DeepStrictEqual(
            new object[]
            {
                ("jim", new[] { new Row("jim", "34.0", "11/12/2015") }),
                ("carl", new[] { new Row("carl", "120.11", "11/12/2015") }),
                ("stacy", new[] { new Row("stacy", "12.01", "01/04/2016"), new Row("stacy", "34.05", "01/04/2016") })
            },
            D3.Groups(Data, d => d.Name));
    }

    // it("groups(data, accessor, accessor) returns the expected array")
    [Fact]
    public void GroupsDataAccessorAccessorReturnsTheExpectedArray()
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
            D3.Groups(Data, d => d.Name, d => d.Amount));
    }
}
