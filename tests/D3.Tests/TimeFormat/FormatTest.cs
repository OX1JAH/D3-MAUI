// Port of d3-time-format/test/format-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeFormatFormatTest
{
    private static readonly TimeFormatter formatMillisecond = D3.TimeFormat(".%L"),
        formatSecond = D3.TimeFormat(":%S"),
        formatMinute = D3.TimeFormat("%I:%M"),
        formatHour = D3.TimeFormat("%I %p"),
        formatDay = D3.TimeFormat("%a %d"),
        formatWeek = D3.TimeFormat("%b %d"),
        formatMonth = D3.TimeFormat("%B"),
        formatYear = D3.TimeFormat("%Y");

    private static string multi(DateTime d)
    {
        return (D3.TimeSecond.Invoke(d) < d ? formatMillisecond
            : D3.TimeMinute.Invoke(d) < d ? formatSecond
            : D3.TimeHour.Invoke(d) < d ? formatMinute
            : D3.TimeDay.Invoke(d) < d ? formatHour
            : D3.TimeMonth.Invoke(d) < d ? (D3.TimeWeek.Invoke(d) < d ? formatDay : formatWeek)
            : D3.TimeYear.Invoke(d) < d ? formatMonth
            : formatYear).Invoke(d);
    }
    // it("timeFormat(date) coerces the specified date to a Date")
    [Fact]
    public void TimeFormat_Date_Coerces_The_Specified_Date_To_A_Date()
    {
        var f = D3.TimeFormat("%c");
        Assert.Equal("1/1/1990, 12:00:00 AM", f.Invoke(LocalJs(1990, 0, 1).GetTime()));
        Assert.Equal("1/2/1990, 12:00:00 AM", f.Invoke(LocalJs(1990, 0, 2).GetTime()));
        Assert.Equal("1/3/1990, 12:00:00 AM", f.Invoke(LocalJs(1990, 0, 3).GetTime()));
        Assert.Equal("1/4/1990, 12:00:00 AM", f.Invoke(LocalJs(1990, 0, 4).GetTime()));
        Assert.Equal("1/5/1990, 12:00:00 AM", f.Invoke(LocalJs(1990, 0, 5).GetTime()));
        Assert.Equal("1/6/1990, 12:00:00 AM", f.Invoke(LocalJs(1990, 0, 6).GetTime()));
        Assert.Equal("1/7/1990, 12:00:00 AM", f.Invoke(LocalJs(1990, 0, 7).GetTime()));
    }

    // it("timeFormat(\"%a\")(date) formats abbreviated weekdays")
    [Fact]
    public void TimeFormat_A_Date_Formats_Abbreviated_Weekdays()
    {
        var f = D3.TimeFormat("%a");
        Assert.Equal("Mon", f.Invoke(Local(1990, 0, 1)));
        Assert.Equal("Tue", f.Invoke(Local(1990, 0, 2)));
        Assert.Equal("Wed", f.Invoke(Local(1990, 0, 3)));
        Assert.Equal("Thu", f.Invoke(Local(1990, 0, 4)));
        Assert.Equal("Fri", f.Invoke(Local(1990, 0, 5)));
        Assert.Equal("Sat", f.Invoke(Local(1990, 0, 6)));
        Assert.Equal("Sun", f.Invoke(Local(1990, 0, 7)));
    }

    // it("timeFormat(\"%A\")(date) formats weekdays")
    [Fact]
    public void TimeFormat_AUpper_Date_Formats_Weekdays()
    {
        var f = D3.TimeFormat("%A");
        Assert.Equal("Monday", f.Invoke(Local(1990, 0, 1)));
        Assert.Equal("Tuesday", f.Invoke(Local(1990, 0, 2)));
        Assert.Equal("Wednesday", f.Invoke(Local(1990, 0, 3)));
        Assert.Equal("Thursday", f.Invoke(Local(1990, 0, 4)));
        Assert.Equal("Friday", f.Invoke(Local(1990, 0, 5)));
        Assert.Equal("Saturday", f.Invoke(Local(1990, 0, 6)));
        Assert.Equal("Sunday", f.Invoke(Local(1990, 0, 7)));
    }

    // it("timeFormat(\"%b\")(date) formats abbreviated months")
    [Fact]
    public void TimeFormat_B_Date_Formats_Abbreviated_Months()
    {
        var f = D3.TimeFormat("%b");
        Assert.Equal("Jan", f.Invoke(Local(1990,  0, 1)));
        Assert.Equal("Feb", f.Invoke(Local(1990,  1, 1)));
        Assert.Equal("Mar", f.Invoke(Local(1990,  2, 1)));
        Assert.Equal("Apr", f.Invoke(Local(1990,  3, 1)));
        Assert.Equal("May", f.Invoke(Local(1990,  4, 1)));
        Assert.Equal("Jun", f.Invoke(Local(1990,  5, 1)));
        Assert.Equal("Jul", f.Invoke(Local(1990,  6, 1)));
        Assert.Equal("Aug", f.Invoke(Local(1990,  7, 1)));
        Assert.Equal("Sep", f.Invoke(Local(1990,  8, 1)));
        Assert.Equal("Oct", f.Invoke(Local(1990,  9, 1)));
        Assert.Equal("Nov", f.Invoke(Local(1990, 10, 1)));
        Assert.Equal("Dec", f.Invoke(Local(1990, 11, 1)));
    }

    // it("timeFormat(\"%B\")(date) formats months")
    [Fact]
    public void TimeFormat_BUpper_Date_Formats_Months()
    {
        var f = D3.TimeFormat("%B");
        Assert.Equal("January", f.Invoke(Local(1990,  0, 1)));
        Assert.Equal("February", f.Invoke(Local(1990,  1, 1)));
        Assert.Equal("March", f.Invoke(Local(1990,  2, 1)));
        Assert.Equal("April", f.Invoke(Local(1990,  3, 1)));
        Assert.Equal("May", f.Invoke(Local(1990,  4, 1)));
        Assert.Equal("June", f.Invoke(Local(1990,  5, 1)));
        Assert.Equal("July", f.Invoke(Local(1990,  6, 1)));
        Assert.Equal("August", f.Invoke(Local(1990,  7, 1)));
        Assert.Equal("September", f.Invoke(Local(1990,  8, 1)));
        Assert.Equal("October", f.Invoke(Local(1990,  9, 1)));
        Assert.Equal("November", f.Invoke(Local(1990, 10, 1)));
        Assert.Equal("December", f.Invoke(Local(1990, 11, 1)));
    }

    // it("timeFormat(\"%c\")(date) formats localized dates and times")
    [Fact]
    public void TimeFormat_C_Date_Formats_Localized_Dates_And_Times()
    {
        var f = D3.TimeFormat("%c");
        Assert.Equal("1/1/1990, 12:00:00 AM", f.Invoke(Local(1990, 0, 1)));
    }

    // it("timeFormat(\"%d\")(date) formats zero-padded dates")
    [Fact]
    public void TimeFormat_D_Date_Formats_Zero_Padded_Dates()
    {
        var f = D3.TimeFormat("%d");
        Assert.Equal("01", f.Invoke(Local(1990, 0, 1)));
    }

    // it("timeFormat(\"%e\")(date) formats space-padded dates")
    [Fact]
    public void TimeFormat_E_Date_Formats_Space_Padded_Dates()
    {
        var f = D3.TimeFormat("%e");
        Assert.Equal(" 1", f.Invoke(Local(1990, 0, 1)));
    }

    // it("timeFormat(\"%g\")(date) formats zero-padded two-digit ISO 8601 years")
    [Fact]
    public void TimeFormat_G_Date_Formats_Zero_Padded_Two_Digit_ISO_8601_Years()
    {
        var f = D3.TimeFormat("%g");
        Assert.Equal("18", f.Invoke(Local(2018, 11, 30, 0))); // Sunday
        Assert.Equal("19", f.Invoke(Local(2018, 11, 31, 0))); // Monday
        Assert.Equal("19", f.Invoke(Local(2019, 0, 1, 0)));
    }

    // it("timeFormat(\"%G\")(date) formats zero-padded four-digit ISO 8601 years")
    [Fact]
    public void TimeFormat_GUpper_Date_Formats_Zero_Padded_Four_Digit_ISO_8601_Years()
    {
        var f = D3.TimeFormat("%G");
        Assert.Equal("2018", f.Invoke(Local(2018, 11, 30, 0))); // Sunday
        Assert.Equal("2019", f.Invoke(Local(2018, 11, 31, 0))); // Monday
        Assert.Equal("2019", f.Invoke(Local(2019, 0, 1, 0)));
    }

    // it("timeFormat(\"%H\")(date) formats zero-padded hours (24)")
    [Fact]
    public void TimeFormat_HUpper_Date_Formats_Zero_Padded_Hours_24()
    {
        var f = D3.TimeFormat("%H");
        Assert.Equal("00", f.Invoke(Local(1990, 0, 1,  0)));
        Assert.Equal("13", f.Invoke(Local(1990, 0, 1, 13)));
    }

    // it("timeFormat(\"%I\")(date) formats zero-padded hours (12)")
    [Fact]
    public void TimeFormat_IUpper_Date_Formats_Zero_Padded_Hours_12()
    {
        var f = D3.TimeFormat("%I");
        Assert.Equal("12", f.Invoke(Local(1990, 0, 1,  0)));
        Assert.Equal("01", f.Invoke(Local(1990, 0, 1, 13)));
    }

    // it("timeFormat(\"%j\")(date) formats zero-padded day of year numbers")
    [Fact]
    public void TimeFormat_J_Date_Formats_Zero_Padded_Day_Of_Year_Numbers()
    {
        var f = D3.TimeFormat("%j");
        Assert.Equal("001", f.Invoke(Local(1990,  0,  1)));
        Assert.Equal("152", f.Invoke(Local(1990,  5,  1)));
        Assert.Equal("072", f.Invoke(Local(2010,  2, 13)));
        Assert.Equal("073", f.Invoke(Local(2010,  2, 14))); // DST begins
        Assert.Equal("074", f.Invoke(Local(2010,  2, 15)));
        Assert.Equal("310", f.Invoke(Local(2010, 10,  6)));
        Assert.Equal("311", f.Invoke(Local(2010, 10,  7))); // DST ends
        Assert.Equal("312", f.Invoke(Local(2010, 10,  8)));
    }

    // it("timeFormat(\"%m\")(date) formats zero-padded months")
    [Fact]
    public void TimeFormat_M_Date_Formats_Zero_Padded_Months()
    {
        var f = D3.TimeFormat("%m");
        Assert.Equal("01", f.Invoke(Local(1990, 0, 1)));
        Assert.Equal("10", f.Invoke(Local(1990, 9, 1)));
    }

    // it("timeFormat(\"%M\")(date) formats zero-padded minutes")
    [Fact]
    public void TimeFormat_MUpper_Date_Formats_Zero_Padded_Minutes()
    {
        var f = D3.TimeFormat("%M");
        Assert.Equal("00", f.Invoke(Local(1990, 0, 1, 0,  0)));
        Assert.Equal("32", f.Invoke(Local(1990, 0, 1, 0, 32)));
    }

    // it("timeFormat(\"%p\")(date) formats AM or PM")
    [Fact]
    public void TimeFormat_P_Date_Formats_AM_Or_PM()
    {
        var f = D3.TimeFormat("%p");
        Assert.Equal("AM", f.Invoke(Local(1990, 0, 1,  0)));
        Assert.Equal("PM", f.Invoke(Local(1990, 0, 1, 13)));
    }

    // it("timeFormat(\"%q\")(date) formats quarters")
    [Fact]
    public void TimeFormat_Q_Date_Formats_Quarters()
    {
        var f = D3.TimeFormat("%q");
        Assert.Equal("1", f.Invoke(Local(1990, 0, 1)));
        Assert.Equal("2", f.Invoke(Local(1990, 3, 1)));
        Assert.Equal("3", f.Invoke(Local(1990, 6, 1)));
        Assert.Equal("4", f.Invoke(Local(1990, 9, 1)));
    }

    // it("timeFormat(\"%S\")(date) formats zero-padded seconds")
    [Fact]
    public void TimeFormat_SUpper_Date_Formats_Zero_Padded_Seconds()
    {
        var f = D3.TimeFormat("%S");
        Assert.Equal("00", f.Invoke(Local(1990, 0, 1, 0, 0,  0)));
        Assert.Equal("32", f.Invoke(Local(1990, 0, 1, 0, 0, 32)));
        var f2 = D3.TimeFormat("%0S");
        Assert.Equal("00", f2.Invoke(Local(1990, 0, 1, 0, 0,  0)));
        Assert.Equal("32", f2.Invoke(Local(1990, 0, 1, 0, 0, 32)));
    }

    // it("timeFormat(\"%_S\")(date) formats space-padded seconds")
    [Fact]
    public void TimeFormat_S_Date_Formats_Space_Padded_Seconds()
    {
        var f = D3.TimeFormat("%_S");
        Assert.Equal(" 0", f.Invoke(Local(1990, 0, 1, 0, 0,  0)));
        Assert.Equal(" 3", f.Invoke(Local(1990, 0, 1, 0, 0,  3)));
        Assert.Equal("32", f.Invoke(Local(1990, 0, 1, 0, 0, 32)));
    }

    // it("timeFormat(\"-S\")(date) formats no-padded seconds")
    [Fact]
    public void TimeFormat_S_Date_Formats_No_Padded_Seconds()
    {
        var f = D3.TimeFormat("%-S");
        Assert.Equal("0", f.Invoke(Local(1990, 0, 1, 0, 0,  0)));
        Assert.Equal("3", f.Invoke(Local(1990, 0, 1, 0, 0,  3)));
        Assert.Equal("32", f.Invoke(Local(1990, 0, 1, 0, 0, 32)));
    }

    // it("timeFormat(\"%L\")(date) formats zero-padded milliseconds")
    [Fact]
    public void TimeFormat_LUpper_Date_Formats_Zero_Padded_Milliseconds()
    {
        var f = D3.TimeFormat("%L");
        Assert.Equal("000", f.Invoke(Local(1990, 0, 1, 0, 0, 0,   0)));
        Assert.Equal("432", f.Invoke(Local(1990, 0, 1, 0, 0, 0, 432)));
    }

    // it("timeFormat(\"%u\")(date) formats week day numbers")
    [Fact]
    public void TimeFormat_U_Date_Formats_Week_Day_Numbers()
    {
        var f = D3.TimeFormat("%u");
        Assert.Equal("1", f.Invoke(Local(1990,  0,  1,  0)));
        Assert.Equal("7", f.Invoke(Local(1990,  0,  7,  0)));
        Assert.Equal("6", f.Invoke(Local(2010,  2, 13, 23)));
    }

    // it("timeFormat(\"%f\")(date) formats zero-padded microseconds")
    [Fact]
    public void TimeFormat_F_Date_Formats_Zero_Padded_Microseconds()
    {
        var f = D3.TimeFormat("%f");
        Assert.Equal("000000", f.Invoke(Local(1990, 0, 1, 0, 0, 0,   0)));
        Assert.Equal("432000", f.Invoke(Local(1990, 0, 1, 0, 0, 0, 432)));
    }

    // it("timeFormat(\"%U\")(date) formats zero-padded week numbers")
    [Fact]
    public void TimeFormat_UUpper_Date_Formats_Zero_Padded_Week_Numbers()
    {
        var f = D3.TimeFormat("%U");
        Assert.Equal("00", f.Invoke(Local(1990,  0,  1,  0)));
        Assert.Equal("21", f.Invoke(Local(1990,  5,  1,  0)));
        Assert.Equal("10", f.Invoke(Local(2010,  2, 13, 23)));
        Assert.Equal("11", f.Invoke(Local(2010,  2, 14,  0))); // DST begins
        Assert.Equal("11", f.Invoke(Local(2010,  2, 15,  0)));
        Assert.Equal("44", f.Invoke(Local(2010, 10,  6, 23)));
        Assert.Equal("45", f.Invoke(Local(2010, 10,  7,  0))); // DST ends
        Assert.Equal("45", f.Invoke(Local(2010, 10,  8,  0)));
        Assert.Equal("01", f.Invoke(Local(2012,  0,  1,  0))); // Sunday!
    }

    // it("timeFormat(\"%W\")(date) formats zero-padded week numbers")
    [Fact]
    public void TimeFormat_WUpper_Date_Formats_Zero_Padded_Week_Numbers()
    {
        var f = D3.TimeFormat("%W");
        Assert.Equal("01", f.Invoke(Local(1990,  0,  1,  0))); // Monday!
        Assert.Equal("22", f.Invoke(Local(1990,  5,  1,  0)));
        Assert.Equal("11", f.Invoke(Local(2010,  2, 15,  0)));
        Assert.Equal("45", f.Invoke(Local(2010, 10,  8,  0)));
    }

    // it("timeFormat(\"%V\")(date) formats zero-padded ISO 8601 week numbers")
    [Fact]
    public void TimeFormat_VUpper_Date_Formats_Zero_Padded_ISO_8601_Week_Numbers()
    {
        var f = D3.TimeFormat("%V");
        Assert.Equal("01", f.Invoke(Local(1990,  0,  1,  0)));
        Assert.Equal("22", f.Invoke(Local(1990,  5,  1,  0)));
        Assert.Equal("10", f.Invoke(Local(2010,  2, 13, 23)));
        Assert.Equal("10", f.Invoke(Local(2010,  2, 14,  0))); // DST begins
        Assert.Equal("11", f.Invoke(Local(2010,  2, 15,  0)));
        Assert.Equal("44", f.Invoke(Local(2010, 10,  6, 23)));
        Assert.Equal("44", f.Invoke(Local(2010, 10,  7,  0))); // DST ends
        Assert.Equal("45", f.Invoke(Local(2010, 10,  8,  0)));
        Assert.Equal("53", f.Invoke(Local(2015, 11,  31, 0)));
        Assert.Equal("53", f.Invoke(Local(2016,  0,  1,  0)));
    }

    // it("timeFormat(\"%x\")(date) formats localized dates")
    [Fact]
    public void TimeFormat_X_Date_Formats_Localized_Dates()
    {
        var f = D3.TimeFormat("%x");
        Assert.Equal("1/1/1990", f.Invoke(Local(1990, 0, 1)));
        Assert.Equal("6/1/2010", f.Invoke(Local(2010, 5, 1)));
    }

    // it("timeFormat(\"%X\")(date) formats localized times")
    [Fact]
    public void TimeFormat_XUpper_Date_Formats_Localized_Times()
    {
        var f = D3.TimeFormat("%X");
        Assert.Equal("12:00:00 AM", f.Invoke(Local(1990, 0, 1,  0,  0,  0)));
        Assert.Equal("1:34:59 PM", f.Invoke(Local(1990, 0, 1, 13, 34, 59)));
    }

    // it("timeFormat(\"%y\")(date) formats zero-padded two-digit years")
    [Fact]
    public void TimeFormat_Y_Date_Formats_Zero_Padded_Two_Digit_Years()
    {
        var f = D3.TimeFormat("%y");
        Assert.Equal("90", f.Invoke(Local(+1990, 0, 1)));
        Assert.Equal("02", f.Invoke(Local(+2002, 0, 1)));
        Assert.Equal("-02", f.Invoke(LocalJs(-2, 0, 1)));
    }

    // it("timeFormat(\"%Y\")(date) formats zero-padded four-digit years")
    [Fact]
    public void TimeFormat_YUpper_Date_Formats_Zero_Padded_Four_Digit_Years()
    {
        var f = D3.TimeFormat("%Y");
        Assert.Equal("0123", f.Invoke(Local(  123, 0, 1)));
        Assert.Equal("1990", f.Invoke(Local( 1990, 0, 1)));
        Assert.Equal("2002", f.Invoke(Local( 2002, 0, 1)));
        Assert.Equal("0002", f.Invoke(LocalJs(10002, 0, 1)));
        Assert.Equal("-0002", f.Invoke(LocalJs(   -2, 0, 1)));
    }

    // it("timeFormat(\"%Z\")(date) formats time zones")
    [Fact]
    public void TimeFormat_ZUpper_Date_Formats_Time_Zones()
    {
        var f = D3.TimeFormat("%Z");
        Assert.Equal("-0800", f.Invoke(Local(1990, 0, 1)));
    }

    // it("timeFormat(\"%%\")(date) formats literal percent signs")
    [Fact]
    public void TimeFormat_Percent_Date_Formats_Literal_Percent_Signs()
    {
        var f = D3.TimeFormat("%%");
        Assert.Equal("%", f.Invoke(Local(1990, 0, 1)));
    }

    // it("timeFormat(…) can be used to create a conditional multi-format")
    [Fact]
    public void TimeFormat_Can_Be_Used_To_Create_A_Conditional_Multi_Format()
    {
        Assert.Equal(".012", multi(Local(1990, 0, 1, 0, 0, 0, 12)));
        Assert.Equal(":01", multi(Local(1990, 0, 1, 0, 0, 1,  0)));
        Assert.Equal("12:01", multi(Local(1990, 0, 1, 0, 1, 0,  0)));
        Assert.Equal("01 AM", multi(Local(1990, 0, 1, 1, 0, 0,  0)));
        Assert.Equal("Tue 02", multi(Local(1990, 0, 2, 0, 0, 0,  0)));
        Assert.Equal("February", multi(Local(1990, 1, 1, 0, 0, 0,  0)));
        Assert.Equal("1990", multi(Local(1990, 0, 1, 0, 0, 0,  0)));
    }
}
