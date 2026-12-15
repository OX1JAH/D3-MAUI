// Port of d3-scale/src/time.js
namespace D3Net;

/// <summary>
/// The arguments of JS <c>calendar(ticks, tickInterval, year, month, week, day, hour, minute, second, format)</c>
/// plus the eight formatters calendar() creates, and the multi-scale tickFormat.
/// </summary>
internal sealed class ScaleCalendar
{
    internal readonly TimeTicker Ticker;
    private readonly TimeInterval year, month, week, day, hour, minute, second;
    internal readonly Func<string?, TimeFormatter> Format;

    //   var formatMillisecond = format(".%L"),
    //       formatSecond = format(":%S"),
    //       formatMinute = format("%I:%M"),
    //       formatHour = format("%I %p"),
    //       formatDay = format("%a %d"),
    //       formatWeek = format("%b %d"),
    //       formatMonth = format("%B"),
    //       formatYear = format("%Y");
    private readonly TimeFormatter formatMillisecond, formatSecond, formatMinute, formatHour, formatDay, formatWeek, formatMonth, formatYear;

    internal readonly TimeFormatter TickFormat;

    internal ScaleCalendar(TimeTicker ticker, TimeInterval year, TimeInterval month, TimeInterval week, TimeInterval day,
        TimeInterval hour, TimeInterval minute, TimeInterval second, Func<string?, TimeFormatter> format)
    {
        Ticker = ticker;
        this.year = year;
        this.month = month;
        this.week = week;
        this.day = day;
        this.hour = hour;
        this.minute = minute;
        this.second = second;
        Format = format;
        formatMillisecond = format(".%L");
        formatSecond = format(":%S");
        formatMinute = format("%I:%M");
        formatHour = format("%I %p");
        formatDay = format("%a %d");
        formatWeek = format("%b %d");
        formatMonth = format("%B");
        formatYear = format("%Y");
        TickFormat = new TimeFormatter(MultiFormat, "");
    }

    //   function tickFormat(date) {
    //     return (second(date) < date ? formatMillisecond
    //         : minute(date) < date ? formatSecond
    //         : hour(date) < date ? formatMinute
    //         : day(date) < date ? formatHour
    //         : month(date) < date ? (week(date) < date ? formatDay : formatWeek)
    //         : year(date) < date ? formatMonth
    //         : formatYear)(date);
    //   }
    private string MultiFormat(JsDate date)
    {
        return (second.Invoke(date) < date ? formatMillisecond
            : minute.Invoke(date) < date ? formatSecond
            : hour.Invoke(date) < date ? formatMinute
            : day.Invoke(date) < date ? formatHour
            : month.Invoke(date) < date ? (week.Invoke(date) < date ? formatDay : formatWeek)
            : year.Invoke(date) < date ? formatMonth
            : formatYear).Invoke(date);
    }

    /// <summary>The local-time calendar of JS <c>scaleTime</c> (formats from the current default locale).</summary>
    internal static ScaleCalendar Time() => new(TimeTickers.Time, D3.TimeYear, D3.TimeMonth, D3.TimeWeek, D3.TimeDay,
        D3.TimeHour, D3.TimeMinute, D3.TimeSecond, TimeFormatDefaultLocaleState.Locale.Format);

    /// <summary>The UTC calendar of JS <c>scaleUtc</c> (formats from the current default locale).</summary>
    internal static ScaleCalendar Utc() => new(TimeTickers.Utc, D3.UtcYear, D3.UtcMonth, D3.UtcWeek, D3.UtcDay,
        D3.UtcHour, D3.UtcMinute, D3.UtcSecond, TimeFormatDefaultLocaleState.Locale.UtcFormat);

    /// <summary>A calendar with the same ticks, intervals and format function (JS <c>calendar(ticks, …, format)</c> in copy()).</summary>
    internal ScaleCalendar Clone() => new(Ticker, year, month, week, day, hour, minute, second, Format);
}

