// Port of d3-time-format/test/utcFormat-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeFormatUtcFormatTest
{
    private static readonly TimeFormatter formatMillisecond = D3.UtcFormat(".%L"),
        formatSecond = D3.UtcFormat(":%S"),
        formatMinute = D3.UtcFormat("%I:%M"),
        formatHour = D3.UtcFormat("%I %p"),
        formatDay = D3.UtcFormat("%a %d"),
        formatWeek = D3.UtcFormat("%b %d"),
        formatMonth = D3.UtcFormat("%B"),
        formatYear = D3.UtcFormat("%Y");

    private static string multi(DateTime d)
    {
        return (D3.UtcSecond.Invoke(d) < d ? formatMillisecond
            : D3.UtcMinute.Invoke(d) < d ? formatSecond
            : D3.UtcHour.Invoke(d) < d ? formatMinute
            : D3.UtcDay.Invoke(d) < d ? formatHour
            : D3.UtcMonth.Invoke(d) < d ? (D3.UtcWeek.Invoke(d) < d ? formatDay : formatWeek)
            : D3.UtcYear.Invoke(d) < d ? formatMonth
            : formatYear).Invoke(d);
    }
    // it("utcFormat(\"%a\")(date) formats abbreviated weekdays")
    [Fact]
    public void UtcFormat_A_Date_Formats_Abbreviated_Weekdays()
    {
        var f = D3.UtcFormat("%a");
        Assert.Equal("Mon", f.Invoke(Utc(1990, 0, 1)));
        Assert.Equal("Tue", f.Invoke(Utc(1990, 0, 2)));
        Assert.Equal("Wed", f.Invoke(Utc(1990, 0, 3)));
        Assert.Equal("Thu", f.Invoke(Utc(1990, 0, 4)));
        Assert.Equal("Fri", f.Invoke(Utc(1990, 0, 5)));
        Assert.Equal("Sat", f.Invoke(Utc(1990, 0, 6)));
        Assert.Equal("Sun", f.Invoke(Utc(1990, 0, 7)));
    }

    // it("utcFormat(\"%A\")(date) formats weekdays")
    [Fact]
    public void UtcFormat_AUpper_Date_Formats_Weekdays()
    {
        var f = D3.UtcFormat("%A");
        Assert.Equal("Monday", f.Invoke(Utc(1990, 0, 1)));
        Assert.Equal("Tuesday", f.Invoke(Utc(1990, 0, 2)));
        Assert.Equal("Wednesday", f.Invoke(Utc(1990, 0, 3)));
        Assert.Equal("Thursday", f.Invoke(Utc(1990, 0, 4)));
        Assert.Equal("Friday", f.Invoke(Utc(1990, 0, 5)));
        Assert.Equal("Saturday", f.Invoke(Utc(1990, 0, 6)));
        Assert.Equal("Sunday", f.Invoke(Utc(1990, 0, 7)));
    }

    // it("utcFormat(\"%b\")(date) formats abbreviated months")
    [Fact]
    public void UtcFormat_B_Date_Formats_Abbreviated_Months()
    {
        var f = D3.UtcFormat("%b");
        Assert.Equal("Jan", f.Invoke(Utc(1990,  0, 1)));
        Assert.Equal("Feb", f.Invoke(Utc(1990,  1, 1)));
        Assert.Equal("Mar", f.Invoke(Utc(1990,  2, 1)));
        Assert.Equal("Apr", f.Invoke(Utc(1990,  3, 1)));
        Assert.Equal("May", f.Invoke(Utc(1990,  4, 1)));
        Assert.Equal("Jun", f.Invoke(Utc(1990,  5, 1)));
        Assert.Equal("Jul", f.Invoke(Utc(1990,  6, 1)));
        Assert.Equal("Aug", f.Invoke(Utc(1990,  7, 1)));
        Assert.Equal("Sep", f.Invoke(Utc(1990,  8, 1)));
        Assert.Equal("Oct", f.Invoke(Utc(1990,  9, 1)));
        Assert.Equal("Nov", f.Invoke(Utc(1990, 10, 1)));
        Assert.Equal("Dec", f.Invoke(Utc(1990, 11, 1)));
    }

    // it("utcFormat(\"%B\")(date) formats months")
    [Fact]
    public void UtcFormat_BUpper_Date_Formats_Months()
    {
        var f = D3.UtcFormat("%B");
        Assert.Equal("January", f.Invoke(Utc(1990,  0, 1)));
        Assert.Equal("February", f.Invoke(Utc(1990,  1, 1)));
        Assert.Equal("March", f.Invoke(Utc(1990,  2, 1)));
        Assert.Equal("April", f.Invoke(Utc(1990,  3, 1)));
        Assert.Equal("May", f.Invoke(Utc(1990,  4, 1)));
        Assert.Equal("June", f.Invoke(Utc(1990,  5, 1)));
        Assert.Equal("July", f.Invoke(Utc(1990,  6, 1)));
        Assert.Equal("August", f.Invoke(Utc(1990,  7, 1)));
        Assert.Equal("September", f.Invoke(Utc(1990,  8, 1)));
        Assert.Equal("October", f.Invoke(Utc(1990,  9, 1)));
        Assert.Equal("November", f.Invoke(Utc(1990, 10, 1)));
        Assert.Equal("December", f.Invoke(Utc(1990, 11, 1)));
    }

    // it("utcFormat(\"%c\")(date) formats localized dates and times")
    [Fact]
    public void UtcFormat_C_Date_Formats_Localized_Dates_And_Times()
    {
        var f = D3.UtcFormat("%c");
        Assert.Equal("1/1/1990, 12:00:00 AM", f.Invoke(Utc(1990, 0, 1)));
    }

    // it("utcFormat(\"%d\")(date) formats zero-padded dates")
    [Fact]
    public void UtcFormat_D_Date_Formats_Zero_Padded_Dates()
    {
        var f = D3.UtcFormat("%d");
        Assert.Equal("01", f.Invoke(Utc(1990, 0, 1)));
    }

    // it("utcFormat(\"%e\")(date) formats space-padded dates")
    [Fact]
    public void UtcFormat_E_Date_Formats_Space_Padded_Dates()
    {
        var f = D3.UtcFormat("%e");
        Assert.Equal(" 1", f.Invoke(Utc(1990, 0, 1)));
    }

    // it("timeFormat(\"%g\")(date) formats zero-padded two-digit ISO 8601 years")
    [Fact]
    public void TimeFormat_G_Date_Formats_Zero_Padded_Two_Digit_ISO_8601_Years()
    {
        var f = D3.UtcFormat("%g");
        Assert.Equal("18", f.Invoke(Utc(2018, 11, 30, 0))); // Sunday
        Assert.Equal("19", f.Invoke(Utc(2018, 11, 31, 0))); // Monday
        Assert.Equal("19", f.Invoke(Utc(2019, 0, 1, 0)));
    }

    // it("utcFormat(\"%G\")(date) formats zero-padded four-digit ISO 8601 years")
    [Fact]
    public void UtcFormat_GUpper_Date_Formats_Zero_Padded_Four_Digit_ISO_8601_Years()
    {
        var f = D3.UtcFormat("%G");
        Assert.Equal("2018", f.Invoke(Utc(2018, 11, 30, 0))); // Sunday
        Assert.Equal("2019", f.Invoke(Utc(2018, 11, 31, 0))); // Monday
        Assert.Equal("2019", f.Invoke(Utc(2019, 0, 1, 0)));
    }

    // it("utcFormat(\"%H\")(date) formats zero-padded hours (24)")
    [Fact]
    public void UtcFormat_HUpper_Date_Formats_Zero_Padded_Hours_24()
    {
        var f = D3.UtcFormat("%H");
        Assert.Equal("00", f.Invoke(Utc(1990, 0, 1,  0)));
        Assert.Equal("13", f.Invoke(Utc(1990, 0, 1, 13)));
    }

    // it("utcFormat(\"%I\")(date) formats zero-padded hours (12)")
    [Fact]
    public void UtcFormat_IUpper_Date_Formats_Zero_Padded_Hours_12()
    {
        var f = D3.UtcFormat("%I");
        Assert.Equal("12", f.Invoke(Utc(1990, 0, 1,  0)));
        Assert.Equal("01", f.Invoke(Utc(1990, 0, 1, 13)));
    }

    // it("utcFormat(\"%j\")(date) formats zero-padded day of year numbers")
    [Fact]
    public void UtcFormat_J_Date_Formats_Zero_Padded_Day_Of_Year_Numbers()
    {
        var f = D3.UtcFormat("%j");
        Assert.Equal("001", f.Invoke(Utc(1990,  0,  1)));
        Assert.Equal("152", f.Invoke(Utc(1990,  5,  1)));
        Assert.Equal("072", f.Invoke(Utc(2010,  2, 13)));
        Assert.Equal("073", f.Invoke(Utc(2010,  2, 14))); // DST begins
        Assert.Equal("074", f.Invoke(Utc(2010,  2, 15)));
        Assert.Equal("310", f.Invoke(Utc(2010, 10,  6)));
        Assert.Equal("311", f.Invoke(Utc(2010, 10,  7))); // DST ends
        Assert.Equal("312", f.Invoke(Utc(2010, 10,  8)));
    }

    // it("utcFormat(\"%m\")(date) formats zero-padded months")
    [Fact]
    public void UtcFormat_M_Date_Formats_Zero_Padded_Months()
    {
        var f = D3.UtcFormat("%m");
        Assert.Equal("01", f.Invoke(Utc(1990, 0, 1)));
        Assert.Equal("10", f.Invoke(Utc(1990, 9, 1)));
    }

    // it("utcFormat(\"%M\")(date) formats zero-padded minutes")
    [Fact]
    public void UtcFormat_MUpper_Date_Formats_Zero_Padded_Minutes()
    {
        var f = D3.UtcFormat("%M");
        Assert.Equal("00", f.Invoke(Utc(1990, 0, 1, 0,  0)));
        Assert.Equal("32", f.Invoke(Utc(1990, 0, 1, 0, 32)));
    }

    // it("utcFormat(\"%p\")(date) formats AM or PM")
    [Fact]
    public void UtcFormat_P_Date_Formats_AM_Or_PM()
    {
        var f = D3.UtcFormat("%p");
        Assert.Equal("AM", f.Invoke(Utc(1990, 0, 1,  0)));
        Assert.Equal("PM", f.Invoke(Utc(1990, 0, 1, 13)));
    }

    // it("utcFormat(\"%q\")(date) formats quarters")
    [Fact]
    public void UtcFormat_Q_Date_Formats_Quarters()
    {
        var f = D3.UtcFormat("%q");
        Assert.Equal("1", f.Invoke(Utc(1990, 0, 1)));
        Assert.Equal("2", f.Invoke(Utc(1990, 3, 1)));
        Assert.Equal("3", f.Invoke(Utc(1990, 6, 1)));
        Assert.Equal("4", f.Invoke(Utc(1990, 9, 1)));
    }

    // it("utcFormat(\"%Q\")(date) formats UNIX timestamps")
    [Fact]
    public void UtcFormat_QUpper_Date_Formats_UNIX_Timestamps()
    {
        var f = D3.UtcFormat("%Q");
        Assert.Equal("0", f.Invoke(Utc(1970, 0, 1,  0,  0,  0)));
        Assert.Equal("631152000000", f.Invoke(Utc(1990, 0, 1,  0,  0,  0)));
        Assert.Equal("631197296000", f.Invoke(Utc(1990, 0, 1, 12, 34, 56)));
    }

    // it("utcFormat(\"%s\")(date) formats UNIX timetamps in seconds")
    [Fact]
    public void UtcFormat_S_Date_Formats_UNIX_Timetamps_In_Seconds()
    {
        var f = D3.UtcFormat("%s");
        Assert.Equal("0", f.Invoke(Utc(1970, 0, 1,  0,  0,  0)));
        Assert.Equal("631152000", f.Invoke(Utc(1990, 0, 1,  0,  0,  0)));
        Assert.Equal("631197296", f.Invoke(Utc(1990, 0, 1, 12, 34, 56)));
    }

    // it("utcFormat(\"%s.%L\")(date) formats UNIX timetamps in seconds and milliseconds")
    [Fact]
    public void UtcFormat_S_LUpper_Date_Formats_UNIX_Timetamps_In_Seconds_And_Milliseconds()
    {
        var f = D3.UtcFormat("%s.%L");
        Assert.Equal("631152000.123", f.Invoke(Utc(1990, 0, 1,  0,  0,  0, 123)));
        Assert.Equal("631197296.789", f.Invoke(Utc(1990, 0, 1, 12, 34, 56, 789)));
    }

    // it("utcFormat(\"%s.%f\")(date) formats UNIX timetamps in seconds and microseconds")
    [Fact]
    public void UtcFormat_S_F_Date_Formats_UNIX_Timetamps_In_Seconds_And_Microseconds()
    {
        var f = D3.UtcFormat("%s.%f");
        Assert.Equal("631152000.123000", f.Invoke(Utc(1990, 0, 1,  0,  0,  0, 123)));
        Assert.Equal("631197296.789000", f.Invoke(Utc(1990, 0, 1, 12, 34, 56, 789)));
    }

    // it("utcFormat(\"%S\")(date) formats zero-padded seconds")
    [Fact]
    public void UtcFormat_SUpper_Date_Formats_Zero_Padded_Seconds()
    {
        var f = D3.UtcFormat("%S");
        Assert.Equal("00", f.Invoke(Utc(1990, 0, 1, 0, 0,  0)));
        Assert.Equal("32", f.Invoke(Utc(1990, 0, 1, 0, 0, 32)));
        var f2 = D3.UtcFormat("%0S");
        Assert.Equal("00", f2.Invoke(Utc(1990, 0, 1, 0, 0,  0)));
        Assert.Equal("32", f2.Invoke(Utc(1990, 0, 1, 0, 0, 32)));
    }

    // it("utcFormat(\"%_S\")(date) formats space-padded seconds")
    [Fact]
    public void UtcFormat_S_Date_Formats_Space_Padded_Seconds()
    {
        var f = D3.UtcFormat("%_S");
        Assert.Equal(" 0", f.Invoke(Utc(1990, 0, 1, 0, 0,  0)));
        Assert.Equal(" 3", f.Invoke(Utc(1990, 0, 1, 0, 0,  3)));
        Assert.Equal("32", f.Invoke(Utc(1990, 0, 1, 0, 0, 32)));
    }

    // it("utcFormat(\"-S\")(date) formats no-padded seconds")
    [Fact]
    public void UtcFormat_S_Date_Formats_No_Padded_Seconds()
    {
        var f = D3.UtcFormat("%-S");
        Assert.Equal("0", f.Invoke(Utc(1990, 0, 1, 0, 0,  0)));
        Assert.Equal("3", f.Invoke(Utc(1990, 0, 1, 0, 0,  3)));
        Assert.Equal("32", f.Invoke(Utc(1990, 0, 1, 0, 0, 32)));
    }

    // it("utcFormat(\"%L\")(date) formats zero-padded milliseconds")
    [Fact]
    public void UtcFormat_LUpper_Date_Formats_Zero_Padded_Milliseconds()
    {
        var f = D3.UtcFormat("%L");
        Assert.Equal("000", f.Invoke(Utc(1990, 0, 1, 0, 0, 0,   0)));
        Assert.Equal("432", f.Invoke(Utc(1990, 0, 1, 0, 0, 0, 432)));
    }

    // it("utcFormat(\"%u\")(date) formats week day numbers")
    [Fact]
    public void UtcFormat_U_Date_Formats_Week_Day_Numbers()
    {
        var f = D3.UtcFormat("%u");
        Assert.Equal("1", f.Invoke(Utc(1990,  0,  1,  0)));
        Assert.Equal("7", f.Invoke(Utc(1990,  0,  7,  0)));
        Assert.Equal("6", f.Invoke(Utc(2010,  2, 13, 23)));
    }

    // it("utcFormat(\"%f\")(date) formats zero-padded microseconds")
    [Fact]
    public void UtcFormat_F_Date_Formats_Zero_Padded_Microseconds()
    {
        var f = D3.UtcFormat("%f");
        Assert.Equal("000000", f.Invoke(Utc(1990, 0, 1, 0, 0, 0,   0)));
        Assert.Equal("432000", f.Invoke(Utc(1990, 0, 1, 0, 0, 0, 432)));
    }

    // it("utcFormat(\"%U\")(date) formats zero-padded week numbers")
    [Fact]
    public void UtcFormat_UUpper_Date_Formats_Zero_Padded_Week_Numbers()
    {
        var f = D3.UtcFormat("%U");
        Assert.Equal("00", f.Invoke(Utc(1990,  0,  1,  0)));
        Assert.Equal("21", f.Invoke(Utc(1990,  5,  1,  0)));
        Assert.Equal("10", f.Invoke(Utc(2010,  2, 13, 23)));
        Assert.Equal("11", f.Invoke(Utc(2010,  2, 14,  0))); // DST begins
        Assert.Equal("11", f.Invoke(Utc(2010,  2, 15,  0)));
        Assert.Equal("44", f.Invoke(Utc(2010, 10,  6, 23)));
        Assert.Equal("45", f.Invoke(Utc(2010, 10,  7,  0))); // DST ends
        Assert.Equal("45", f.Invoke(Utc(2010, 10,  8,  0)));
        Assert.Equal("01", f.Invoke(Utc(2012,  0,  1,  0))); // Sunday!
    }

    // it("utcFormat(\"%W\")(date) formats zero-padded week numbers")
    [Fact]
    public void UtcFormat_WUpper_Date_Formats_Zero_Padded_Week_Numbers()
    {
        var f = D3.UtcFormat("%W");
        Assert.Equal("01", f.Invoke(Utc(1990,  0,  1,  0))); // Monday!
        Assert.Equal("22", f.Invoke(Utc(1990,  5,  1,  0)));
        Assert.Equal("11", f.Invoke(Utc(2010,  2, 15,  0)));
        Assert.Equal("45", f.Invoke(Utc(2010, 10,  8,  0)));
    }

    // it("utcFormat(\"%V\")(date) formats zero-padded ISO 8601 week numbers")
    [Fact]
    public void UtcFormat_VUpper_Date_Formats_Zero_Padded_ISO_8601_Week_Numbers()
    {
        var f = D3.UtcFormat("%V");
        Assert.Equal("01", f.Invoke(Utc(1990,  0,  1,  0)));
        Assert.Equal("22", f.Invoke(Utc(1990,  5,  1,  0)));
        Assert.Equal("10", f.Invoke(Utc(2010,  2, 13, 23)));
        Assert.Equal("10", f.Invoke(Utc(2010,  2, 14,  0))); // DST begins
        Assert.Equal("11", f.Invoke(Utc(2010,  2, 15,  0)));
        Assert.Equal("44", f.Invoke(Utc(2010, 10,  6, 23)));
        Assert.Equal("44", f.Invoke(Utc(2010, 10,  7,  0))); // DST ends
        Assert.Equal("45", f.Invoke(Utc(2010, 10,  8,  0)));
        Assert.Equal("53", f.Invoke(Utc(2015, 11,  31, 0)));
        Assert.Equal("53", f.Invoke(Utc(2016,  0,  1,  0)));
    }

    // it("utcFormat(\"%x\")(date) formats localized dates")
    [Fact]
    public void UtcFormat_X_Date_Formats_Localized_Dates()
    {
        var f = D3.UtcFormat("%x");
        Assert.Equal("1/1/1990", f.Invoke(Utc(1990, 0, 1)));
        Assert.Equal("6/1/2010", f.Invoke(Utc(2010, 5, 1)));
    }

    // it("utcFormat(\"%X\")(date) formats localized times")
    [Fact]
    public void UtcFormat_XUpper_Date_Formats_Localized_Times()
    {
        var f = D3.UtcFormat("%X");
        Assert.Equal("12:00:00 AM", f.Invoke(Utc(1990, 0, 1,  0,  0,  0)));
        Assert.Equal("1:34:59 PM", f.Invoke(Utc(1990, 0, 1, 13, 34, 59)));
    }

    // it("utcFormat(\"%y\")(date) formats zero-padded two-digit years")
    [Fact]
    public void UtcFormat_Y_Date_Formats_Zero_Padded_Two_Digit_Years()
    {
        var f = D3.UtcFormat("%y");
        Assert.Equal("90", f.Invoke(Utc(+1990, 0, 1)));
        Assert.Equal("02", f.Invoke(Utc(+2002, 0, 1)));
        Assert.Equal("-02", f.Invoke(UtcJs(-2, 0, 1)));
    }

    // it("utcFormat(\"%Y\")(date) formats zero-padded four-digit years")
    [Fact]
    public void UtcFormat_YUpper_Date_Formats_Zero_Padded_Four_Digit_Years()
    {
        var f = D3.UtcFormat("%Y");
        Assert.Equal("0123", f.Invoke(Utc(  123, 0, 1)));
        Assert.Equal("1990", f.Invoke(Utc( 1990, 0, 1)));
        Assert.Equal("2002", f.Invoke(Utc( 2002, 0, 1)));
        Assert.Equal("0002", f.Invoke(UtcJs(10002, 0, 1)));
        Assert.Equal("-0002", f.Invoke(UtcJs(   -2, 0, 1)));
    }

    // it("utcFormat(\"%Z\")(date) formats time zones")
    [Fact]
    public void UtcFormat_ZUpper_Date_Formats_Time_Zones()
    {
        var f = D3.UtcFormat("%Z");
        Assert.Equal("+0000", f.Invoke(Utc(1990, 0, 1)));
    }

    // it("utcFormat(\"%%\")(date) formats literal percent signs")
    [Fact]
    public void UtcFormat_Percent_Date_Formats_Literal_Percent_Signs()
    {
        var f = D3.UtcFormat("%%");
        Assert.Equal("%", f.Invoke(Utc(1990, 0, 1)));
    }

    // it("utcFormat(…) can be used to create a conditional multi-format")
    [Fact]
    public void UtcFormat_Can_Be_Used_To_Create_A_Conditional_Multi_Format()
    {
        Assert.Equal(".012", multi(Utc(1990, 0, 1, 0, 0, 0, 12)));
        Assert.Equal(":01", multi(Utc(1990, 0, 1, 0, 0, 1,  0)));
        Assert.Equal("12:01", multi(Utc(1990, 0, 1, 0, 1, 0,  0)));
        Assert.Equal("01 AM", multi(Utc(1990, 0, 1, 1, 0, 0,  0)));
        Assert.Equal("Tue 02", multi(Utc(1990, 0, 2, 0, 0, 0,  0)));
        Assert.Equal("February", multi(Utc(1990, 1, 1, 0, 0, 0,  0)));
        Assert.Equal("1990", multi(Utc(1990, 0, 1, 0, 0, 0,  0)));
    }
}
