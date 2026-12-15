// Port of d3-scale/src/identity.js
namespace D3Net;

/// <summary>
/// An identity scale (JS <c>d3.scaleIdentity</c>): a special case of a linear scale where the domain and range are
/// identical; the scale and its invert method are thus the identity function. Useful for pixel coordinates (e.g.
/// with an axis). Outputs are numbers; undefined/NaN input returns <see cref="Unknown()"/> (default NaN = JS
/// undefined).
/// </summary>
public sealed class ScaleIdentity : IZoomScale<ScaleIdentity>
{
    // export default function identity(domain) {
    //   var unknown;
    private double[] domain;
    private double unknown = double.NaN;

    internal ScaleIdentity(double[] domain) => this.domain = domain;

    //   function scale(x) {
    //     return x == null || isNaN(x = +x) ? unknown : x;
    //   }
    /// <summary>Returns the given value (JS <c>scale(value)</c>); NaN returns <see cref="Unknown()"/>.</summary>
    public double Invoke(double value) => double.IsNaN(value) ? unknown : value;

    /// <summary>Returns <c>+value</c> (JS coercion); null and values coercing to NaN return <see cref="Unknown()"/>.</summary>
    public double Invoke(object? value) => value is null ? unknown : Invoke(ScaleValue.ToNumber(value));

    //   scale.invert = scale;
    /// <summary>Returns the given value (JS <c>scale.invert(value)</c>, the same function as the scale).</summary>
    public double Invert(double value) => Invoke(value);

    /// <summary>Returns <c>+value</c> (JS <c>scale.invert(value)</c>, the same function as the scale).</summary>
    public double Invert(object? value) => Invoke(value);

    //   scale.domain = scale.range = function(_) {
    //     return arguments.length ? (domain = Array.from(_, number), scale) : domain.slice();
    //   };
    /// <summary>Returns a copy of the domain (the same as the range) (JS <c>scale.domain()</c>).</summary>
    public double[] Domain() => (double[])domain.Clone();

    /// <summary>Sets the domain and range to the given numbers (JS <c>scale.domain(domain)</c>).</summary>
    public ScaleIdentity Domain(IEnumerable<double> domain)
    {
        this.domain = ScaleValue.ArrayFrom(domain);
        return this;
    }

    /// <summary>Sets the domain and range, coercing each value with JS <c>+x</c>.</summary>
    public ScaleIdentity Domain(IEnumerable<object?> domain)
    {
        this.domain = ScaleValue.Numbers(domain);
        return this;
    }

    /// <summary>Returns a copy of the range (the same as the domain) (JS <c>scale.range()</c>).</summary>
    public double[] Range() => Domain();

    /// <summary>Sets the domain and range (JS <c>scale.range(range)</c>, the same function as <c>domain</c>).</summary>
    public ScaleIdentity Range(IEnumerable<double> range) => Domain(range);

    /// <summary>Sets the domain and range, coercing each value with JS <c>+x</c>.</summary>
    public ScaleIdentity Range(IEnumerable<object?> range) => Domain(range);

    //   scale.unknown = function(_) {
    //     return arguments.length ? (unknown = _, scale) : unknown;
    //   };
    /// <summary>Returns the output for undefined/NaN input (default NaN = JS undefined) (JS <c>scale.unknown()</c>).</summary>
    public double Unknown() => unknown;

    /// <summary>Sets the output for undefined/NaN input (JS <c>scale.unknown(value)</c>).</summary>
    public ScaleIdentity Unknown(double value)
    {
        unknown = value;
        return this;
    }

    //   scale.copy = function() {
    //     return identity(domain).unknown(unknown);
    //   };
    /// <summary>Returns an exact copy of this scale.</summary>
    public ScaleIdentity Copy() => new ScaleIdentity((double[])domain.Clone()).Unknown(unknown);

    //   return linearish(scale);
    /// <summary>Returns approximately count representative values from the domain (JS <c>identity.ticks(count)</c>).</summary>
    public double[] Ticks(double? count = null) => ScaleLinearish.Ticks(domain, count);

    /// <summary>Returns a number format function suitable for displaying a tick value (JS <c>identity.tickFormat(count, specifier)</c>).</summary>
    public NumberFormat TickFormat(double? count = null, string? specifier = null) => ScaleLinearish.TickFormat(domain, count, specifier);

    /// <summary>Extends the domain so that it starts and ends on nice round values (JS <c>identity.nice(count)</c>).</summary>
    public ScaleIdentity Nice(double? count = null)
    {
        var d = ScaleLinearish.Nice(Domain(), count);
        return d is null ? this : Domain(d);
    }

    /// <summary>The scale as a function.</summary>
    public static implicit operator Func<double, double>(ScaleIdentity scale) => scale.Invoke;

    // d3-zoom transform.rescaleX/rescaleY (Copy and Domain(IEnumerable<object?>) implement the interface implicitly).
    /// <summary>The range (for d3-zoom's rescaleX/rescaleY).</summary>
    IReadOnlyList<double> IZoomScale<ScaleIdentity>.Range() => Range();

    /// <summary>The boxed <see cref="Invert(double)"/> (for d3-zoom's rescaleX/rescaleY).</summary>
    object? IZoomScale<ScaleIdentity>.Invert(double value) => Invert(value);
}

public static partial class D3
{
    //   domain = arguments.length ? Array.from(domain, number) : [0, 1];

    /// <summary>Constructs a new identity scale with the domain and range [0, 1] (JS <c>d3.scaleIdentity()</c>).</summary>
    public static ScaleIdentity ScaleIdentity() => new([0, 1]);

    /// <summary>Constructs a new identity scale with the specified domain and range (JS <c>d3.scaleIdentity(range)</c>).</summary>
    public static ScaleIdentity ScaleIdentity(IEnumerable<double> range) => new(ScaleValue.ArrayFrom(range));

    /// <summary>JS <c>d3.scaleIdentity(range)</c>, coercing each value with <c>+x</c>.</summary>
    public static ScaleIdentity ScaleIdentity(IEnumerable<object?> range) => new(ScaleValue.Numbers(range));
}
