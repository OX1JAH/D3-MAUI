// Port of d3-time/src/interval.js
namespace D3Net;

/// <summary>
/// A time interval (d3 <c>timeInterval</c>): a calendar unit such as hours, days or months, with methods to floor,
/// ceil, round and offset dates and to generate ranges. Returned by <see cref="D3.TimeInterval(Action{JsDate}, Action{JsDate, double})"/>,
/// by <see cref="Filter(Func{JsDate, bool})"/>, and by <c>Every</c> on some intervals.
/// <para>
/// Every method has three overloads: <see cref="DateTime"/> (inputs of any Kind, see <see cref="JsDate"/>; results are
/// <c>Kind == Utc</c> instants; throws <see cref="ArgumentOutOfRangeException"/> if a result is an Invalid Date or
/// outside years 1–9999), <see cref="JsDate"/> (exact JS semantics over the full JS range, NaN = Invalid Date) and
/// <c>double</c> (a JS number coerced to a date, i.e. epoch milliseconds; results are JsDate).
/// </para>
/// </summary>
public class TimeInterval
{
    private protected readonly Action<JsDate> floori;
    private protected readonly Action<JsDate, double> offseti;

    internal TimeInterval(Action<JsDate> floori, Action<JsDate, double> offseti)
    {
        this.floori = floori;
        this.offseti = offseti;
    }

    // ---- interval(date) ------------------------------------------------------------------------------------------

    /// <summary>JS <c>interval()</c>: equivalent to <c>Floor(new Date)</c> (now).</summary>
    public DateTime Invoke() => Floor(new JsDate()).ToDateTime();

    /// <summary>JS <c>interval(date)</c>: an alias for <see cref="Floor(DateTime)"/>.</summary>
    public DateTime Invoke(DateTime date) => Floor(date);

    /// <summary>JS <c>interval(date)</c>: an alias for <see cref="Floor(JsDate)"/>.</summary>
    public JsDate Invoke(JsDate date) => Floor(date);

    /// <summary>JS <c>interval(date)</c>: an alias for <see cref="Floor(double)"/>.</summary>
    public JsDate Invoke(double date) => Floor(date);

    // ---- floor ---------------------------------------------------------------------------------------------------

    /// <summary>
    /// Returns a new date representing the latest interval boundary date before or equal to <paramref name="date"/>.
    /// </summary>
    public JsDate Floor(double date)
    {
        var d = new JsDate(date);
        floori(d);
        return d;
    }

    /// <inheritdoc cref="Floor(double)"/>
    public JsDate Floor(JsDate date) => Floor(date.GetTime());

    /// <inheritdoc cref="Floor(double)"/>
    public DateTime Floor(DateTime date) => Floor(JsDate.TimeFromDateTime(date)).ToDateTime();

    // ---- ceil ----------------------------------------------------------------------------------------------------

    /// <summary>
    /// Returns a new date representing the earliest interval boundary date after or equal to <paramref name="date"/>.
    /// </summary>
    public JsDate Ceil(double date)
    {
        var d = new JsDate(date - 1);
        floori(d);
        offseti(d, 1);
        floori(d);
        return d;
    }

    /// <inheritdoc cref="Ceil(double)"/>
    public JsDate Ceil(JsDate date) => Ceil(date.GetTime());

    /// <inheritdoc cref="Ceil(double)"/>
    public DateTime Ceil(DateTime date) => Ceil(JsDate.TimeFromDateTime(date)).ToDateTime();

    // ---- round ---------------------------------------------------------------------------------------------------

    /// <summary>
    /// Returns a new date representing the closest interval boundary date to <paramref name="date"/> (ties go to
    /// the ceiling).
    /// </summary>
    public JsDate Round(double date)
    {
        JsDate d0 = Invoke(date), d1 = Ceil(date);
        return date - d0 < d1 - date ? d0 : d1;
    }

