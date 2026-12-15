// Port of d3-scale/src/radial.js
namespace D3Net;

/// <summary>
/// A radial scale (JS <c>d3.scaleRadial</c>): a variant of a linear scale where the range is internally squared so
/// that an input value corresponds linearly to the squared output value (useful when the range is a radius and
/// area should be proportional to the data). Outputs are numbers; undefined/NaN results return
/// <see cref="Unknown()"/> (default NaN = JS undefined).
/// </summary>
public sealed class ScaleRadial : IZoomScale<ScaleRadial>
{
    // function square(x) {
    //   return Math.sign(x) * x * x;
    // }
    private static double Square(double x) => Js.Sign(x) * x * x;

    // function unsquare(x) {
    //   return Math.sign(x) * Math.sqrt(Math.abs(x));
    // }
    private static double Unsquare(double x) => Js.Sign(x) * Js.Sqrt(Math.Abs(x));

    // export default function radial() {
    //   var squared = continuous(),
    //       range = [0, 1],
    //       round = false,
    //       unknown;
    private readonly ScaleLinear<double, double> squared = new();
    private double[] range = [0, 1];
    private bool round;
    private double unknown = double.NaN;

    internal ScaleRadial() { }

    //   function scale(x) {
    //     var y = unsquare(squared(x));
    //     return isNaN(y) ? unknown : round ? Math.round(y) : y;
    //   }
    /// <summary>Maps a domain value to the range (JS <c>scale(value)</c>); NaN results return <see cref="Unknown()"/>.</summary>
    public double Invoke(double value) => Result(Unsquare(squared.Invoke(value)));

    /// <summary>Like <see cref="Invoke(double)"/> with JS coercion of the input (null = undefined).</summary>
    public double Invoke(object? value) => Result(Unsquare(squared.Invoke(value)));

    private double Result(double y) => double.IsNaN(y) ? unknown : round ? Js.Round(y) : y;

    //   scale.invert = function(y) {
    //     return squared.invert(square(y));
    //   };
    /// <summary>Given a value from the range, returns the corresponding value from the domain (JS <c>scale.invert(value)</c>).</summary>
    public double Invert(double value) => squared.Invert(Square(value));

    /// <summary>Like <see cref="Invert(double)"/> with JS coercion of the input.</summary>
    public double Invert(object? value) => squared.Invert(Square(ScaleValue.ToNumber(value)));

    //   scale.domain = function(_) {
    //     return arguments.length ? (squared.domain(_), scale) : squared.domain();
    //   };
    /// <summary>Returns a copy of the domain (JS <c>scale.domain()</c>).</summary>
    public double[] Domain() => squared.Domain();

    /// <summary>Sets the domain (JS <c>scale.domain(domain)</c>).</summary>
    public ScaleRadial Domain(IEnumerable<double> domain)
    {
        squared.Domain(domain);
        return this;
    }

    /// <summary>Sets the domain, coercing each value with JS <c>+x</c>.</summary>
    public ScaleRadial Domain(IEnumerable<object?> domain)
    {
        squared.Domain(domain);
        return this;
    }

    //   scale.range = function(_) {
    //     return arguments.length ? (squared.range((range = Array.from(_, number)).map(square)), scale) : range.slice();
    //   };
    /// <summary>Returns a copy of the range (JS <c>scale.range()</c>).</summary>
    public double[] Range() => (double[])range.Clone();

    /// <summary>Sets the range (JS <c>scale.range(range)</c>).</summary>
    public ScaleRadial Range(IEnumerable<double> range)
    {
        squared.Range((this.range = ScaleValue.ArrayFrom(range)).Select(Square));
        return this;
    }

    /// <summary>Sets the range, coercing each value with JS <c>+x</c>.</summary>
    public ScaleRadial Range(IEnumerable<object?> range)
    {
        squared.Range((this.range = ScaleValue.Numbers(range)).Select(Square));
        return this;
    }

    //   scale.rangeRound = function(_) {
    //     return scale.range(_).round(true);
    //   };
    /// <summary>Sets the range and enables rounding (JS <c>scale.rangeRound(range)</c>).</summary>
    public ScaleRadial RangeRound(IEnumerable<double> range) => Range(range).Round(true);

    /// <summary>Sets the range (coerced with <c>+x</c>) and enables rounding.</summary>
    public ScaleRadial RangeRound(IEnumerable<object?> range) => Range(range).Round(true);

