// Port of d3-format/test/arabicLocale-test.js
namespace D3Net.Tests;

public class FormatArabicLocaleTest
{
    // it("formatLocale() can format numbers using ar-001 locale")
    [Fact]
    public void FormatLocaleCanFormatNumbersUsingAr001Locale()
    {
        Assert.Equal("\u2212\u0661\u066c\u0662\u0663\u0664\u066b\u0665\u0666", FormatTestHelpers.Locale("ar-001").Format("$,.2f").Invoke(-1234.56));
    }

    // it("formatLocale() can format numbers using ar-AE locale")
    [Fact]
    public void FormatLocaleCanFormatNumbersUsingArAELocale()
    {
        Assert.Equal("\u0661\u066c\u0662\u0663\u0664\u066b\u0665\u0666 \u062f.\u0625.", FormatTestHelpers.Locale("ar-AE").Format("$,.2f").Invoke(1234.56));
    }

    // it("formatLocale() can format numbers using ar-BH locale")
    [Fact]
    public void FormatLocaleCanFormatNumbersUsingArBHLocale()
    {
        Assert.Equal("\u0661\u066c\u0662\u0663\u0664\u066b\u0665\u0666 \u062f.\u0628.", FormatTestHelpers.Locale("ar-BH").Format("$,.2f").Invoke(1234.56));
    }

    // it("formatLocale() can format numbers using ar-DJ locale")
    [Fact]
    public void FormatLocaleCanFormatNumbersUsingArDJLocale()
    {
        Assert.Equal("\u200fFdj \u0661\u066c\u0662\u0663\u0664\u066b\u0665\u0666", FormatTestHelpers.Locale("ar-DJ").Format("$,.2f").Invoke(1234.56));
    }

    // it("formatLocale() can format numbers using ar-DZ locale")
    [Fact]
    public void FormatLocaleCanFormatNumbersUsingArDZLocale()
    {
        Assert.Equal("\u062f.\u062c. 1.234,56", FormatTestHelpers.Locale("ar-DZ").Format("$,.2f").Invoke(1234.56));
    }

    // it("formatLocale() can format numbers using ar-EG locale")
    [Fact]
    public void FormatLocaleCanFormatNumbersUsingArEGLocale()
    {
        Assert.Equal("\u0661\u066c\u0662\u0663\u0664\u066b\u0665\u0666 \u062c.\u0645.", FormatTestHelpers.Locale("ar-EG").Format("$,.2f").Invoke(1234.56));
    }

    // it("formatLocale() can format numbers using ar-EH locale")
    [Fact]
    public void FormatLocaleCanFormatNumbersUsingArEHLocale()
    {
        Assert.Equal("\u062f.\u0645. 1,234.56", FormatTestHelpers.Locale("ar-EH").Format("$,.2f").Invoke(1234.56));
    }

    // it("formatLocale() can format numbers using ar-ER locale")
    [Fact]
    public void FormatLocaleCanFormatNumbersUsingArERLocale()
    {
        Assert.Equal("Nfk \u0661\u066c\u0662\u0663\u0664\u066b\u0665\u0666", FormatTestHelpers.Locale("ar-ER").Format("$,.2f").Invoke(1234.56));
    }

    // it("formatLocale() can format numbers using ar-IL locale")
    [Fact]
    public void FormatLocaleCanFormatNumbersUsingArILLocale()
    {
        Assert.Equal("\u20aa \u0661\u066c\u0662\u0663\u0664\u066b\u0665\u0666", FormatTestHelpers.Locale("ar-IL").Format("$,.2f").Invoke(1234.56));
    }

    // it("formatLocale() can format numbers using ar-IQ locale")
    [Fact]
    public void FormatLocaleCanFormatNumbersUsingArIQLocale()
    {
        Assert.Equal("\u0661\u066c\u0662\u0663\u0664\u066b\u0665\u0666 \u062f.\u0639.", FormatTestHelpers.Locale("ar-IQ").Format("$,.2f").Invoke(1234.56));
    }

    // it("formatLocale() can format numbers using ar-JO locale")
    [Fact]
    public void FormatLocaleCanFormatNumbersUsingArJOLocale()
    {
        Assert.Equal("\u0661\u066c\u0662\u0663\u0664\u066b\u0665\u0666 \u062f.\u0623.", FormatTestHelpers.Locale("ar-JO").Format("$,.2f").Invoke(1234.56));
    }

    // it("formatLocale() can format numbers using ar-KM locale")
    [Fact]
    public void FormatLocaleCanFormatNumbersUsingArKMLocale()
    {
        Assert.Equal("\u0661\u066c\u0662\u0663\u0664\u066b\u0665\u0666 \u0641.\u062c.\u0642.", FormatTestHelpers.Locale("ar-KM").Format("$,.2f").Invoke(1234.56));
    }

    // it("formatLocale() can format numbers using ar-KW locale")
    [Fact]
    public void FormatLocaleCanFormatNumbersUsingArKWLocale()
    {
        Assert.Equal("\u0661\u066c\u0662\u0663\u0664\u066b\u0665\u0666 \u062f.\u0643.", FormatTestHelpers.Locale("ar-KW").Format("$,.2f").Invoke(1234.56));
    }