    /// <inheritdoc cref="Round(double)"/>
    public JsDate Round(JsDate date) => Round(date.GetTime());

    /// <inheritdoc cref="Round(double)"/>
    public DateTime Round(DateTime date) => Round(JsDate.TimeFromDateTime(date)).ToDateTime();

    // ---- offset --------------------------------------------------------------------------------------------------

    /// <summary>
    /// Returns a new date equal to <paramref name="date"/> plus <paramref name="step"/> intervals (default 1; floored;
    /// may be negative). The date is not floored first.
    /// </summary>
    public JsDate Offset(double date, double? step = null)
    {
        var d = new JsDate(date);
        offseti(d, step == null ? 1 : Math.Floor(step.Value));
        return d;
    }

    /// <inheritdoc cref="Offset(double, double?)"/>
    public JsDate Offset(JsDate date, double? step = null) => Offset(date.GetTime(), step);

    /// <inheritdoc cref="Offset(double, double?)"/>
    public DateTime Offset(DateTime date, double? step = null) => Offset(JsDate.TimeFromDateTime(date), step).ToDateTime();

    // ---- range ---------------------------------------------------------------------------------------------------

    /// <summary>
    /// Returns every interval boundary after or equal to <paramref name="start"/> (inclusive) and before
    /// <paramref name="stop"/> (exclusive); with <paramref name="step"/> (floored), every step-th boundary.
    /// Empty when start ≥ stop, step is not positive, or a date is invalid.
    /// </summary>
    public List<JsDate> Range(double start, double stop, double? step = null)
    {
        var range = new List<JsDate>();
        var s = Ceil(start);
        var st = step == null ? 1 : Math.Floor(step.Value);
        if (!(s < stop) || !(st > 0)) return range; // also handles Invalid Date
        JsDate previous;
        do
        {
            range.Add(previous = new JsDate(s.GetTime()));
            offseti(s, st);
            floori(s);
        }
        while (previous < s && s < stop);
        return range;
    }

    /// <inheritdoc cref="Range(double, double, double?)"/>
    public List<JsDate> Range(JsDate start, JsDate stop, double? step = null) => Range(start.GetTime(), stop.GetTime(), step);

    /// <inheritdoc cref="Range(double, double, double?)"/>
    public List<DateTime> Range(DateTime start, DateTime stop, double? step = null)
        => Range(JsDate.TimeFromDateTime(start), JsDate.TimeFromDateTime(stop), step).ConvertAll(d => d.ToDateTime());

    // ---- filter --------------------------------------------------------------------------------------------------

    /// <summary>
    /// Returns a new interval that is a filtered subset of this interval using <paramref name="test"/>, which is
    /// passed the (live) candidate date and returns true if it belongs to the subset. The result has no
    /// <c>Count</c>/<c>Every</c>.
    /// </summary>
    public TimeInterval Filter(Func<JsDate, bool> test)
    {
        return new TimeInterval(date =>
        {
            if (date.IsValid) // JS: if (date >= date)
            {
                while (true)
                {
                    floori(date);
                    if (test(date)) break;
                    date.SetTime(date - 1);
                }
            }
        }, (date, step) =>
        {
            if (date.IsValid) // JS: if (date >= date)
            {
                if (step < 0)
                {
                    while (++step <= 0)
                    {
                        do offseti(date, -1); while (!test(date));
                    }
                }
                else
                {
                    while (--step >= 0)
                    {
                        do offseti(date, +1); while (!test(date));
                    }
                }
            }
        });
    }

    /// <summary>
    /// <see cref="Filter(Func{JsDate, bool})"/> with a test on <see cref="DateTime"/> values (<c>Kind == Utc</c>
    /// instants; use the JsDate overload to read local calendar fields such as <c>d.GetDate()</c>).
    /// </summary>
    public TimeInterval Filter(Func<DateTime, bool> test) => Filter((JsDate d) => test(d.ToDateTime()));
}