/// <summary>
/// A time scale (JS <c>d3.scaleTime</c>, local time) or UTC scale (JS <c>d3.scaleUtc</c>): a linear scale with a
/// temporal domain. Domain values are dates (<see cref="DateTime"/> following the Time convention — Utc instants
/// out, any Kind in — or <see cref="JsDate"/> or epoch milliseconds); ticks and nicing use calendar intervals and the
/// default tick format is a multi-scale time format.
/// </summary>
public sealed class ScaleTime<TRange, TOutput> : ContinuousScale<ScaleTime<TRange, TOutput>, TRange, TOutput>,
    IZoomScale<ScaleTime<TRange, TOutput>>
{
    private readonly ScaleCalendar calendar;

    internal ScaleTime(ScaleCalendar calendar) => this.calendar = calendar;

    // function date(t) {
    //   return new Date(t);
    // }
    //
    // function number(t) {
    //   return t instanceof Date ? +t : Math.round(t);
    // }
    private static double Number(object? t) =>
        InterpolateValue.IsDate(t) ? ScaleValue.ToNumber(t) : Js.Round(ScaleValue.ToNumber(t));

    /// <summary>Returns the range value for the given date (JS <c>scale(date)</c>).</summary>
    public TOutput Invoke(DateTime date) => Core.Scale(JsDate.TimeFromDateTime(date));

    /// <summary>Returns the range value for the given date (JS <c>scale(date)</c>); null or an Invalid Date returns <see cref="ContinuousScale{TSelf, TRange, TOutput}.Unknown()"/>.</summary>
    public TOutput Invoke(JsDate? date) => date is null ? Core.Unknown : Core.Scale(date.GetTime());

    //   scale.invert = function(y) {
    //     return new Date(Math.round(invert(y)));
    //   };
    /// <summary>
    /// Given a value from the range, returns the corresponding date from the domain, rounded to the nearest
    /// millisecond (JS <c>scale.invert(value)</c>), as a <see cref="DateTimeKind.Utc"/> instant. Throws for an
    /// Invalid Date; use <see cref="InvertJs(double)"/> for the full JS range.
    /// </summary>
    public DateTime Invert(double value) => InvertJs(value).ToDateTime();

    /// <summary>Like <see cref="Invert(double)"/> with JS coercion of the input.</summary>
    public DateTime Invert(object? value) => InvertJs(value).ToDateTime();

    /// <summary>JS <c>scale.invert(value)</c>: a new <see cref="JsDate"/> (may be an Invalid Date).</summary>
    public JsDate InvertJs(double value) => new(Js.Round(Core.Invert(value)));

    /// <summary>JS <c>scale.invert(value)</c> with JS coercion of the input: a new <see cref="JsDate"/>.</summary>
    public JsDate InvertJs(object? value) => new(Js.Round(Core.Invert(value)));

    //   scale.domain = function(_) {
    //     return arguments.length ? domain(Array.from(_, number)) : domain().map(date);
    //   };
    /// <summary>
    /// Returns the domain as <see cref="DateTimeKind.Utc"/> instants (JS <c>scale.domain()</c>). Throws if a value is an
    /// Invalid Date or outside the DateTime range; use <see cref="DomainJs"/> then.
    /// </summary>
    public DateTime[] Domain() => Core.Domain.Select(t => new JsDate(t).ToDateTime()).ToArray();

    /// <summary>Returns the domain as new <see cref="JsDate"/> objects (JS <c>scale.domain()</c>).</summary>
    public JsDate[] DomainJs() => Core.Domain.Select(t => new JsDate(t)).ToArray();

    /// <summary>Sets the domain to the given dates (JS <c>scale.domain(dates)</c>).</summary>
    public ScaleTime<TRange, TOutput> Domain(IEnumerable<DateTime> domain) =>
        SetDomain(ScaleValue.ArrayFrom(domain).Select(JsDate.TimeFromDateTime).ToArray());

    /// <summary>Sets the domain to the given dates (JS <c>scale.domain(dates)</c>).</summary>
    public ScaleTime<TRange, TOutput> Domain(IEnumerable<JsDate> domain) =>
        SetDomain(ScaleValue.ArrayFrom(domain).Select(d => d.GetTime()).ToArray());

    /// <summary>Sets the domain to the given epoch milliseconds, rounded to integers (JS <c>Math.round(t)</c>).</summary>
    public ScaleTime<TRange, TOutput> Domain(IEnumerable<double> domain) =>
        SetDomain(ScaleValue.ArrayFrom(domain).Select(Js.Round).ToArray());

    /// <summary>Sets the domain to dynamically typed values: dates as their time, others as <c>Math.round(+t)</c>.</summary>
    public ScaleTime<TRange, TOutput> Domain(IEnumerable<object?> domain) =>
        SetDomain(ScaleValue.ArrayFrom(domain).Select(Number).ToArray());

    private ScaleTime<TRange, TOutput> SetDomain(double[] domain)
    {
        Core.Domain = domain;
        Core.Rescale();
        return this;
    }

    //   scale.ticks = function(interval) {
    //     var d = domain();
    //     return ticks(d[0], d[d.length - 1], interval == null ? 10 : interval);
    //   };
    /// <summary>
    /// Returns representative dates from the domain, approximately <paramref name="count"/> of them (default 10),
    /// at sensible calendar intervals (JS <c>scale.ticks(count)</c>), as <see cref="DateTimeKind.Utc"/> instants.
    /// </summary>
    public DateTime[] Ticks(double? count = null) => TicksJs(count).Select(d => d.ToDateTime()).ToArray();

    /// <summary>Returns the dates of the given interval within the domain (JS <c>scale.ticks(interval)</c>).</summary>
    public DateTime[] Ticks(TimeInterval interval) => TicksJs(interval).Select(d => d.ToDateTime()).ToArray();

    /// <summary>JS <c>scale.ticks(count)</c> returning <see cref="JsDate"/> objects.</summary>
    public JsDate[] TicksJs(double? count = null)
    {
        var d = Core.Domain;
        return [.. calendar.Ticker.Ticks(ScaleValue.At(d, 0), ScaleValue.At(d, d.Length - 1), count ?? 10)];
    }

    /// <summary>JS <c>scale.ticks(interval)</c> returning <see cref="JsDate"/> objects.</summary>
    public JsDate[] TicksJs(TimeInterval interval)
    {
        ArgumentNullException.ThrowIfNull(interval);
        var d = Core.Domain;
        return [.. calendar.Ticker.Ticks(ScaleValue.At(d, 0), ScaleValue.At(d, d.Length - 1), interval)];
    }

    //   scale.tickFormat = function(count, specifier) {
    //     return specifier == null ? tickFormat : format(specifier);
    //   };
    /// <summary>
    /// Returns a time format function suitable for displaying tick values (JS <c>scale.tickFormat(count, specifier)</c>).
    /// The count is ignored. Without a specifier, returns the default multi-scale format (e.g. "2011", "February",
    /// "Feb 06", "Wed 02", "11 AM", "11:59", ":09", ".123"), whose <c>ToString()</c> is the empty string.
    /// </summary>
    public TimeFormatter TickFormat(double? count = null, string? specifier = null) =>
        specifier == null ? calendar.TickFormat : calendar.Format(specifier);

    //   scale.nice = function(interval) {
    //     var d = domain();
    //     if (!interval || typeof interval.range !== "function") interval = tickInterval(d[0], d[d.length - 1], interval == null ? 10 : interval);
    //     return interval ? domain(nice(d, interval)) : scale;
    //   };
    /// <summary>
    /// Extends the domain so that it starts and ends on nice round values, using the tick interval for approximately
    /// <paramref name="count"/> ticks (default 10) (JS <c>scale.nice(count)</c>).
    /// </summary>
    public ScaleTime<TRange, TOutput> Nice(double? count = null)
    {
        var d = Core.Domain;
        var interval = calendar.Ticker.TickInterval(ScaleValue.At(d, 0), ScaleValue.At(d, d.Length - 1), count ?? 10);
        return interval != null ? NiceWith(interval) : this;
    }

    /// <summary>Extends the domain to the given time interval (e.g. <c>D3.TimeDay</c>, <c>D3.TimeWeek.Every(2)</c>) (JS <c>scale.nice(interval)</c>).</summary>
    public ScaleTime<TRange, TOutput> Nice(TimeInterval interval)
    {
        ArgumentNullException.ThrowIfNull(interval);
        return NiceWith(interval);
    }

    private ScaleTime<TRange, TOutput> NiceWith(TimeInterval interval) =>
        SetDomain(ScaleNice.Nice(Core.Domain, x => interval.Floor(x).GetTime(), x => interval.Ceil(x).GetTime()));

    //   scale.copy = function() {
    //     return copy(scale, calendar(ticks, tickInterval, year, month, week, day, hour, minute, second, format));
    //   };
    /// <inheritdoc />
    public override ScaleTime<TRange, TOutput> Copy() => CopyTo(new ScaleTime<TRange, TOutput>(calendar.Clone()));

    /// <summary>The scale as a function of dates.</summary>
    public static implicit operator Func<DateTime, TOutput>(ScaleTime<TRange, TOutput> scale) => scale.Invoke;

    // d3-zoom transform.rescaleX/rescaleY (Copy and Domain(IEnumerable<object?>) implement the interface implicitly).
    /// <summary>The range coerced with JS <c>+x</c>, as <c>invertX</c>/<c>invertY</c> do (for d3-zoom's rescaleX/rescaleY).</summary>
    IReadOnlyList<double> IZoomScale<ScaleTime<TRange, TOutput>>.Range() => ScaleZoom.Numbers(Core.Range);

    /// <summary>
    /// JS <c>scale.invert(value)</c> for d3-zoom's rescaleX/rescaleY: the boxed <see cref="DateTime"/> (Kind=Utc) of
    /// <see cref="Invert(double)"/>, or the <see cref="JsDate"/> of <see cref="InvertJs(double)"/> when the instant is
    /// not representable as a DateTime (an Invalid Date or outside years 1–9999), so that rescaling never throws.
    /// </summary>
    object? IZoomScale<ScaleTime<TRange, TOutput>>.Invert(double value)
    {
        var date = InvertJs(value);
        return date.ToDateTimeOrNull() is { } d ? d : date;
    }
}

