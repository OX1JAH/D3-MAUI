// Port of d3-format/test/format-type-d-test.js
namespace D3Net.Tests;

public class FormatTypeDTest
{
    // it("format(\"d\") can zero fill")
    [Fact]
    public void FormatDCanZeroFill()
    {
        var f = D3.Format("08d");
        Assert.Equal("00000000", f.Invoke(0));
        Assert.Equal("00000042", f.Invoke(42));
        Assert.Equal("42000000", f.Invoke(42000000));
        Assert.Equal("420000000", f.Invoke(420000000));
        Assert.Equal("\u22120000004", f.Invoke(-4));
        Assert.Equal("\u22120000042", f.Invoke(-42));
        Assert.Equal("\u22124200000", f.Invoke(-4200000));
        Assert.Equal("\u221242000000", f.Invoke(-42000000));
    }

    // it("format(\"d\") can space fill")
    [Fact]
    public void FormatDCanSpaceFill()
    {
        var f = D3.Format("8d");
        Assert.Equal("       0", f.Invoke(0));
        Assert.Equal("      42", f.Invoke(42));
        Assert.Equal("42000000", f.Invoke(42000000));
        Assert.Equal("420000000", f.Invoke(420000000));
        Assert.Equal("      \u22124", f.Invoke(-4));
        Assert.Equal("     \u221242", f.Invoke(-42));
        Assert.Equal("\u22124200000", f.Invoke(-4200000));
        Assert.Equal("\u221242000000", f.Invoke(-42000000));
    }

    // it("format(\"d\") can underscore fill")
    [Fact]
    public void FormatDCanUnderscoreFill()
    {
        var f = D3.Format("_>8d");
        Assert.Equal("_______0", f.Invoke(0));
        Assert.Equal("______42", f.Invoke(42));
        Assert.Equal("42000000", f.Invoke(42000000));
        Assert.Equal("420000000", f.Invoke(420000000));
        Assert.Equal("______\u22124", f.Invoke(-4));
        Assert.Equal("_____\u221242", f.Invoke(-42));
        Assert.Equal("\u22124200000", f.Invoke(-4200000));
        Assert.Equal("\u221242000000", f.Invoke(-42000000));
    }

    // it("format(\"d\") can zero fill with sign and group")
    [Fact]
    public void FormatDCanZeroFillWithSignAndGroup()
    {
        var f = D3.Format("+08,d");
        Assert.Equal("+0,000,000", f.Invoke(0));
        Assert.Equal("+0,000,042", f.Invoke(42));
        Assert.Equal("+42,000,000", f.Invoke(42000000));
        Assert.Equal("+420,000,000", f.Invoke(420000000));
        Assert.Equal("\u22120,000,004", f.Invoke(-4));
        Assert.Equal("\u22120,000,042", f.Invoke(-42));
        Assert.Equal("\u22124,200,000", f.Invoke(-4200000));
        Assert.Equal("\u221242,000,000", f.Invoke(-42000000));
    }

    // it("format(\"d\") always uses zero precision")
    [Fact]
    public void FormatDAlwaysUsesZeroPrecision()
    {
        var f = D3.Format(".2d");
        Assert.Equal("0", f.Invoke(0));
        Assert.Equal("42", f.Invoke(42));
        Assert.Equal("\u22124", f.Invoke(-4.2));
    }

    // it("format(\"d\") rounds non-integers")
    [Fact]
    public void FormatDRoundsNonIntegers()
    {
        var f = D3.Format("d");
        Assert.Equal("4", f.Invoke(4.2));
    }

    // it("format(\",d\") can group thousands")
    [Fact]
    public void FormatDCanGroupThousands()
    {
        var f = D3.Format(",d");
        Assert.Equal("0", f.Invoke(0));
        Assert.Equal("42", f.Invoke(42));
        Assert.Equal("42,000,000", f.Invoke(42000000));
        Assert.Equal("420,000,000", f.Invoke(420000000));
        Assert.Equal("\u22124", f.Invoke(-4));
        Assert.Equal("\u221242", f.Invoke(-42));
        Assert.Equal("\u22124,200,000", f.Invoke(-4200000));
        Assert.Equal("\u221242,000,000", f.Invoke(-42000000));
        Assert.Equal("1,000,000,000,000,000,000,000", f.Invoke(1e21));
        Assert.Equal("1,300,000,000,000,000,000,000,000,000", f.Invoke(1.3e27));
        Assert.Equal("130,000,000,000,000,000,000,000,000,000,000,000,000,000,000,000,000,000,000,000,000,000,000,000,000,000,000,000,000,000,000,000,000,000,000,000", f.Invoke(1.3e107));
    }

