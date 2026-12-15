// Port of d3-format/test/format-type-x-test.js
namespace D3Net.Tests;

public class FormatTypeXTest
{
    // it("format(\"x\") returns the expected hexadecimal (lowercase) string")
    [Fact]
    public void FormatXReturnsTheExpectedHexadecimalLowercaseString()
    {
        Assert.Equal("deadbeef", D3.Format("x").Invoke(0xdeadbeef));
    }

    // it("format(\"#x\") returns the expected hexadecimal (lowercase) string with prefix")
    [Fact]
    public void FormatXReturnsTheExpectedHexadecimalLowercaseStringWithPrefix()
    {
        Assert.Equal("0xdeadbeef", D3.Format("#x").Invoke(0xdeadbeef));
    }

    // it("format(\",x\") groups thousands")
    [Fact]
    public void FormatXGroupsThousands()
    {
        Assert.Equal("de,adb,eef", D3.Format(",x").Invoke(0xdeadbeef));
    }

    // it("format(\",x\") groups thousands")
    [Fact]
    public void FormatXGroupsThousands_2()
    {
        Assert.Equal("de,adb,eef", D3.Format(",x").Invoke(0xdeadbeef));
    }

    // it("format(\"#,x\") does not group the prefix")
    [Fact]
    public void FormatXDoesNotGroupThePrefix()
    {
        Assert.Equal("0xade,adb,eef", D3.Format("#,x").Invoke(0xadeadbeef));
    }

    // it("format(\"+#x\") puts the sign before the prefix")
    [Fact]
    public void FormatXPutsTheSignBeforeThePrefix()
    {
        Assert.Equal("+0xdeadbeef", D3.Format("+#x").Invoke(0xdeadbeef));
        Assert.Equal("\u22120xdeadbeef", D3.Format("+#x").Invoke(-0xdeadbeef));
        Assert.Equal(" 0xdeadbeef", D3.Format(" #x").Invoke(0xdeadbeef));
        Assert.Equal("\u22120xdeadbeef", D3.Format(" #x").Invoke(-0xdeadbeef));
    }

    // it("format(\"$,x\") formats hexadecimal currency")
    [Fact]
    public void FormatXFormatsHexadecimalCurrency()
    {
        Assert.Equal("$de,adb,eef", D3.Format("$,x").Invoke(0xdeadbeef));
    }

    // it("format(\"[.precision]x\") always has precision zero")
    [Fact]
    public void FormatPrecisionXAlwaysHasPrecisionZero()
    {
        Assert.Equal("deadbeef", D3.Format(".2x").Invoke(0xdeadbeef));
        Assert.Equal("\u22124", D3.Format(".2x").Invoke(-4.2));
    }

    // it("format(\"x\") rounds non-integers")
    [Fact]
    public void FormatXRoundsNonIntegers()
    {
        Assert.Equal("2", D3.Format("x").Invoke(2.4));
    }

    // it("format(\"x\") can format negative zero as zero")
    [Fact]
    public void FormatXCanFormatNegativeZeroAsZero()
    {
        Assert.Equal("0", D3.Format("x").Invoke(-0.0));
        Assert.Equal("0", D3.Format("x").Invoke(-1e-12));
    }

    // it("format(\"x\") does not consider -0xeee to be positive")
    [Fact]
    public void FormatXDoesNotConsider0xeeeToBePositive()
    {
        Assert.Equal("\u2212eee", D3.Format("x").Invoke(-0xeee));
    }

    // it("format(\"X\") returns the expected hexadecimal (uppercase) string")
    [Fact]
    public void FormatXReturnsTheExpectedHexadecimalUppercaseString()
    {
        Assert.Equal("DEADBEEF", D3.Format("X").Invoke(0xdeadbeef));
    }

    // it("format(\"#X\") returns the expected hexadecimal (uppercase) string with prefix")
    [Fact]
    public void FormatXReturnsTheExpectedHexadecimalUppercaseStringWithPrefix()
    {
        Assert.Equal("0xDEADBEEF", D3.Format("#X").Invoke(0xdeadbeef));
    }

    // it("format(\"X\") can format negative zero as zero")
    [Fact]
    public void FormatXCanFormatNegativeZeroAsZero_2()
    {
        Assert.Equal("0", D3.Format("X").Invoke(-0.0));
        Assert.Equal("0", D3.Format("X").Invoke(-1e-12));
    }

    // it("format(\"X\") does not consider -0xeee to be positive")
    [Fact]
    public void FormatXDoesNotConsider0xeeeToBePositive_2()
    {
        Assert.Equal("\u2212EEE", D3.Format("X").Invoke(-0xeee));
    }

    // it("format(\"#[width]x\") considers the prefix")
    [Fact]
    public void FormatWidthXConsidersThePrefix()
    {
        Assert.Equal("            deadbeef", D3.Format("20x").Invoke(0xdeadbeef));
        Assert.Equal("          0xdeadbeef", D3.Format("#20x").Invoke(0xdeadbeef));
        Assert.Equal("000000000000deadbeef", D3.Format("020x").Invoke(0xdeadbeef));
        Assert.Equal("0x0000000000deadbeef", D3.Format("#020x").Invoke(0xdeadbeef));
    }
}
