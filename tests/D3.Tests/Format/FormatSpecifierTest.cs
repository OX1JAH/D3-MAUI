// Port of d3-format/test/formatSpecifier-test.js
namespace D3Net.Tests;

public class FormatSpecifierTest
{
    // it("formatSpecifier(specifier) throws an error for invalid formats")
    [Fact]
    public void FormatSpecifierSpecifierThrowsAnErrorForInvalidFormats()
    {
        FormatAsserts.Throws("invalid format: foo", () => D3.FormatSpecifier("foo"));
        FormatAsserts.Throws("invalid format: .-2s", () => D3.FormatSpecifier(".-2s"));
        FormatAsserts.Throws("invalid format: .f", () => D3.FormatSpecifier(".f"));
    }

    // it("formatSpecifier(specifier) returns an instanceof formatSpecifier")
    [Fact]
    public void FormatSpecifierSpecifierReturnsAnInstanceofFormatSpecifier()
    {
        var s = D3.FormatSpecifier("");
        Assert.IsType<FormatSpecifier>(s);
    }

    // it("formatSpecifier(\"\") has the expected defaults")
    [Fact]
    public void FormatSpecifierHasTheExpectedDefaults()
    {
        var s = D3.FormatSpecifier("");
        Assert.Equal(" ", s.Fill);
        Assert.Equal(">", s.Align);
        Assert.Equal("-", s.Sign);
        Assert.Equal("", s.Symbol);
        Assert.False(s.Zero);
        Assert.Null(s.Width);
        Assert.False(s.Comma);
        Assert.Null(s.Precision);
        Assert.False(s.Trim);
        Assert.Equal("", s.Type);
    }

    // it("formatSpecifier(specifier) preserves unknown types")
    [Fact]
    public void FormatSpecifierSpecifierPreservesUnknownTypes()
    {
        var s = D3.FormatSpecifier("q");
        Assert.False(s.Trim);
        Assert.Equal("q", s.Type);
    }

    // it("formatSpecifier(specifier) preserves shorthand")
    [Fact]
    public void FormatSpecifierSpecifierPreservesShorthand()
    {
        var s = D3.FormatSpecifier("");
        Assert.False(s.Trim);
        Assert.Equal("", s.Type);
    }

    // it("formatSpecifier(specifier).toString() reflects current field values")
    [Fact]
    public void FormatSpecifierSpecifierToStringReflectsCurrentFieldValues()
    {
        var s = D3.FormatSpecifier("");
        s.Fill = "_";
        Assert.Equal("_>-", s.ToString());
        s.Align = "^";
        Assert.Equal("_^-", s.ToString());
        s.Sign = "+";
        Assert.Equal("_^+", s.ToString());
        s.Symbol = "$";
        Assert.Equal("_^+$", s.ToString());
        s.Zero = true;
        Assert.Equal("_^+$0", s.ToString());
        s.Width = 12;
        Assert.Equal("_^+$012", s.ToString());
        s.Comma = true;
        Assert.Equal("_^+$012,", s.ToString());
        s.Precision = 2;
        Assert.Equal("_^+$012,.2", s.ToString());
        s.Type = "f";
        Assert.Equal("_^+$012,.2f", s.ToString());
        s.Trim = true;
        Assert.Equal("_^+$012,.2~f", s.ToString());
        Assert.Equal("+$0,000,000,042", D3.Format(s).Invoke(42));
    }

    // it("formatSpecifier(specifier).toString() clamps precision to zero")
    [Fact]
    public void FormatSpecifierSpecifierToStringClampsPrecisionToZero()
    {
        var s = D3.FormatSpecifier("");
        s.Precision = -1;
        Assert.Equal(" >-.0", s.ToString());
    }

    // it("formatSpecifier(specifier).toString() clamps width to one")
    [Fact]
    public void FormatSpecifierSpecifierToStringClampsWidthToOne()
    {
        var s = D3.FormatSpecifier("");
        s.Width = -1;
        Assert.Equal(" >-1", s.ToString());
    }

    // it("new FormatSpecifier(new FormatSpecifierOptions()) has the expected defaults")
    [Fact]
    public void NewFormatSpecifierHasTheExpectedDefaults()
    {
        var s = new FormatSpecifier(new FormatSpecifierOptions());
        Assert.Equal(" ", s.Fill);
        Assert.Equal(">", s.Align);
        Assert.Equal("-", s.Sign);
        Assert.Equal("", s.Symbol);
        Assert.False(s.Zero);
        Assert.Null(s.Width);
        Assert.False(s.Comma);
        Assert.Null(s.Precision);
        Assert.False(s.Trim);
        Assert.Equal("", s.Type);
    }

    // it("new FormatSpecifier({\u2026}) coerces all inputs to the expected types")
    [Fact]
    public void NewFormatSpecifierCoercesAllInputsToTheExpectedTypes()
    {
        var s = new FormatSpecifier(new FormatSpecifierOptions
        {
            Fill = 1,
            Align = 2,
            Sign = 3,
            Symbol = 4,
            Zero = 5,
            Width = 6,
            Comma = 7,
            Precision = 8,
            Trim = 9,
            Type = 10,
        });
        Assert.Equal("1", s.Fill);
        Assert.Equal("2", s.Align);
        Assert.Equal("3", s.Sign);
        Assert.Equal("4", s.Symbol);
        Assert.True(s.Zero);
        Assert.Equal(6, s.Width);
        Assert.True(s.Comma);
        Assert.Equal(8, s.Precision);
        Assert.True(s.Trim);
        Assert.Equal("10", s.Type);
    }
}
