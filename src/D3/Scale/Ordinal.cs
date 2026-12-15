// Port of d3-scale/src/ordinal.js
namespace D3Net;

/// <summary>
/// The type of the special value <see cref="D3.ScaleImplicit"/> (JS <c>Symbol("implicit")</c>): an ordinal scale
/// whose unknown value is implicit adds unknown inputs to its domain.
/// </summary>
public sealed class ScaleImplicit
{
    internal static readonly ScaleImplicit Instance = new();

    private ScaleImplicit() { }

    /// <summary>"Symbol(implicit)", as JS <c>String(scaleImplicit)</c>.</summary>
    public override string ToString() => "Symbol(implicit)";
}

/// <summary>
/// The unknown value of an ordinal scale: either <see cref="D3.ScaleImplicit"/> (<see cref="IsImplicit"/>) or a range
/// value. Implicitly converts from a range value and from <see cref="D3.ScaleImplicit"/>.
/// </summary>
public readonly struct OrdinalUnknown<TRange> : IEquatable<OrdinalUnknown<TRange>>
{
    private OrdinalUnknown(bool isImplicit, TRange value)
    {
        IsImplicit = isImplicit;
        Value = value;
    }

    /// <summary>The implicit unknown (<see cref="D3.ScaleImplicit"/>).</summary>
    public static OrdinalUnknown<TRange> Implicit => new(true, ScaleValue.Undefined<TRange>());

    /// <summary>True when this is <see cref="D3.ScaleImplicit"/>.</summary>
    public bool IsImplicit { get; }

    /// <summary>The explicit unknown value (JS undefined when <see cref="IsImplicit"/>).</summary>
    public TRange Value { get; }

    /// <summary>An explicit unknown value.</summary>
    public static OrdinalUnknown<TRange> Of(TRange value) => new(false, value);

    /// <summary>An explicit unknown value.</summary>
    public static implicit operator OrdinalUnknown<TRange>(TRange value) => new(false, value);

    /// <summary>The implicit unknown.</summary>
    public static implicit operator OrdinalUnknown<TRange>(ScaleImplicit _) => Implicit;

    /// <inheritdoc />
    public bool Equals(OrdinalUnknown<TRange> other) =>
        IsImplicit == other.IsImplicit && (IsImplicit || EqualityComparer<TRange>.Default.Equals(Value, other.Value));

    /// <summary>Equal to another <see cref="OrdinalUnknown{TRange}"/>, to <see cref="D3.ScaleImplicit"/> when implicit, or to the explicit value.</summary>
    public override bool Equals(object? obj) => obj switch
    {
        OrdinalUnknown<TRange> u => Equals(u),
        ScaleImplicit => IsImplicit,
        _ => !IsImplicit && Equals(Value, obj)
    };

    /// <inheritdoc />
    public override int GetHashCode() => IsImplicit ? 1 : Value?.GetHashCode() ?? 0;

    /// <summary>"Symbol(implicit)" or the value's string.</summary>
    public override string ToString() => IsImplicit ? "Symbol(implicit)" : Value?.ToString() ?? "undefined";

    /// <summary>Equality.</summary>
    public static bool operator ==(OrdinalUnknown<TRange> a, OrdinalUnknown<TRange> b) => a.Equals(b);

    /// <summary>Inequality.</summary>
    public static bool operator !=(OrdinalUnknown<TRange> a, OrdinalUnknown<TRange> b) => !a.Equals(b);
}

/// <summary>
/// An ordinal scale (JS <c>d3.scaleOrdinal</c>): a discrete domain of <typeparamref name="TDomain"/> values (compared
/// with JS <c>InternMap</c> semantics: by primitive value, dates by time) mapped to a discrete range of
/// <typeparamref name="TRange"/> values. Unknown inputs are implicitly added to the domain unless an explicit
/// <see cref="Unknown(TRange)"/> is set.
/// </summary>
public sealed class ScaleOrdinal<TDomain, TRange>
{
    // export const implicit = Symbol("implicit");
    //
    // export default function ordinal() {
    //   var index = new InternMap(),
    //       domain = [],
    //       range = [],
    //       unknown = implicit;
    private InternMap<TDomain, int> index = new();
    private List<TDomain> domain = [];
    private TRange[] range = [];
    private OrdinalUnknown<TRange> unknown = OrdinalUnknown<TRange>.Implicit;

    internal ScaleOrdinal() { }

    //   function scale(d) {
    //     let i = index.get(d);
    //     if (i === undefined) {
    //       if (unknown !== implicit) return unknown;
    //       index.set(d, i = domain.push(d) - 1);
    //     }
    //     return range[i % range.length];
    //   }
    /// <summary>
    /// Given a value in the input domain, returns the corresponding value in the output range (JS <c>scale(value)</c>).
    /// If the value is not in the domain and the unknown is implicit, the value is added to the domain. With an empty
    /// range the result is JS undefined (NaN for double, null for reference types).
    /// </summary>
    public TRange Invoke(TDomain value)
    {
        if (!index.TryGetValue(value, out var i))
        {
            if (!unknown.IsImplicit) return unknown.Value;
            domain.Add(value);
            index.Set(value, i = domain.Count - 1);
        }
        return range.Length == 0 ? ScaleValue.Undefined<TRange>() : range[i % range.Length];
    }

