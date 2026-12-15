// Port of d3-format/test/format-type-s-test.js
namespace D3Net.Tests;

public class FormatTypeSTest
{
    // it("format(\"s\") outputs SI-prefix notation with default precision 6")
    [Fact]
    public void FormatSOutputsSIPrefixNotationWithDefaultPrecision6()
    {
        var f = D3.Format("s");
        Assert.Equal("0.00000", f.Invoke(0));
        Assert.Equal("1.00000", f.Invoke(1));
        Assert.Equal("10.0000", f.Invoke(10));
        Assert.Equal("100.000", f.Invoke(100));
        Assert.Equal("999.500", f.Invoke(999.5));
        Assert.Equal("999.500k", f.Invoke(999500));
        Assert.Equal("1.00000k", f.Invoke(1000));
        Assert.Equal("100.000", f.Invoke(100));
        Assert.Equal("1.40000k", f.Invoke(1400));
        Assert.Equal("1.50050k", f.Invoke(1500.5));
        Assert.Equal("10.0000\u00b5", f.Invoke(.00001));
        Assert.Equal("1.00000\u00b5", f.Invoke(.000001));
    }

    // it("format(\"s\") does not get confused by NaN, Infinity, etc.")
    [Fact]
    public void FormatSDoesNotGetConfusedByNaNInfinityEtc()
    {
        var f = D3.Format("s");
        Assert.Equal("999.500k", f.Invoke(999500));
        Assert.Equal("Infinity", f.Invoke(double.PositiveInfinity));
        Assert.Equal("NaN", f.Invoke(double.NaN));
    }

    // it("format(\"[.precision]s\") outputs SI-prefix notation with precision significant digits")
    [Fact]
    public void FormatPrecisionSOutputsSIPrefixNotationWithPrecisionSignificantDigits()
    {
        var f1 = D3.Format(".3s");
        Assert.Equal("0.00", f1.Invoke(0));
        Assert.Equal("1.00", f1.Invoke(1));
        Assert.Equal("10.0", f1.Invoke(10));
        Assert.Equal("100", f1.Invoke(100));
        Assert.Equal("1.00k", f1.Invoke(999.5));
        Assert.Equal("1.00M", f1.Invoke(999500));
        Assert.Equal("1.00k", f1.Invoke(1000));
        Assert.Equal("1.50k", f1.Invoke(1500.5));
        Assert.Equal("146M", f1.Invoke(145500000));
        Assert.Equal("146M", f1.Invoke(145999999.99999347));
        Assert.Equal("100Y", f1.Invoke(1e26));
        Assert.Equal("1.00\u00b5", f1.Invoke(.000001));
        Assert.Equal("10.0m", f1.Invoke(.009995));
        var f2 = D3.Format(".4s");
        Assert.Equal("999.5", f2.Invoke(999.5));
        Assert.Equal("999.5k", f2.Invoke(999500));
        Assert.Equal("9.995m", f2.Invoke(.009995));
    }

    // it("format(\"s\") formats numbers smaller than 1e-24 with yocto")
    [Fact]
    public void FormatSFormatsNumbersSmallerThan1e24WithYocto()
    {
        var f = D3.Format(".8s");
        Assert.Equal("0.0000013y", f.Invoke(1.29e-30)); // Note: rounded!
        Assert.Equal("0.0000129y", f.Invoke(1.29e-29));
        Assert.Equal("0.0001290y", f.Invoke(1.29e-28));
        Assert.Equal("0.0012900y", f.Invoke(1.29e-27));
        Assert.Equal("0.0129000y", f.Invoke(1.29e-26));
        Assert.Equal("0.1290000y", f.Invoke(1.29e-25));
        Assert.Equal("1.2900000y", f.Invoke(1.29e-24));
        Assert.Equal("12.900000y", f.Invoke(1.29e-23));
        Assert.Equal("129.00000y", f.Invoke(1.29e-22));
        Assert.Equal("1.2900000z", f.Invoke(1.29e-21));
        Assert.Equal("\u22120.0000013y", f.Invoke(-1.29e-30)); // Note: rounded!
        Assert.Equal("\u22120.0000129y", f.Invoke(-1.29e-29));
        Assert.Equal("\u22120.0001290y", f.Invoke(-1.29e-28));
        Assert.Equal("\u22120.0012900y", f.Invoke(-1.29e-27));
        Assert.Equal("\u22120.0129000y", f.Invoke(-1.29e-26));
        Assert.Equal("\u22120.1290000y", f.Invoke(-1.29e-25));
        Assert.Equal("\u22121.2900000y", f.Invoke(-1.29e-24));
        Assert.Equal("\u221212.900000y", f.Invoke(-1.29e-23));
        Assert.Equal("\u2212129.00000y", f.Invoke(-1.29e-22));
        Assert.Equal("\u22121.2900000z", f.Invoke(-1.29e-21));
    }

