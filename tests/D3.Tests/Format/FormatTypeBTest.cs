// Port of d3-format/test/format-type-b-test.js
namespace D3Net.Tests;

public class FormatTypeBTest
{
    // it("format(\"b\") binary")
    [Fact]
    public void FormatBBinary()
    {
        Assert.Equal("1010", D3.Format("b").Invoke(10));
    }

    // it("format(\"#b\") binary with prefix")
    [Fact]
    public void FormatBBinaryWithPrefix()
    {
        Assert.Equal("0b1010", D3.Format("#b").Invoke(10));
    }
}