    // it("formatLocale() can format numbers using ar-LB locale")
    [Fact]
    public void FormatLocaleCanFormatNumbersUsingArLBLocale()
    {
        Assert.Equal("\u0661\u066c\u0662\u0663\u0664\u066b\u0665\u0666 \u0644.\u0644.", FormatTestHelpers.Locale("ar-LB").Format("$,.2f").Invoke(1234.56));
    }

    // it("formatLocale() can format numbers using ar-MA locale")
    [Fact]
    public void FormatLocaleCanFormatNumbersUsingArMALocale()
    {
        Assert.Equal("\u062f.\u0645. 1.234,56", FormatTestHelpers.Locale("ar-MA").Format("$,.2f").Invoke(1234.56));
    }

    // it("formatLocale() can format numbers using ar-MR locale")
    [Fact]
    public void FormatLocaleCanFormatNumbersUsingArMRLocale()
    {
        Assert.Equal("\u0661\u066c\u0662\u0663\u0664\u066b\u0665\u0666 \u0623.\u0645.", FormatTestHelpers.Locale("ar-MR").Format("$,.2f").Invoke(1234.56));
    }

    // it("formatLocale() can format numbers using ar-OM locale")
    [Fact]
    public void FormatLocaleCanFormatNumbersUsingArOMLocale()
    {
        Assert.Equal("\u0661\u066c\u0662\u0663\u0664\u066b\u0665\u0666 \u0631.\u0639.", FormatTestHelpers.Locale("ar-OM").Format("$,.2f").Invoke(1234.56));
    }

    // it("formatLocale() can format numbers using ar-PS locale")
    [Fact]
    public void FormatLocaleCanFormatNumbersUsingArPSLocale()
    {
        Assert.Equal("\u20aa \u0661\u066c\u0662\u0663\u0664\u066b\u0665\u0666", FormatTestHelpers.Locale("ar-PS").Format("$,.2f").Invoke(1234.56));
    }

    // it("formatLocale() can format numbers using ar-QA locale")
    [Fact]
    public void FormatLocaleCanFormatNumbersUsingArQALocale()
    {
        Assert.Equal("\u0661\u066c\u0662\u0663\u0664\u066b\u0665\u0666 \u0631.\u0642.", FormatTestHelpers.Locale("ar-QA").Format("$,.2f").Invoke(1234.56));
    }

    // it("formatLocale() can format numbers using ar-SA locale")
    [Fact]
    public void FormatLocaleCanFormatNumbersUsingArSALocale()
    {
        Assert.Equal("\u0661\u066c\u0662\u0663\u0664\u066b\u0665\u0666 \u0631.\u0633.", FormatTestHelpers.Locale("ar-SA").Format("$,.2f").Invoke(1234.56));
    }

    // it("formatLocale() can format numbers using ar-SD locale")
    [Fact]
    public void FormatLocaleCanFormatNumbersUsingArSDLocale()
    {
        Assert.Equal("\u0661\u066c\u0662\u0663\u0664\u066b\u0665\u0666 \u062c.\u0633.", FormatTestHelpers.Locale("ar-SD").Format("$,.2f").Invoke(1234.56));
    }

    // it("formatLocale() can format numbers using ar-SO locale")
    [Fact]
    public void FormatLocaleCanFormatNumbersUsingArSOLocale()
    {
        Assert.Equal("\u200fS \u0661\u066c\u0662\u0663\u0664\u066b\u0665\u0666", FormatTestHelpers.Locale("ar-SO").Format("$,.2f").Invoke(1234.56));
    }

    // it("formatLocale() can format numbers using ar-SS locale")
    [Fact]
    public void FormatLocaleCanFormatNumbersUsingArSSLocale()
    {
        Assert.Equal("\u00a3 \u0661\u066c\u0662\u0663\u0664\u066b\u0665\u0666", FormatTestHelpers.Locale("ar-SS").Format("$,.2f").Invoke(1234.56));
    }

    // it("formatLocale() can format numbers using ar-SY locale")
    [Fact]
    public void FormatLocaleCanFormatNumbersUsingArSYLocale()
    {
        Assert.Equal("\u0661\u066c\u0662\u0663\u0664\u066b\u0665\u0666 \u0644.\u0633.", FormatTestHelpers.Locale("ar-SY").Format("$,.2f").Invoke(1234.56));
    }

    // it("formatLocale() can format numbers using ar-TD locale")
    [Fact]
    public void FormatLocaleCanFormatNumbersUsingArTDLocale()
    {
        Assert.Equal("\u200fFCFA \u0661\u066c\u0662\u0663\u0664\u066b\u0665\u0666", FormatTestHelpers.Locale("ar-TD").Format("$,.2f").Invoke(1234.56));
    }

    // it("formatLocale() can format numbers using ar-TN locale")
    [Fact]
    public void FormatLocaleCanFormatNumbersUsingArTNLocale()
    {
        Assert.Equal("\u062f.\u062a. 1.234,56", FormatTestHelpers.Locale("ar-TN").Format("$,.2f").Invoke(1234.56));
    }

    // it("formatLocale() can format numbers using ar-YE locale")
    [Fact]
    public void FormatLocaleCanFormatNumbersUsingArYELocale()
    {
        Assert.Equal("\u0661\u066c\u0662\u0663\u0664\u066b\u0665\u0666 \u0631.\u0649.", FormatTestHelpers.Locale("ar-YE").Format("$,.2f").Invoke(1234.56));
    }
}