    // it("format(\"0,d\") can group thousands and zero fill")
    [Fact]
    public void Format0DCanGroupThousandsAndZeroFill()
    {
        Assert.Equal("0", D3.Format("01,d").Invoke(0));
        Assert.Equal("0", D3.Format("01,d").Invoke(0));
        Assert.Equal("00", D3.Format("02,d").Invoke(0));
        Assert.Equal("000", D3.Format("03,d").Invoke(0));
        Assert.Equal("0,000", D3.Format("04,d").Invoke(0));
        Assert.Equal("0,000", D3.Format("05,d").Invoke(0));
        Assert.Equal("00,000", D3.Format("06,d").Invoke(0));
        Assert.Equal("0,000,000", D3.Format("08,d").Invoke(0));
        Assert.Equal("0,000,000,000", D3.Format("013,d").Invoke(0));
        Assert.Equal("0,000,000,000,000,000", D3.Format("021,d").Invoke(0));
        Assert.Equal("\u22120,042,000,000", D3.Format("013,d").Invoke(-42000000));
        Assert.Equal("1,000,000,000,000,000,000,000", D3.Format("012,d").Invoke(1e21));
        Assert.Equal("1,000,000,000,000,000,000,000", D3.Format("013,d").Invoke(1e21));
        Assert.Equal("1,000,000,000,000,000,000,000", D3.Format("014,d").Invoke(1e21));
        Assert.Equal("1,000,000,000,000,000,000,000", D3.Format("015,d").Invoke(1e21));
    }

    // it("format(\"0,d\") can group thousands and zero fill with overflow")
    [Fact]
    public void Format0DCanGroupThousandsAndZeroFillWithOverflow()
    {
        Assert.Equal("1", D3.Format("01,d").Invoke(1));
        Assert.Equal("1", D3.Format("01,d").Invoke(1));
        Assert.Equal("12", D3.Format("02,d").Invoke(12));
        Assert.Equal("123", D3.Format("03,d").Invoke(123));
        Assert.Equal("12,345", D3.Format("05,d").Invoke(12345));
        Assert.Equal("12,345,678", D3.Format("08,d").Invoke(12345678));
        Assert.Equal("1,234,567,890,123", D3.Format("013,d").Invoke(1234567890123));
    }

    // it("format(\",d\") can group thousands and space fill")
    [Fact]
    public void FormatDCanGroupThousandsAndSpaceFill()
    {
        Assert.Equal("0", D3.Format("1,d").Invoke(0));
        Assert.Equal("0", D3.Format("1,d").Invoke(0));
        Assert.Equal(" 0", D3.Format("2,d").Invoke(0));
        Assert.Equal("  0", D3.Format("3,d").Invoke(0));
        Assert.Equal("    0", D3.Format("5,d").Invoke(0));
        Assert.Equal("       0", D3.Format("8,d").Invoke(0));
        Assert.Equal("            0", D3.Format("13,d").Invoke(0));
        Assert.Equal("                    0", D3.Format("21,d").Invoke(0));
    }

    // it("format(\",d\") can group thousands and space fill with overflow")
    [Fact]
    public void FormatDCanGroupThousandsAndSpaceFillWithOverflow()
    {
        Assert.Equal("1", D3.Format("1,d").Invoke(1));
        Assert.Equal("1", D3.Format("1,d").Invoke(1));
        Assert.Equal("12", D3.Format("2,d").Invoke(12));
        Assert.Equal("123", D3.Format("3,d").Invoke(123));
        Assert.Equal("12,345", D3.Format("5,d").Invoke(12345));
        Assert.Equal("12,345,678", D3.Format("8,d").Invoke(12345678));
        Assert.Equal("1,234,567,890,123", D3.Format("13,d").Invoke(1234567890123));
    }

    // it("format(\"<d\") align left")
    [Fact]
    public void FormatDAlignLeft()
    {
        Assert.Equal("0", D3.Format("<1,d").Invoke(0));
        Assert.Equal("0", D3.Format("<1,d").Invoke(0));
        Assert.Equal("0 ", D3.Format("<2,d").Invoke(0));
        Assert.Equal("0  ", D3.Format("<3,d").Invoke(0));
        Assert.Equal("0    ", D3.Format("<5,d").Invoke(0));
        Assert.Equal("0       ", D3.Format("<8,d").Invoke(0));
        Assert.Equal("0            ", D3.Format("<13,d").Invoke(0));
        Assert.Equal("0                    ", D3.Format("<21,d").Invoke(0));
    }

    // it("format(\">d\") align right")
    [Fact]
    public void FormatDAlignRight()
    {
        Assert.Equal("0", D3.Format(">1,d").Invoke(0));
        Assert.Equal("0", D3.Format(">1,d").Invoke(0));
        Assert.Equal(" 0", D3.Format(">2,d").Invoke(0));
        Assert.Equal("  0", D3.Format(">3,d").Invoke(0));
        Assert.Equal("    0", D3.Format(">5,d").Invoke(0));
        Assert.Equal("       0", D3.Format(">8,d").Invoke(0));
        Assert.Equal("            0", D3.Format(">13,d").Invoke(0));
        Assert.Equal("                    0", D3.Format(">21,d").Invoke(0));
        Assert.Equal("                1,000", D3.Format(">21,d").Invoke(1000));
        Assert.Equal("1,000,000,000,000,000,000,000", D3.Format(">21,d").Invoke(1e21));
    }

