// Port of d3-time-format/test/parse-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeFormatParseTest
{
    // it("parse(string) coerces the specified string to a string")
    [Fact]
    public void Parse_String_Coerces_The_Specified_String_To_A_String()
    {
        var p = D3.TimeParse("%c");
        Assert.Equal(Local(1990, 0, 1), p.Invoke(new JsToStringObject("1/1/1990, 12:00:00 AM").ToString()));
        Assert.Equal(Local(1990, 0, 2), p.Invoke(new JsToStringObject("1/2/1990, 12:00:00 AM").ToString()));
        Assert.Equal(Local(1990, 0, 3), p.Invoke(new JsToStringObject("1/3/1990, 12:00:00 AM").ToString()));
        Assert.Equal(Local(1990, 0, 4), p.Invoke(new JsToStringObject("1/4/1990, 12:00:00 AM").ToString()));
        Assert.Equal(Local(1990, 0, 5), p.Invoke(new JsToStringObject("1/5/1990, 12:00:00 AM").ToString()));
        Assert.Equal(Local(1990, 0, 6), p.Invoke(new JsToStringObject("1/6/1990, 12:00:00 AM").ToString()));
        Assert.Equal(Local(1990, 0, 7), p.Invoke(new JsToStringObject("1/7/1990, 12:00:00 AM").ToString()));
    }

    // it("timeParse(specifier) coerces the specified specifier to a string")
    [Fact]
    public void TimeParse_Specifier_Coerces_The_Specified_Specifier_To_A_String()
    {
        var p = D3.TimeParse(new JsToStringObject("%c").ToString());
        Assert.Equal(Local(1990, 0, 1), p.Invoke("1/1/1990, 12:00:00 AM"));
    }

    // it("timeParse(\"%a %m/%d/%Y\")(date) parses abbreviated weekday and date")
    [Fact]
    public void TimeParse_A_M_D_YUpper_Date_Parses_Abbreviated_Weekday_And_Date()
    {
        var p = D3.TimeParse("%a %m/%d/%Y");
        Assert.Equal(Local(1990, 0, 1), p.Invoke("Sun 01/01/1990"));
        Assert.Equal(Local(1991, 1, 3), p.Invoke("Wed 02/03/1991"));
        Assert.Null(p.Invoke("XXX 03/10/2010"));
    }

    // it("timeParse(\"%A %m/%d/%Y\")(date) parses weekday and date")
    [Fact]
    public void TimeParse_AUpper_M_D_YUpper_Date_Parses_Weekday_And_Date()
    {
        var p = D3.TimeParse("%A %m/%d/%Y");
        Assert.Equal(Local(1990, 0, 1), p.Invoke("Sunday 01/01/1990"));
        Assert.Equal(Local(1991, 1, 3), p.Invoke("Wednesday 02/03/1991"));
        Assert.Null(p.Invoke("Caturday 03/10/2010"));
    }

    // it("timeParse(\"%U %Y\")(date) parses week number (Sunday) and year")
    [Fact]
    public void TimeParse_UUpper_YUpper_Date_Parses_Week_Number_Sunday_And_Year()
    {
        var p = D3.TimeParse("%U %Y");
        Assert.Equal(Local(1989, 11, 31), p.Invoke("00 1990"));
        Assert.Equal(Local(1991,  1,  3), p.Invoke("05 1991"));
        Assert.Equal(Local(1995,  0,  1), p.Invoke("01 1995"));
    }

    // it("timeParse(\"%a %U %Y\")(date) parses abbreviated weekday, week number (Sunday) and year")
    [Fact]
    public void TimeParse_A_UUpper_YUpper_Date_Parses_Abbreviated_Weekday_Week_Number_Sunday_And_Year()
    {
        var p = D3.TimeParse("%a %U %Y");
        Assert.Equal(Local(1990, 0, 1), p.Invoke("Mon 00 1990"));
        Assert.Equal(Local(1991, 1, 3), p.Invoke("Sun 05 1991"));
        Assert.Equal(Local(1995, 0, 1), p.Invoke("Sun 01 1995"));
        Assert.Null(p.Invoke("XXX 03 2010"));
    }

    // it("timeParse(\"%A %U %Y\")(date) parses weekday, week number (Sunday) and year")
    [Fact]
    public void TimeParse_AUpper_UUpper_YUpper_Date_Parses_Weekday_Week_Number_Sunday_And_Year()
    {
        var p = D3.TimeParse("%A %U %Y");
        Assert.Equal(Local(1990, 0, 1), p.Invoke("Monday 00 1990"));
        Assert.Equal(Local(1991, 1, 3), p.Invoke("Sunday 05 1991"));
        Assert.Equal(Local(1995, 0, 1), p.Invoke("Sunday 01 1995"));
        Assert.Null(p.Invoke("Caturday 03 2010"));
    }

    // it("timeParse(\"%w %U %Y\")(date) parses numeric weekday (Sunday), week number (Sunday) and year")
    [Fact]
    public void TimeParse_W_UUpper_YUpper_Date_Parses_Numeric_Weekday_Sunday_Week_Number_Sunday_And_Year()
    {
        var p = D3.TimeParse("%w %U %Y");
        Assert.Equal(Local(1990, 0, 1), p.Invoke("1 00 1990"));
        Assert.Equal(Local(1991, 1, 3), p.Invoke("0 05 1991"));
        Assert.Equal(Local(1995, 0, 1), p.Invoke("0 01 1995"));
        Assert.Null(p.Invoke("X 03 2010"));
    }

    // it("timeParse(\"%w %V %G\")(date) parses numeric weekday, week number (ISO) and corresponding year")
    [Fact]
    public void TimeParse_W_VUpper_GUpper_Date_Parses_Numeric_Weekday_Week_Number_ISO_And_Corresponding_Year()
    {
        var p = D3.TimeParse("%w %V %G");
        Assert.Equal(Local(1990,  0,  1), p.Invoke("1 01 1990"));
        Assert.Equal(Local(1991,  1,  3), p.Invoke("0 05 1991"));
        Assert.Equal(Local(1992, 11, 31), p.Invoke("4 53 1992"));
        Assert.Equal(Local(1995,  0,  1), p.Invoke("0 52 1994"));
        Assert.Equal(Local(1995,  0,  8), p.Invoke("0 01 1995"));
        Assert.Equal(Local(2018,  0,  1), p.Invoke("1 01 2018"));
        Assert.Equal(Local(2018,  11,  31), p.Invoke("1 01 2019"));
    }

    // it("timeParse(\"%w %V %g\")(date) parses numeric weekday, week number (ISO) and corresponding two-digits year")
    [Fact]
    public void TimeParse_W_VUpper_G_Date_Parses_Numeric_Weekday_Week_Number_ISO_And_Corresponding_Two_Digits_Year()
    {
        var p = D3.TimeParse("%w %V %g");
        Assert.Equal(Local(1990,  0,  1), p.Invoke("1 01 90"));
        Assert.Equal(Local(1991,  1,  3), p.Invoke("0 05 91"));
        Assert.Equal(Local(1992, 11, 31), p.Invoke("4 53 92"));
        Assert.Equal(Local(1995,  0,  1), p.Invoke("0 52 94"));
        Assert.Equal(Local(1995,  0,  8), p.Invoke("0 01 95"));
        Assert.Equal(Local(2018,  0,  1), p.Invoke("1 01 18"));
        Assert.Equal(Local(2018, 11, 31), p.Invoke("1 01 19"));
    }

    // it("timeParse(\"%V %g\")(date) parses week number (ISO) and corresponding two-digits year")
    [Fact]
    public void TimeParse_VUpper_G_Date_Parses_Week_Number_ISO_And_Corresponding_Two_Digits_Year()
    {
        var p = D3.TimeParse("%V %g");
        Assert.Equal(Local(1990,  0,  1), p.Invoke("01 90"));
        Assert.Equal(Local(1991,  0, 28), p.Invoke("05 91"));
        Assert.Equal(Local(1992, 11, 28), p.Invoke("53 92"));
        Assert.Equal(Local(1994, 11, 26), p.Invoke("52 94"));
        Assert.Equal(Local(1995,  0,  2), p.Invoke("01 95"));
        Assert.Equal(Local(2018,  0,  1), p.Invoke("01 18"));
        Assert.Equal(Local(2018, 11, 31), p.Invoke("01 19"));
    }

    // it("timeParse(\"%u %U %Y\")(date) parses numeric weekday (Monday), week number (Monday) and year")
    [Fact]
    public void TimeParse_U_UUpper_YUpper_Date_Parses_Numeric_Weekday_Monday_Week_Number_Monday_And_Year()
    {
        var p = D3.TimeParse("%u %W %Y");
        Assert.Equal(Local(1989, 11, 25), p.Invoke("1 00 1990"));
        Assert.Equal(Local(1990, 0, 1), p.Invoke("1 01 1990"));
        Assert.Equal(Local(1991, 1, 4), p.Invoke("1 05 1991"));
        Assert.Equal(Local(1995, 0, 1), p.Invoke("7 00 1995"));
        Assert.Equal(Local(1995, 0, 2), p.Invoke("1 01 1995"));
        Assert.Null(p.Invoke("X 03 2010"));
    }

    // it("timeParse(\"%W %Y\")(date) parses week number (Monday) and year")
    [Fact]
    public void TimeParse_WUpper_YUpper_Date_Parses_Week_Number_Monday_And_Year()
    {
        var p = D3.TimeParse("%W %Y");
        Assert.Equal(Local(1990,  0,  1), p.Invoke("01 1990"));
        Assert.Equal(Local(1991,  0, 28), p.Invoke("04 1991"));
        Assert.Equal(Local(1994, 11, 26), p.Invoke("00 1995"));
    }

    // it("timeParse(\"%a %W %Y\")(date) parses abbreviated weekday, week number (Monday) and year")
    [Fact]
    public void TimeParse_A_WUpper_YUpper_Date_Parses_Abbreviated_Weekday_Week_Number_Monday_And_Year()
    {
        var p = D3.TimeParse("%a %W %Y");
        Assert.Equal(Local(1990, 0, 1), p.Invoke("Mon 01 1990"));
        Assert.Equal(Local(1991, 1, 3), p.Invoke("Sun 04 1991"));
        Assert.Equal(Local(1995, 0, 1), p.Invoke("Sun 00 1995"));
        Assert.Null(p.Invoke("XXX 03 2010"));
    }

    // it("timeParse(\"%A %W %Y\")(date) parses weekday, week number (Monday) and year")
    [Fact]
    public void TimeParse_AUpper_WUpper_YUpper_Date_Parses_Weekday_Week_Number_Monday_And_Year()
    {
        var p = D3.TimeParse("%A %W %Y");
        Assert.Equal(Local(1990, 0, 1), p.Invoke("Monday 01 1990"));
        Assert.Equal(Local(1991, 1, 3), p.Invoke("Sunday 04 1991"));
        Assert.Equal(Local(1995, 0, 1), p.Invoke("Sunday 00 1995"));
        Assert.Null(p.Invoke("Caturday 03 2010"));
    }

    // it("timeParse(\"%w %W %Y\")(date) parses numeric weekday (Sunday), week number (Monday) and year")
    [Fact]
    public void TimeParse_W_WUpper_YUpper_Date_Parses_Numeric_Weekday_Sunday_Week_Number_Monday_And_Year()
    {
        var p = D3.TimeParse("%w %W %Y");
        Assert.Equal(Local(1990, 0, 1), p.Invoke("1 01 1990"));
        Assert.Equal(Local(1991, 1, 3), p.Invoke("0 04 1991"));
        Assert.Equal(Local(1995, 0, 1), p.Invoke("0 00 1995"));
        Assert.Null(p.Invoke("X 03 2010"));
    }

    // it("timeParse(\"%u %W %Y\")(date) parses numeric weekday (Monday), week number (Monday) and year")
    [Fact]
    public void TimeParse_U_WUpper_YUpper_Date_Parses_Numeric_Weekday_Monday_Week_Number_Monday_And_Year()
    {
        var p = D3.TimeParse("%u %W %Y");
        Assert.Equal(Local(1990, 0, 1), p.Invoke("1 01 1990"));
        Assert.Equal(Local(1991, 1, 3), p.Invoke("7 04 1991"));
        Assert.Equal(Local(1995, 0, 1), p.Invoke("7 00 1995"));
        Assert.Null(p.Invoke("X 03 2010"));
    }

    // it("timeParse(\"%m/%d/%y\")(date) parses month, date and two-digit year")
    [Fact]
    public void TimeParse_M_D_Y_Date_Parses_Month_Date_And_Two_Digit_Year()
    {
        var p = D3.TimeParse("%m/%d/%y");
        Assert.Equal(Local(1969, 1, 3), p.Invoke("02/03/69"));
        Assert.Equal(Local(1990, 0, 1), p.Invoke("01/01/90"));
        Assert.Equal(Local(1991, 1, 3), p.Invoke("02/03/91"));
        Assert.Equal(Local(2068, 1, 3), p.Invoke("02/03/68"));
        Assert.Null(p.Invoke("03/10/2010"));
    }

    // it("timeParse(\"%x\")(date) parses locale date")
    [Fact]
    public void TimeParse_X_Date_Parses_Locale_Date()
    {
        var p = D3.TimeParse("%x");
        Assert.Equal(Local(1990, 0, 1), p.Invoke("1/1/1990"));
        Assert.Equal(Local(1991, 1, 3), p.Invoke("2/3/1991"));
        Assert.Equal(Local(2010, 2, 10), p.Invoke("3/10/2010"));
    }

    // it("timeParse(\"%b %d, %Y\")(date) parses abbreviated month, date and year")
    [Fact]
    public void TimeParse_B_D_YUpper_Date_Parses_Abbreviated_Month_Date_And_Year()
    {
        var p = D3.TimeParse("%b %d, %Y");
        Assert.Equal(Local(1990, 0, 1), p.Invoke("jan 01, 1990"));
        Assert.Equal(Local(2010, 1, 2), p.Invoke("feb  2, 2010"));
        Assert.Null(p.Invoke("jan. 1, 1990"));
    }

    // it("timeParse(\"%B %d, %Y\")(date) parses month, date and year")
    [Fact]
    public void TimeParse_BUpper_D_YUpper_Date_Parses_Month_Date_And_Year()
    {
        var p = D3.TimeParse("%B %d, %Y");
        Assert.Equal(Local(1990, 0, 1), p.Invoke("january 01, 1990"));
        Assert.Equal(Local(2010, 1, 2), p.Invoke("February  2, 2010"));
        Assert.Null(p.Invoke("jan 1, 1990"));
    }

    // it("timeParse(\"%j %m/%d/%Y\")(date) parses day of year and date")
    [Fact]
    public void TimeParse_J_M_D_YUpper_Date_Parses_Day_Of_Year_And_Date()
    {
        var p = D3.TimeParse("%j %m/%d/%Y");
        Assert.Equal(Local(1990, 0, 1), p.Invoke("001 01/01/1990"));
        Assert.Equal(Local(1991, 1, 3), p.Invoke("034 02/03/1991"));
        Assert.Null(p.Invoke("2012 03/10/2010"));
    }

    // it("timeParse(\"%c\")(date) parses locale date and time")
    [Fact]
    public void TimeParse_C_Date_Parses_Locale_Date_And_Time()
    {
        var p = D3.TimeParse("%c");
        Assert.Equal(Local(1990, 0, 1), p.Invoke("1/1/1990, 12:00:00 AM"));
    }

    // it("timeParse(\"%H:%M:%S\")(date) parses twenty-four hour, minute and second")
    [Fact]
    public void TimeParse_HUpper_MUpper_SUpper_Date_Parses_Twenty_Four_Hour_Minute_And_Second()
    {
        var p = D3.TimeParse("%H:%M:%S");
        Assert.Equal(Local(1900, 0, 1, 0, 0, 0), p.Invoke("00:00:00"));
        Assert.Equal(Local(1900, 0, 1, 11, 59, 59), p.Invoke("11:59:59"));
        Assert.Equal(Local(1900, 0, 1, 12, 0, 0), p.Invoke("12:00:00"));
        Assert.Equal(Local(1900, 0, 1, 12, 0, 1), p.Invoke("12:00:01"));
        Assert.Equal(Local(1900, 0, 1, 23, 59, 59), p.Invoke("23:59:59"));
    }

    // it("timeParse(\"%X\")(date) parses locale time")
    [Fact]
    public void TimeParse_XUpper_Date_Parses_Locale_Time()
    {
        var p = D3.TimeParse("%X");
        Assert.Equal(Local(1900, 0, 1, 0, 0, 0), p.Invoke("12:00:00 AM"));
        Assert.Equal(Local(1900, 0, 1, 11, 59, 59), p.Invoke("11:59:59 AM"));
        Assert.Equal(Local(1900, 0, 1, 12, 0, 0), p.Invoke("12:00:00 PM"));
        Assert.Equal(Local(1900, 0, 1, 12, 0, 1), p.Invoke("12:00:01 PM"));
        Assert.Equal(Local(1900, 0, 1, 23, 59, 59), p.Invoke("11:59:59 PM"));
    }

    // it("timeParse(\"%L\")(date) parses milliseconds")
    [Fact]
    public void TimeParse_LUpper_Date_Parses_Milliseconds()
    {
        var p = D3.TimeParse("%L");
        Assert.Equal(Local(1900, 0, 1, 0, 0, 0, 432), p.Invoke("432"));
    }

    // it("timeParse(\"%f\")(date) parses microseconds")
    [Fact]
    public void TimeParse_F_Date_Parses_Microseconds()
    {
        var p = D3.TimeParse("%f");
        Assert.Equal(Local(1900, 0, 1, 0, 0, 0, 432), p.Invoke("432000"));
    }

    // it("timeParse(\"%I:%M:%S %p\")(date) parses twelve hour, minute and second")
    [Fact]
    public void TimeParse_IUpper_MUpper_SUpper_P_Date_Parses_Twelve_Hour_Minute_And_Second()
    {
        var p = D3.TimeParse("%I:%M:%S %p");
        Assert.Equal(Local(1900, 0, 1, 0, 0, 0), p.Invoke("12:00:00 am"));
        Assert.Equal(Local(1900, 0, 1, 11, 59, 59), p.Invoke("11:59:59 AM"));
        Assert.Equal(Local(1900, 0, 1, 12, 0, 0), p.Invoke("12:00:00 pm"));
        Assert.Equal(Local(1900, 0, 1, 12, 0, 1), p.Invoke("12:00:01 pm"));
        Assert.Equal(Local(1900, 0, 1, 23, 59, 59), p.Invoke("11:59:59 PM"));
    }

    // it("timeParse(\"%I %p\")(date) parses period in non-English locales")
    [Fact]
    public void TimeParse_IUpper_P_Date_Parses_Period_In_Non_English_Locales()
    {
        var p = D3.TimeFormatLocale(TimeFormatTestHelpers.LocaleDefinition("fi-FI")).Parse("%I:%M:%S %p");
        Assert.Equal(Local(1900, 0, 1, 0, 0, 0), p.Invoke("12:00:00 a.m."));
        Assert.Equal(Local(1900, 0, 1, 11, 59, 59), p.Invoke("11:59:59 A.M."));
        Assert.Equal(Local(1900, 0, 1, 12, 0, 0), p.Invoke("12:00:00 p.m."));
        Assert.Equal(Local(1900, 0, 1, 12, 0, 1), p.Invoke("12:00:01 p.m."));
        Assert.Equal(Local(1900, 0, 1, 23, 59, 59), p.Invoke("11:59:59 P.M."));
    }

    // it("timeParse(\"%Y %q\")(date) parses quarters")
    [Fact]
    public void TimeParse_YUpper_Q_Date_Parses_Quarters()
    {
        var p = D3.TimeParse("%Y %q");
        Assert.Equal(Local(1990, 0, 1), p.Invoke("1990 1"));
        Assert.Equal(Local(1990, 3, 1), p.Invoke("1990 2"));
        Assert.Equal(Local(1990, 6, 1), p.Invoke("1990 3"));
        Assert.Equal(Local(1990, 9, 1), p.Invoke("1990 4"));
    }

    // it("timeParse(\"%Y %q %m\")(date) gives the month number priority")
    [Fact]
    public void TimeParse_YUpper_Q_M_Date_Gives_The_Month_Number_Priority()
    {
        var p = D3.TimeParse("%Y %q %m");
        Assert.Equal(Local(1990, 1, 1), p.Invoke("1990 1 2"));
        Assert.Equal(Local(1990, 4, 1), p.Invoke("1990 2 5"));
        Assert.Equal(Local(1990, 7, 1), p.Invoke("1990 3 8"));
        Assert.Equal(Local(1990, 8, 1), p.Invoke("1990 4 9"));
    }

    // it("timeParse(\"%% %m/%d/%Y\")(date) parses literal %")
    [Fact]
    public void TimeParse_Percent_M_D_YUpper_Date_Parses_Literal()
    {
        var p = D3.TimeParse("%% %m/%d/%Y");
        Assert.Equal(Local(1990, 0, 1), p.Invoke("% 01/01/1990"));
        Assert.Equal(Local(1991, 1, 3), p.Invoke("% 02/03/1991"));
        Assert.Null(p.Invoke("%% 03/10/2010"));
    }

    // it("timeParse(\"%m/%d/%Y %Z\")(date) parses timezone offset")
    [Fact]
    public void TimeParse_M_D_YUpper_ZUpper_Date_Parses_Timezone_Offset()
    {
        var p = D3.TimeParse("%m/%d/%Y %Z");
        Assert.Equal(Local(1990, 0, 1, 16), p.Invoke("01/02/1990 +0000"));
        Assert.Equal(Local(1990, 0, 1, 15), p.Invoke("01/02/1990 +0100"));
        Assert.Equal(Local(1990, 0, 1, 14, 30), p.Invoke("01/02/1990 +0130"));
        Assert.Equal(Local(1990, 0, 1, 17), p.Invoke("01/02/1990 -0100"));
        Assert.Equal(Local(1990, 0, 1, 17, 30), p.Invoke("01/02/1990 -0130"));
        Assert.Equal(Local(1990, 0, 2, 0), p.Invoke("01/02/1990 -0800"));
    }

    // it("timeParse(\"%m/%d/%Y %Z\")(date) parses timezone offset in the form '+-hh:mm'")
    [Fact]
    public void TimeParse_M_D_YUpper_ZUpper_Date_Parses_Timezone_Offset_In_The_Form_Hh_Mm()
    {
        var p = D3.TimeParse("%m/%d/%Y %Z");
        Assert.Equal(Local(1990, 0, 1, 14, 30), p.Invoke("01/02/1990 +01:30"));
        Assert.Equal(Local(1990, 0, 1, 17, 30), p.Invoke("01/02/1990 -01:30"));
    }

    // it("timeParse(\"%m/%d/%Y %Z\")(date) parses timezone offset in the form '+-hh'")
    [Fact]
    public void TimeParse_M_D_YUpper_ZUpper_Date_Parses_Timezone_Offset_In_The_Form_Hh()
    {
        var p = D3.TimeParse("%m/%d/%Y %Z");
        Assert.Equal(Local(1990, 0, 1, 15), p.Invoke("01/02/1990 +01"));
        Assert.Equal(Local(1990, 0, 1, 17), p.Invoke("01/02/1990 -01"));
    }

    // it("timeParse(\"%m/%d/%Y %Z\")(date) parses timezone offset in the form 'Z'")
    [Fact]
    public void TimeParse_M_D_YUpper_ZUpper_Date_Parses_Timezone_Offset_In_The_Form_Z()
    {
        var p = D3.TimeParse("%m/%d/%Y %Z");
        Assert.Equal(Local(1990, 0, 1, 16), p.Invoke("01/02/1990 Z"));
    }

    // it("timeParse(\"%-m/%0d/%_Y\")(date) ignores optional padding modifier, skipping zeroes and spaces")
    [Fact]
    public void TimeParse_M_0d_Y_Date_Ignores_Optional_Padding_Modifier_Skipping_Zeroes_And_Spaces()
    {
        var p = D3.TimeParse("%-m/%0d/%_Y");
        Assert.Equal(Local(1990, 0, 1), p.Invoke("01/ 1/1990"));
    }

    // it("timeParse(\"%b %d, %Y\")(date) doesn't crash when given weird strings")
    [Fact]
    public void TimeParse_B_D_YUpper_Date_Doesn_T_Crash_When_Given_Weird_Strings()
    {
        // JS adds Object.prototype.foo = 10 to check that the name lookup is not fooled by inherited properties; the
        // C# lookup is a Dictionary, which has no prototype chain, so only the parse itself is ported.
        var p = D3.TimeParse("%b %d, %Y");
        Assert.Null(p.Invoke("foo 1, 1990"));
    }
}