public static partial class D3
{
    // export default function time() {
    //   return initRange.apply(calendar(timeTicks, timeTickInterval, timeYear, timeMonth, timeWeek, timeDay, timeHour, timeMinute, timeSecond, timeFormat).domain([new Date(2000, 0, 1), new Date(2000, 0, 2)]), arguments);
    // }
    private static ScaleTime<TRange, TOutput> NewScaleTime<TRange, TOutput>() =>
        new D3Net.ScaleTime<TRange, TOutput>(ScaleCalendar.Time()).Domain([new JsDate(2000, 0, 1), new JsDate(2000, 0, 2)]);

    /// <summary>
    /// Constructs a new time scale with the domain [2000-01-01, 2000-01-02] (local time), the unit range [0, 1], the
    /// default interpolator and clamping disabled (JS <c>d3.scaleTime()</c>).
    /// </summary>
    public static ScaleTime<double, double> ScaleTime() => NewScaleTime<double, double>();

    /// <summary>Constructs a time scale whose range values and outputs are of type T.</summary>
    public static ScaleTime<T, T> ScaleTime<T>() => NewScaleTime<T, T>();

    /// <summary>Constructs a time scale with range values of type TRange interpolated to TOutput.</summary>
    public static ScaleTime<TRange, TOutput> ScaleTime<TRange, TOutput>() => NewScaleTime<TRange, TOutput>();

    /// <summary>JS <c>d3.scaleTime(range)</c>.</summary>
    public static ScaleTime<double, double> ScaleTime(IEnumerable<double> range) => NewScaleTime<double, double>().Range(range);

    /// <summary>JS <c>d3.scaleTime(range)</c> with a range of strings.</summary>
    public static ScaleTime<string, string> ScaleTime(IEnumerable<string> range) => NewScaleTime<string, string>().Range(range);

    /// <summary>JS <c>d3.scaleTime(domain, range)</c>.</summary>
    public static ScaleTime<double, double> ScaleTime(IEnumerable<DateTime> domain, IEnumerable<double> range) =>
        NewScaleTime<double, double>().Range(range).Domain(domain);

    /// <summary>JS <c>d3.scaleTime(domain, range)</c> with a range of strings.</summary>
    public static ScaleTime<string, string> ScaleTime(IEnumerable<DateTime> domain, IEnumerable<string> range) =>
        NewScaleTime<string, string>().Range(range).Domain(domain);
}