/// <summary>
/// A <see cref="TimeInterval"/> created with a <c>count</c> function (all the built-in intervals): it also has
/// <see cref="Count(DateTime, DateTime)"/> and <see cref="Every(double)"/>.
/// </summary>
public class CountableTimeInterval : TimeInterval
{
    private readonly Func<JsDate, JsDate, double> counti;
    private readonly Func<JsDate, double>? field;

    // JS replaces interval.every on some intervals (millisecond, timeYear, utcYear) with an optimized version.
    internal Func<double, TimeInterval?>? EveryOverride { get; set; }

    internal CountableTimeInterval(Action<JsDate> floori, Action<JsDate, double> offseti,
        Func<JsDate, JsDate, double> count, Func<JsDate, double>? field)
        : base(floori, offseti)
    {
        counti = count;
        this.field = field;
    }

    /// <summary>
    /// Returns the number of interval boundaries after <paramref name="start"/> (exclusive) and before or equal to
    /// <paramref name="end"/> (inclusive). Both dates are floored first.
    /// </summary>
    public double Count(double start, double end)
    {
        JsDate t0 = new(start), t1 = new(end);
        floori(t0);
        floori(t1);
        return Math.Floor(counti(t0, t1));
    }

    /// <inheritdoc cref="Count(double, double)"/>
    public double Count(JsDate start, JsDate end) => Count(start.GetTime(), end.GetTime());

    /// <inheritdoc cref="Count(double, double)"/>
    public double Count(DateTime start, DateTime end) => Count(JsDate.TimeFromDateTime(start), JsDate.TimeFromDateTime(end));

    /// <summary>
    /// Returns a filtered view of this interval representing every <paramref name="step"/>-th date (floored); the
    /// meaning of "every" depends on the interval's field (e.g. <c>TimeDay.Every(2)</c> gives the 1st, 3rd, 5th… of
    /// each month). Returns null if step is not finite or not positive, and this interval if step is 1.
    /// </summary>
    public TimeInterval? Every(double step)
    {
        if (EveryOverride != null) return EveryOverride(step);
        step = Math.Floor(step);
        return !double.IsFinite(step) || !(step > 0) ? null
            : !(step > 1) ? this
            : Filter(field != null
                ? (JsDate d) => field(d) % step == 0
                : (JsDate d) => Count(0, d) % step == 0);
    }
}

public static partial class D3
{
    /// <summary>
    /// Constructs a new custom interval given the specified <paramref name="floor"/> and <paramref name="offset"/>
    /// functions. <c>floor(date)</c> must set the given (mutable) date to the latest interval boundary before or equal
    /// to it; <c>offset(date, step)</c> must advance it by the given integer number of intervals (possibly negative).
    /// The result has no <c>Count</c>/<c>Every</c>.
    /// </summary>
    public static D3Net.TimeInterval TimeInterval(Action<JsDate> floor, Action<JsDate, double> offset)
    {
        ArgumentNullException.ThrowIfNull(floor);
        ArgumentNullException.ThrowIfNull(offset);
        return new D3Net.TimeInterval(floor, offset);
    }

    /// <summary>
    /// Constructs a new custom countable interval: as <see cref="TimeInterval(Action{JsDate}, Action{JsDate, double})"/>
    /// plus <paramref name="count"/>(start, end) returning the number of boundaries between two already-floored dates,
    /// and the optional <paramref name="field"/>(date) used by <see cref="CountableTimeInterval.Every"/> (when absent,
    /// every uses the count since the UNIX epoch).
    /// </summary>
    public static CountableTimeInterval TimeInterval(Action<JsDate> floor, Action<JsDate, double> offset,
        Func<JsDate, JsDate, double> count, Func<JsDate, double>? field = null)
    {
        ArgumentNullException.ThrowIfNull(floor);
        ArgumentNullException.ThrowIfNull(offset);
        ArgumentNullException.ThrowIfNull(count);
        return new CountableTimeInterval(floor, offset, count, field);
    }
}