    // it("format(\"^d\") align center")
    [Fact]
    public void FormatDAlignCenter()
    {
        Assert.Equal("0", D3.Format("^1,d").Invoke(0));
        Assert.Equal("0", D3.Format("^1,d").Invoke(0));
        Assert.Equal("0 ", D3.Format("^2,d").Invoke(0));
        Assert.Equal(" 0 ", D3.Format("^3,d").Invoke(0));
        Assert.Equal("  0  ", D3.Format("^5,d").Invoke(0));
        Assert.Equal("   0    ", D3.Format("^8,d").Invoke(0));
        Assert.Equal("      0      ", D3.Format("^13,d").Invoke(0));
        Assert.Equal("          0          ", D3.Format("^21,d").Invoke(0));
        Assert.Equal("        1,000        ", D3.Format("^21,d").Invoke(1000));
        Assert.Equal("1,000,000,000,000,000,000,000", D3.Format("^21,d").Invoke(1e21));
    }

    // it("format(\"=+,d\") pad after sign")
    [Fact]
    public void FormatDPadAfterSign()
    {
        Assert.Equal("+0", D3.Format("=+1,d").Invoke(0));
        Assert.Equal("+0", D3.Format("=+1,d").Invoke(0));
        Assert.Equal("+0", D3.Format("=+2,d").Invoke(0));
        Assert.Equal("+ 0", D3.Format("=+3,d").Invoke(0));
        Assert.Equal("+   0", D3.Format("=+5,d").Invoke(0));
        Assert.Equal("+      0", D3.Format("=+8,d").Invoke(0));
        Assert.Equal("+           0", D3.Format("=+13,d").Invoke(0));
        Assert.Equal("+                   0", D3.Format("=+21,d").Invoke(0));
        Assert.Equal("+1,000,000,000,000,000,000,000", D3.Format("=+21,d").Invoke(1e21));
    }

    // it("format(\"=+$,d\") pad after sign with currency")
    [Fact]
    public void FormatDPadAfterSignWithCurrency()
    {
        Assert.Equal("+$0", D3.Format("=+$1,d").Invoke(0));
        Assert.Equal("+$0", D3.Format("=+$1,d").Invoke(0));
        Assert.Equal("+$0", D3.Format("=+$2,d").Invoke(0));
        Assert.Equal("+$0", D3.Format("=+$3,d").Invoke(0));
        Assert.Equal("+$  0", D3.Format("=+$5,d").Invoke(0));
        Assert.Equal("+$     0", D3.Format("=+$8,d").Invoke(0));
        Assert.Equal("+$          0", D3.Format("=+$13,d").Invoke(0));
        Assert.Equal("+$                  0", D3.Format("=+$21,d").Invoke(0));
        Assert.Equal("+$1,000,000,000,000,000,000,000", D3.Format("=+$21,d").Invoke(1e21));
    }

    // it("format(\" ,d\") a space can denote positive numbers")
    [Fact]
    public void FormatDASpaceCanDenotePositiveNumbers()
    {
        Assert.Equal("\u22121", D3.Format(" 1,d").Invoke(-1));
        Assert.Equal(" 0", D3.Format(" 1,d").Invoke(0));
        Assert.Equal(" 0", D3.Format(" 2,d").Invoke(0));
        Assert.Equal("  0", D3.Format(" 3,d").Invoke(0));
        Assert.Equal("    0", D3.Format(" 5,d").Invoke(0));
        Assert.Equal("       0", D3.Format(" 8,d").Invoke(0));
        Assert.Equal("            0", D3.Format(" 13,d").Invoke(0));
        Assert.Equal("                    0", D3.Format(" 21,d").Invoke(0));
        Assert.Equal(" 1,000,000,000,000,000,000,000", D3.Format(" 21,d").Invoke(1e21));
    }

    // it("format(\"-,d\") explicitly only use a sign for negative numbers")
    [Fact]
    public void FormatDExplicitlyOnlyUseASignForNegativeNumbers()
    {
        Assert.Equal("\u22121", D3.Format("-1,d").Invoke(-1));
        Assert.Equal("0", D3.Format("-1,d").Invoke(0));
        Assert.Equal(" 0", D3.Format("-2,d").Invoke(0));
        Assert.Equal("  0", D3.Format("-3,d").Invoke(0));
        Assert.Equal("    0", D3.Format("-5,d").Invoke(0));
        Assert.Equal("       0", D3.Format("-8,d").Invoke(0));
        Assert.Equal("            0", D3.Format("-13,d").Invoke(0));
        Assert.Equal("                    0", D3.Format("-21,d").Invoke(0));
    }

    // it("format(\"d\") can format negative zero as zero")
    [Fact]
    public void FormatDCanFormatNegativeZeroAsZero()
    {
        Assert.Equal("0", D3.Format("1d").Invoke(-0.0));
        Assert.Equal("0", D3.Format("1d").Invoke(-1e-12));
    }
}
