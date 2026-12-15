// Port of d3-time-format/test/utcParse-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeFormatUtcParseTest
{
    // it("utcParse(specifier) coerces the specified specifier to a string")
    [Fact]
    public void UtcParse_Specifier_Coerces_The_Specified_Specifier_To_A_String()
    {
        var p = D3.UtcParse(new JsToStringObject("%c").ToString());
        Assert.Equal(Utc(1990, 0, 1), p.Invoke("1/1/1990, 12:00:00 AM"));
    }

    // it("utcParse(\"\")(date) parses abbreviated weekday and numeric date")
    [Fact]
    public void UtcParse_Date_Parses_Abbreviated_Weekday_And_Numeric_Date()
    {
        var p = D3.UtcParse("%a %m/%d/%Y");
        Assert.Equal(Utc(1990, 0, 1), p.Invoke("Sun 01/01/1990"));
        Assert.Equal(Utc(1991, 1, 3), p.Invoke("Wed 02/03/1991"));
        Assert.Null(p.Invoke("XXX 03/10/2010"));
    }

    // it("utcParse(\"\")(date) parses weekday and numeric date")
    [Fact]
    public void UtcParse_Date_Parses_Weekday_And_Numeric_Date()
    {
        var p = D3.UtcParse("%A %m/%d/%Y");
        Assert.Equal(Utc(1990, 0, 1), p.Invoke("Sunday 01/01/1990"));
        Assert.Equal(Utc(1991, 1, 3), p.Invoke("Wednesday 02/03/1991"));
        Assert.Null(p.Invoke("Caturday 03/10/2010"));
    }

    // it("utcParse(\"\")(date) parses numeric date")
    [Fact]
    public void UtcParse_Date_Parses_Numeric_Date()
    {
        var p = D3.UtcParse("%m/%d/%y");
        Assert.Equal(Utc(1990, 0, 1), p.Invoke("01/01/90"));
        Assert.Equal(Utc(1991, 1, 3), p.Invoke("02/03/91"));
        Assert.Null(p.Invoke("03/10/2010"));
    }

    // it("utcParse(\"\")(date) parses locale date")
    [Fact]
    public void UtcParse_Date_Parses_Locale_Date()
    {
        var p = D3.UtcParse("%x");
        Assert.Equal(Utc(1990, 0, 1), p.Invoke("01/01/1990"));
        Assert.Equal(Utc(1991, 1, 3), p.Invoke("02/03/1991"));
        Assert.Equal(Utc(2010, 2, 10), p.Invoke("03/10/2010"));
    }

    // it("utcParse(\"\")(date) parses abbreviated month, date and year")
    [Fact]
    public void UtcParse_Date_Parses_Abbreviated_Month_Date_And_Year()
    {
        var p = D3.UtcParse("%b %d, %Y");
        Assert.Equal(Utc(1990, 0, 1), p.Invoke("jan 01, 1990"));
        Assert.Equal(Utc(2010, 1, 2), p.Invoke("feb  2, 2010"));
        Assert.Null(p.Invoke("jan. 1, 1990"));
    }

    // it("utcParse(\"\")(date) parses month, date and year")
    [Fact]
    public void UtcParse_Date_Parses_Month_Date_And_Year()
    {
        var p = D3.UtcParse("%B %d, %Y");
        Assert.Equal(Utc(1990, 0, 1), p.Invoke("january 01, 1990"));
        Assert.Equal(Utc(2010, 1, 2), p.Invoke("February  2, 2010"));
        Assert.Null(p.Invoke("jan 1, 1990"));
    }

    // it("utcParse(\"\")(date) parses locale date and time")
    [Fact]
    public void UtcParse_Date_Parses_Locale_Date_And_Time()
    {
        var p = D3.UtcParse("%c");
        Assert.Equal(Utc(1990, 0, 1), p.Invoke("1/1/1990, 12:00:00 AM"));
    }

    // it("utcParse(\"\")(date) parses twenty-four hour, minute and second")
    [Fact]
    public void UtcParse_Date_Parses_Twenty_Four_Hour_Minute_And_Second()
    {
        var p = D3.UtcParse("%H:%M:%S");
        Assert.Equal(Utc(1900, 0, 1, 0, 0, 0), p.Invoke("00:00:00"));
        Assert.Equal(Utc(1900, 0, 1, 11, 59, 59), p.Invoke("11:59:59"));
        Assert.Equal(Utc(1900, 0, 1, 12, 0, 0), p.Invoke("12:00:00"));
        Assert.Equal(Utc(1900, 0, 1, 12, 0, 1), p.Invoke("12:00:01"));
        Assert.Equal(Utc(1900, 0, 1, 23, 59, 59), p.Invoke("23:59:59"));
    }

    // it("utcParse(\"\")(date) parses locale time")
    [Fact]
    public void UtcParse_Date_Parses_Locale_Time()
    {
        var p = D3.UtcParse("%X");
        Assert.Equal(Utc(1900, 0, 1, 0, 0, 0), p.Invoke("12:00:00 AM"));
        Assert.Equal(Utc(1900, 0, 1, 11, 59, 59), p.Invoke("11:59:59 AM"));
        Assert.Equal(Utc(1900, 0, 1, 12, 0, 0), p.Invoke("12:00:00 PM"));
        Assert.Equal(Utc(1900, 0, 1, 12, 0, 1), p.Invoke("12:00:01 PM"));
        Assert.Equal(Utc(1900, 0, 1, 23, 59, 59), p.Invoke("11:59:59 PM"));
    }

    // it("utcParse(\"%L\")(date) parses milliseconds")
    [Fact]
    public void UtcParse_LUpper_Date_Parses_Milliseconds()
    {
        var p = D3.UtcParse("%L");
        Assert.Equal(Utc(1900, 0, 1, 0, 0, 0, 432), p.Invoke("432"));
    }

    // it("utcParse(\"%f\")(date) parses microseconds")
    [Fact]
    public void UtcParse_F_Date_Parses_Microseconds()
    {
        var p = D3.UtcParse("%f");
        Assert.Equal(Utc(1900, 0, 1, 0, 0, 0, 432), p.Invoke("432000"));
    }

    // it("utcParse(\"\")(date) parses twelve hour, minute and second")
    [Fact]
    public void UtcParse_Date_Parses_Twelve_Hour_Minute_And_Second()
    {
        var p = D3.UtcParse("%I:%M:%S %p");
        Assert.Equal(Utc(1900, 0, 1, 0, 0, 0), p.Invoke("12:00:00 am"));
        Assert.Equal(Utc(1900, 0, 1, 11, 59, 59), p.Invoke("11:59:59 AM"));
        Assert.Equal(Utc(1900, 0, 1, 12, 0, 0), p.Invoke("12:00:00 pm"));
        Assert.Equal(Utc(1900, 0, 1, 12, 0, 1), p.Invoke("12:00:01 pm"));
        Assert.Equal(Utc(1900, 0, 1, 23, 59, 59), p.Invoke("11:59:59 PM"));
    }

    // it("utcParse(\"\")(date) parses timezone offset")
    [Fact]
    public void UtcParse_Date_Parses_Timezone_Offset()
    {
        var p = D3.UtcParse("%m/%d/%Y %Z");
        Assert.Equal(Utc(1990, 0, 2), p.Invoke("01/02/1990 +0000"));
        Assert.Equal(Utc(1990, 0, 1, 23), p.Invoke("01/02/1990 +0100"));
        Assert.Equal(Utc(1990, 0, 2, 1), p.Invoke("01/02/1990 -0100"));
        Assert.Equal(Local(1990, 0, 2), p.Invoke("01/02/1990 -0800"));
    }

    // it("utcParse(\"\")(date) parses timezone offset (in the form '+-hh:mm')")
    [Fact]
    public void UtcParse_Date_Parses_Timezone_Offset_In_The_Form_Hh_Mm()
    {
        var p = D3.UtcParse("%m/%d/%Y %Z");
        Assert.Equal(Utc(1990, 0, 1, 22, 30), p.Invoke("01/02/1990 +01:30"));
        Assert.Equal(Utc(1990, 0, 2, 1, 30), p.Invoke("01/02/1990 -01:30"));
    }

    // it("utcParse(\"\")(date) parses timezone offset (in the form '+-hh')")
    [Fact]
    public void UtcParse_Date_Parses_Timezone_Offset_In_The_Form_Hh()
    {
        var p = D3.UtcParse("%m/%d/%Y %Z");
        Assert.Equal(Utc(1990, 0, 1, 23), p.Invoke("01/02/1990 +01"));
        Assert.Equal(Utc(1990, 0, 2, 1), p.Invoke("01/02/1990 -01"));
    }

    // it("utcParse(\"\")(date) parses timezone offset (in the form 'Z')")
    [Fact]
    public void UtcParse_Date_Parses_Timezone_Offset_In_The_Form_Z()
    {
        var p = D3.UtcParse("%m/%d/%Y %Z");
        Assert.Equal(Utc(1990, 0, 2), p.Invoke("01/02/1990 Z"));
    }

    // it("utcParse(\"%Y %U %w\")(date) handles a year that starts on Sunday")
    [Fact]
    public void UtcParse_YUpper_UUpper_W_Date_Handles_A_Year_That_Starts_On_Sunday()
    {
        var p = D3.UtcParse("%Y %U %w");
        Assert.Equal(Utc(2012,  0,  1), p.Invoke("2012 01 0"));
    }

    // it("utcParse(\"%w %V %Y\")(date) parses numeric weekday, week number (ISO) and year")
    [Fact]
    public void UtcParse_W_VUpper_YUpper_Date_Parses_Numeric_Weekday_Week_Number_ISO_And_Year()
    {
        var p = D3.UtcParse("%w %V %Y");
        Assert.Equal(Utc(1990,  0,  1), p.Invoke("1 01 1990"));
        Assert.Equal(Utc(1991,  1,  3), p.Invoke("0 05 1991"));
        Assert.Equal(Utc(1992, 11, 31), p.Invoke("4 53 1992"));
        Assert.Equal(Utc(1995,  0,  1), p.Invoke("0 52 1994"));
        Assert.Equal(Utc(1995,  0,  8), p.Invoke("0 01 1995"));
        Assert.Null(p.Invoke("X 03 2010"));
    }

    // it("utcParse(\"%w %V %G\")(date) parses numeric weekday, week number (ISO) and corresponding year")
    [Fact]
    public void UtcParse_W_VUpper_GUpper_Date_Parses_Numeric_Weekday_Week_Number_ISO_And_Corresponding_Year()
    {
        var p = D3.UtcParse("%w %V %G");
        Assert.Equal(Utc(1990,  0,  1), p.Invoke("1 01 1990"));
        Assert.Equal(Utc(1991,  1,  3), p.Invoke("0 05 1991"));
        Assert.Equal(Utc(1992, 11, 31), p.Invoke("4 53 1992"));
        Assert.Equal(Utc(1995,  0,  1), p.Invoke("0 52 1994"));
        Assert.Equal(Utc(1995,  0,  8), p.Invoke("0 01 1995"));
        Assert.Equal(Utc(2018, 0, 1), p.Invoke("1 01 2018"));
        Assert.Equal(Utc(2018, 11, 31), p.Invoke("1 01 2019"));
        Assert.Null(p.Invoke("X 03 2010"));
    }

    // it("utcParse(\"%V %Y\")(date) week number (ISO) and year")
    [Fact]
    public void UtcParse_VUpper_YUpper_Date_Week_Number_ISO_And_Year()
    {
        var p = D3.UtcParse("%V %Y");
        Assert.Equal(Utc(1990,  0,  1), p.Invoke("01 1990"));
        Assert.Equal(Utc(1991,  0, 28), p.Invoke("05 1991"));
        Assert.Equal(Utc(1992, 11, 28), p.Invoke("53 1992"));
        Assert.Equal(Utc(1993,  0,  4), p.Invoke("01 1993"));
        Assert.Equal(Utc(1995,  0,  2), p.Invoke("01 1995"));
        Assert.Null(p.Invoke("00 1995"));
        Assert.Null(p.Invoke("54 1995"));
        Assert.Null(p.Invoke("X 1995"));
    }

    // it("utcParse(\"%V %g\")(date) week number (ISO) and corresponding two-digits year")
    [Fact]
    public void UtcParse_VUpper_G_Date_Week_Number_ISO_And_Corresponding_Two_Digits_Year()
    {
        var p = D3.UtcParse("%V %g");
        Assert.Equal(Utc(1990,  0,  1), p.Invoke("01 90"));
        Assert.Equal(Utc(1991,  0, 28), p.Invoke("05 91"));
        Assert.Equal(Utc(1992, 11, 28), p.Invoke("53 92"));
        Assert.Equal(Utc(1993,  0,  4), p.Invoke("01 93"));
        Assert.Equal(Utc(1995, 0, 2), p.Invoke("01 95"));
        Assert.Equal(Utc(2018, 0, 1), p.Invoke("01 18"));
        Assert.Equal(Utc(2018, 11, 31), p.Invoke("01 19"));
        Assert.Null(p.Invoke("00 95"));
        Assert.Null(p.Invoke("54 95"));
        Assert.Null(p.Invoke("X 95"));
    }

    // it("utcParse(\"%V %G\")(date) week number (ISO) and corresponding year")
    [Fact]
    public void UtcParse_VUpper_GUpper_Date_Week_Number_ISO_And_Corresponding_Year()
    {
        var p = D3.UtcParse("%V %G");
        Assert.Equal(Utc(1990,  0,  1), p.Invoke("01 1990"));
        Assert.Equal(Utc(1991,  0, 28), p.Invoke("05 1991"));
        Assert.Equal(Utc(1992, 11, 28), p.Invoke("53 1992"));
        Assert.Equal(Utc(1993,  0,  4), p.Invoke("01 1993"));
        Assert.Equal(Utc(1995, 0, 2), p.Invoke("01 1995"));
        Assert.Equal(Utc(2018, 0, 1), p.Invoke("01 2018"));
        Assert.Equal(Utc(2018, 11, 31), p.Invoke("01 2019"));
        Assert.Null(p.Invoke("00 1995"));
        Assert.Null(p.Invoke("54 1995"));
        Assert.Null(p.Invoke("X 1995"));
    }

    // it("utcParse(\"%Q\")(date) parses UNIX timestamps")
    [Fact]
    public void UtcParse_QUpper_Date_Parses_UNIX_Timestamps()
    {
        var p = D3.UtcParse("%Q");
        Assert.Equal(Utc(1970, 0, 1), p.Invoke("0"));
        Assert.Equal(Utc(1990, 0, 1), p.Invoke("631152000000"));
    }

    // it("utcParse(\"%s\")(date) parses UNIX timestamps in seconds")
    [Fact]
    public void UtcParse_S_Date_Parses_UNIX_Timestamps_In_Seconds()
    {
        var p = D3.UtcParse("%s");
        Assert.Equal(Utc(1970, 0, 1), p.Invoke("0"));
        Assert.Equal(Utc(1990, 0, 1), p.Invoke("631152000"));
    }

    // it("utcParse(\"%s.%L\")(date) parses UNIX timetamps in seconds and milliseconds")
    [Fact]
    public void UtcParse_S_LUpper_Date_Parses_UNIX_Timetamps_In_Seconds_And_Milliseconds()
    {
        var p = D3.UtcParse("%s.%L");
        Assert.Equal(Utc(1990, 0, 1,  0,  0,  0, 123), p.Invoke("631152000.123"));
        Assert.Equal(Utc(1990, 0, 1, 12, 34, 56, 789), p.Invoke("631197296.789"));
    }

    // it("utcParse(\"%s.%f\")(date) parses UNIX timetamps in seconds and microseconds")
    [Fact]
    public void UtcParse_S_F_Date_Parses_UNIX_Timetamps_In_Seconds_And_Microseconds()
    {
        var p = D3.UtcParse("%s.%f");
        Assert.Equal(Utc(1990, 0, 1,  0,  0,  0, 123), p.Invoke("631152000.123000"));
        Assert.Equal(Utc(1990, 0, 1, 12, 34, 56, 789), p.Invoke("631197296.789000"));
    }
}