    // it("format(\"s\") formats numbers larger than 1e24 with yotta")
    [Fact]
    public void FormatSFormatsNumbersLargerThan1e24WithYotta()
    {
        var f = D3.Format(".8s");
        Assert.Equal("1.2300000Z", f.Invoke(1.23e+21));
        Assert.Equal("12.300000Z", f.Invoke(1.23e+22));
        Assert.Equal("123.00000Z", f.Invoke(1.23e+23));
        Assert.Equal("1.2300000Y", f.Invoke(1.23e+24));
        Assert.Equal("12.300000Y", f.Invoke(1.23e+25));
        Assert.Equal("123.00000Y", f.Invoke(1.23e+26));
        Assert.Equal("1230.0000Y", f.Invoke(1.23e+27));
        Assert.Equal("12300.000Y", f.Invoke(1.23e+28));
        Assert.Equal("123000.00Y", f.Invoke(1.23e+29));
        Assert.Equal("1230000.0Y", f.Invoke(1.23e+30));
        Assert.Equal("\u22121.2300000Z", f.Invoke(-1.23e+21));
        Assert.Equal("\u221212.300000Z", f.Invoke(-1.23e+22));
        Assert.Equal("\u2212123.00000Z", f.Invoke(-1.23e+23));
        Assert.Equal("\u22121.2300000Y", f.Invoke(-1.23e+24));
        Assert.Equal("\u221212.300000Y", f.Invoke(-1.23e+25));
        Assert.Equal("\u2212123.00000Y", f.Invoke(-1.23e+26));
        Assert.Equal("\u22121230.0000Y", f.Invoke(-1.23e+27));
        Assert.Equal("\u221212300.000Y", f.Invoke(-1.23e+28));
        Assert.Equal("\u2212123000.00Y", f.Invoke(-1.23e+29));
        Assert.Equal("\u22121230000.0Y", f.Invoke(-1.23e+30));
    }

    // it("format(\"$s\") outputs SI-prefix notation with a currency symbol")
    [Fact]
    public void FormatSOutputsSIPrefixNotationWithACurrencySymbol()
    {
        var f1 = D3.Format("$.2s");
        Assert.Equal("$0.0", f1.Invoke(0));
        Assert.Equal("$250k", f1.Invoke(2.5e5));
        Assert.Equal("\u2212$250M", f1.Invoke(-2.5e8));
        Assert.Equal("$250G", f1.Invoke(2.5e11));
        var f2 = D3.Format("$.3s");
        Assert.Equal("$0.00", f2.Invoke(0));
        Assert.Equal("$1.00", f2.Invoke(1));
        Assert.Equal("$10.0", f2.Invoke(10));
        Assert.Equal("$100", f2.Invoke(100));
        Assert.Equal("$1.00k", f2.Invoke(999.5));
        Assert.Equal("$1.00M", f2.Invoke(999500));
        Assert.Equal("$1.00k", f2.Invoke(1000));
        Assert.Equal("$1.50k", f2.Invoke(1500.5));
        Assert.Equal("$146M", f2.Invoke(145500000));
        Assert.Equal("$146M", f2.Invoke(145999999.9999347));
        Assert.Equal("$100Y", f2.Invoke(1e26));
        Assert.Equal("$1.00\u00b5", f2.Invoke(.000001));
        Assert.Equal("$10.0m", f2.Invoke(.009995));
        var f3 = D3.Format("$.4s");
        Assert.Equal("$999.5", f3.Invoke(999.5));
        Assert.Equal("$999.5k", f3.Invoke(999500));
        Assert.Equal("$9.995m", f3.Invoke(.009995));
    }

    // it("format(\"s\") SI-prefix notation precision is consistent for small and large numbers")
    [Fact]
    public void FormatSSIPrefixNotationPrecisionIsConsistentForSmallAndLargeNumbers()
    {
        var f1 = D3.Format(".0s");
        Assert.Equal("10\u00b5", f1.Invoke(1e-5));
        Assert.Equal("100\u00b5", f1.Invoke(1e-4));
        Assert.Equal("1m", f1.Invoke(1e-3));
        Assert.Equal("10m", f1.Invoke(1e-2));
        Assert.Equal("100m", f1.Invoke(1e-1));
        Assert.Equal("1", f1.Invoke(1e+0));
        Assert.Equal("10", f1.Invoke(1e+1));
        Assert.Equal("100", f1.Invoke(1e+2));
        Assert.Equal("1k", f1.Invoke(1e+3));
        Assert.Equal("10k", f1.Invoke(1e+4));
        Assert.Equal("100k", f1.Invoke(1e+5));
        var f2 = D3.Format(".4s");
        Assert.Equal("10.00\u00b5", f2.Invoke(1e-5));
        Assert.Equal("100.0\u00b5", f2.Invoke(1e-4));
        Assert.Equal("1.000m", f2.Invoke(1e-3));
        Assert.Equal("10.00m", f2.Invoke(1e-2));
        Assert.Equal("100.0m", f2.Invoke(1e-1));
        Assert.Equal("1.000", f2.Invoke(1e+0));
        Assert.Equal("10.00", f2.Invoke(1e+1));
        Assert.Equal("100.0", f2.Invoke(1e+2));
        Assert.Equal("1.000k", f2.Invoke(1e+3));
        Assert.Equal("10.00k", f2.Invoke(1e+4));
        Assert.Equal("100.0k", f2.Invoke(1e+5));
    }

    // it("format(\"0[width],s\") will group thousands due to zero fill")
    [Fact]
    public void Format0WidthSWillGroupThousandsDueToZeroFill()
    {
        var f = D3.Format("020,s");
        Assert.Equal("000,000,000,042.0000", f.Invoke(42));
        Assert.Equal("00,000,000,042.0000T", f.Invoke(42e12));
    }

    // it("format(\",s\") will group thousands for very large numbers")
    [Fact]
    public void FormatSWillGroupThousandsForVeryLargeNumbers()
    {
        var f = D3.Format(",s");
        Assert.Equal("42,000,000Y", f.Invoke(42e30));
    }
}
