// Port of d3-format/test/format-type-o-test.js
namespace D3Net.Tests;

public class FormatTypeOTest
{
    // it("format(\"o\") octal")
    [Fact]
    public void FormatOOctal()
    {
        Assert.Equal("12", D3.Format("o").Invoke(10));
    }

    // it("format(\"#o\") octal with prefix")
    [Fact]
    public void FormatOOctalWithPrefix()
    {
        Assert.Equal("0o12", D3.Format("#o").Invoke(10));
    }
}