    //   scale.round = function(_) {
    //     return arguments.length ? (round = !!_, scale) : round;
    //   };
    /// <summary>Returns whether rounding is enabled (JS <c>scale.round()</c>).</summary>
    public bool Round() => round;

    /// <summary>Enables or disables rounding of the output (JS <c>scale.round(round)</c>).</summary>
    public ScaleRadial Round(bool round)
    {
        this.round = round;
        return this;
    }

    //   scale.clamp = function(_) {
    //     return arguments.length ? (squared.clamp(_), scale) : squared.clamp();
    //   };
    /// <summary>Returns whether clamping is enabled (JS <c>scale.clamp()</c>).</summary>
    public bool Clamp() => squared.Clamp();

    /// <summary>Enables or disables clamping (JS <c>scale.clamp(clamp)</c>).</summary>
    public ScaleRadial Clamp(bool clamp)
    {
        squared.Clamp(clamp);
        return this;
    }

    /// <summary>
    /// Like <see cref="Clamp(bool)"/> with a dynamically typed flag, coerced with JS truthiness (JS <c>scale.clamp("true")</c>,
    /// <c>clamp(1)</c>, <c>clamp("")</c>, <c>clamp(null)</c>…: <c>squared.clamp(_)</c>).
    /// </summary>
    public ScaleRadial Clamp(object? clamp) => Clamp(Js.Truthy(clamp));

    //   scale.unknown = function(_) {
    //     return arguments.length ? (unknown = _, scale) : unknown;
    //   };
    /// <summary>Returns the output for undefined/NaN input (default NaN = JS undefined) (JS <c>scale.unknown()</c>).</summary>
    public double Unknown() => unknown;

    /// <summary>Sets the output for undefined/NaN input (JS <c>scale.unknown(value)</c>).</summary>
    public ScaleRadial Unknown(double value)
    {
        unknown = value;
        return this;
    }

    //   scale.copy = function() {
    //     return radial(squared.domain(), range)
    //         .round(round)
    //         .clamp(squared.clamp())
    //         .unknown(unknown);
    //   };
    /// <summary>Returns an exact copy of this scale.</summary>
    public ScaleRadial Copy() => D3.ScaleRadial(squared.Domain(), range)
        .Round(round)
        .Clamp(squared.Clamp())
        .Unknown(unknown);

    //   initRange.apply(scale, arguments);
    //   return linearish(scale);
    /// <summary>Returns approximately count representative values from the domain (JS <c>radial.ticks(count)</c>).</summary>
    public double[] Ticks(double? count = null) => ScaleLinearish.Ticks(squared.Domain(), count);

    /// <summary>Returns a number format function suitable for displaying a tick value (JS <c>radial.tickFormat(count, specifier)</c>).</summary>
    public NumberFormat TickFormat(double? count = null, string? specifier = null) => ScaleLinearish.TickFormat(squared.Domain(), count, specifier);

    /// <summary>Extends the domain so that it starts and ends on nice round values (JS <c>radial.nice(count)</c>).</summary>
    public ScaleRadial Nice(double? count = null)
    {
        var d = ScaleLinearish.Nice(Domain(), count);
        return d is null ? this : Domain(d);
    }

    /// <summary>The scale as a function.</summary>
    public static implicit operator Func<double, double>(ScaleRadial scale) => scale.Invoke;

    // d3-zoom transform.rescaleX/rescaleY (Copy and Domain(IEnumerable<object?>) implement the interface implicitly).
    /// <summary>The range (for d3-zoom's rescaleX/rescaleY).</summary>
    IReadOnlyList<double> IZoomScale<ScaleRadial>.Range() => Range();

    /// <summary>The boxed <see cref="Invert(double)"/> (for d3-zoom's rescaleX/rescaleY).</summary>
    object? IZoomScale<ScaleRadial>.Invert(double value) => Invert(value);
}

public static partial class D3
{
    /// <summary>Constructs a new radial scale with the domain [0, 1] and range [0, 1] (JS <c>d3.scaleRadial()</c>).</summary>
    public static ScaleRadial ScaleRadial() => new();

    /// <summary>JS <c>d3.scaleRadial(range)</c>.</summary>
    public static ScaleRadial ScaleRadial(IEnumerable<double> range) => new D3Net.ScaleRadial().Range(range);

    /// <summary>JS <c>d3.scaleRadial(domain, range)</c>.</summary>
    public static ScaleRadial ScaleRadial(IEnumerable<double> domain, IEnumerable<double> range) =>
        new D3Net.ScaleRadial().Range(range).Domain(domain);
}