    //   scale.domain = function(_) {
    //     if (!arguments.length) return domain.slice();
    //     domain = [], index = new InternMap();
    //     for (const value of _) {
    //       if (index.has(value)) continue;
    //       index.set(value, domain.push(value) - 1);
    //     }
    //     return scale;
    //   };
    /// <summary>Returns a copy of the domain (JS <c>scale.domain()</c>).</summary>
    public TDomain[] Domain() => [.. domain];

    /// <summary>
    /// Sets the domain to the given values; the first element maps to the first element in the range, and so on.
    /// Duplicates (by primitive value) are ignored (JS <c>scale.domain(domain)</c>).
    /// </summary>
    public ScaleOrdinal<TDomain, TRange> Domain(IEnumerable<TDomain> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        domain = [];
        index = new InternMap<TDomain, int>();
        foreach (var value in values)
        {
            if (index.Has(value)) continue;
            domain.Add(value);
            index.Set(value, domain.Count - 1);
        }
        return this;
    }

    //   scale.range = function(_) {
    //     return arguments.length ? (range = Array.from(_), scale) : range.slice();
    //   };
    /// <summary>Returns a copy of the range (JS <c>scale.range()</c>).</summary>
    public TRange[] Range() => (TRange[])range.Clone();

    /// <summary>Sets the range (JS <c>scale.range(range)</c>); recycled if shorter than the domain.</summary>
    public ScaleOrdinal<TDomain, TRange> Range(IEnumerable<TRange> range)
    {
        this.range = ScaleValue.ArrayFrom(range);
        return this;
    }

    //   scale.unknown = function(_) {
    //     return arguments.length ? (unknown = _, scale) : unknown;
    //   };
    /// <summary>Returns the unknown value (default <see cref="D3.ScaleImplicit"/>) (JS <c>scale.unknown()</c>).</summary>
    public OrdinalUnknown<TRange> Unknown() => unknown;

    /// <summary>Sets the output value for unknown inputs; this disables implicit domain growth (JS <c>scale.unknown(value)</c>).</summary>
    // Preferred over Unknown(OrdinalUnknown<TRange>) so that, when TRange is object?, Unknown("gray") is not ambiguous.
    [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
    public ScaleOrdinal<TDomain, TRange> Unknown(TRange value)
    {
        unknown = OrdinalUnknown<TRange>.Of(value);
        return this;
    }

    /// <summary>Sets the unknown value to <see cref="D3.ScaleImplicit"/>: unknown inputs are added to the domain.</summary>
    // Above Unknown(TRange)'s priority, so that Unknown(D3.ScaleImplicit) still binds here when TRange is object?.
    [System.Runtime.CompilerServices.OverloadResolutionPriority(2)]
    public ScaleOrdinal<TDomain, TRange> Unknown(ScaleImplicit value)
    {
        ArgumentNullException.ThrowIfNull(value);
        unknown = OrdinalUnknown<TRange>.Implicit;
        return this;
    }

    /// <summary>Sets the unknown value (implicit or explicit).</summary>
    public ScaleOrdinal<TDomain, TRange> Unknown(OrdinalUnknown<TRange> value)
    {
        unknown = value;
        return this;
    }

    //   scale.copy = function() {
    //     return ordinal(domain, range).unknown(unknown);
    //   };
    /// <summary>Returns an exact copy of this scale.</summary>
    public ScaleOrdinal<TDomain, TRange> Copy() => new ScaleOrdinal<TDomain, TRange>().Range(range).Domain(domain).Unknown(unknown);

    /// <summary>The scale as a function.</summary>
    public static implicit operator Func<TDomain, TRange>(ScaleOrdinal<TDomain, TRange> scale) => scale.Invoke;
}

public static partial class D3
{
    /// <summary>
    /// The special value for <c>ordinal.Unknown(…)</c> that enables implicit domain construction (JS
    /// <c>d3.scaleImplicit</c>).
    /// </summary>
    public static ScaleImplicit ScaleImplicit => D3Net.ScaleImplicit.Instance;

    //   initRange.apply(scale, arguments);

    /// <summary>
    /// Constructs a new ordinal scale with an empty domain and range, with dynamically typed (JS-like) domain and range
    /// values (JS <c>d3.scaleOrdinal()</c>).
    /// </summary>
    public static ScaleOrdinal<object?, object?> ScaleOrdinal() => new();

    /// <summary>Constructs a new ordinal scale with domain values of type TDomain and range values of type TRange.</summary>
    public static ScaleOrdinal<TDomain, TRange> ScaleOrdinal<TDomain, TRange>() => new();

    /// <summary>JS <c>d3.scaleOrdinal(range)</c>.</summary>
    public static ScaleOrdinal<TDomain, TRange> ScaleOrdinal<TDomain, TRange>(IEnumerable<TRange> range) =>
        new D3Net.ScaleOrdinal<TDomain, TRange>().Range(range);

    /// <summary>JS <c>d3.scaleOrdinal(domain, range)</c>.</summary>
    public static ScaleOrdinal<TDomain, TRange> ScaleOrdinal<TDomain, TRange>(IEnumerable<TDomain> domain, IEnumerable<TRange> range) =>
        new D3Net.ScaleOrdinal<TDomain, TRange>().Range(range).Domain(domain);
}
