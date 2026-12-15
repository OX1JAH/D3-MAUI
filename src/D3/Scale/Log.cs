// Port of d3-scale/src/log.js
namespace D3Net;

/// <summary>The module-level functions of log.js and the JS <c>loggish(transform)</c> mixin state.</summary>
internal sealed class ScaleLoggish
{
    // function transformLog(x) { return Math.log(x); }
    public static double TransformLog(double x) => Js.Log(x);

    // function transformExp(x) { return Math.exp(x); }
    public static double TransformExp(double x) => Js.Exp(x);

    // function transformLogn(x) { return -Math.log(-x); }
    public static double TransformLogn(double x) => -Js.Log(-x);

    // function transformExpn(x) { return -Math.exp(-x); }
    public static double TransformExpn(double x) => -Js.Exp(-x);

    // function pow10(x) {
    //   return isFinite(x) ? +("1e" + x) : x < 0 ? 0 : x;
    // }
    public static double Pow10(double x) => double.IsFinite(x) ? Js.ToNumber("1e" + Js.NumberToString(x)) : x < 0 ? 0 : x;

    // function powp(base) {
    //   return base === 10 ? pow10
    //       : base === Math.E ? Math.exp
    //       : x => Math.pow(base, x);
    // }
    public static Func<double, double> Powp(double @base) =>
        @base == 10 ? Pow10
        : @base == Math.E ? Js.Exp
        : x => Js.Pow(@base, x);

    // function logp(base) {
    //   return base === Math.E ? Math.log
    //       : base === 10 && Math.log10
    //       || base === 2 && Math.log2
    //       || (base = Math.log(base), x => Math.log(x) / base);
    // }
    public static Func<double, double> Logp(double @base)
    {
        if (@base == Math.E) return Js.Log;
        if (@base == 10) return Js.Log10;
        if (@base == 2) return Js.Log2;
        @base = Js.Log(@base);
        return x => Js.Log(x) / @base;
    }

    // function reflect(f) {
    //   return (x, k) => -f(-x, k);
    // }
    public static Func<double, double> Reflect(Func<double, double> f) => x => -f(-x);

    // export function loggish(transform) {
    //   const scale = transform(transformLog, transformExp);
    //   const domain = scale.domain;
    //   let base = 10;
    //   let logs;
    //   let pows;
    private readonly Func<double[]> domain;
    private readonly Action<double[]> setDomain;
    private readonly Action<Func<double, double>, Func<double, double>> transform;
    internal double Base = 10;
    private Func<double, double> logs = Js.Log10;
    private Func<double, double> pows = Pow10;

    /// <param name="domain">The scale's domain getter (the one captured before loggish overrides it).</param>
    /// <param name="setDomain">The captured domain setter (without loggish's rescale).</param>
    /// <param name="transform">The transformer's <c>transform(t, u)</c>.</param>
    public ScaleLoggish(Func<double[]> domain, Action<double[]> setDomain, Action<Func<double, double>, Func<double, double>> transform)
    {
        this.domain = domain;
        this.setDomain = setDomain;
        this.transform = transform;
        transform(TransformLog, TransformExp);
    }

    //   function rescale() {
    //     logs = logp(base), pows = powp(base);
    //     if (domain()[0] < 0) {
    //       logs = reflect(logs), pows = reflect(pows);
    //       transform(transformLogn, transformExpn);
    //     } else {
    //       transform(transformLog, transformExp);
    //     }
    //     return scale;
    //   }
    public void Rescale()
    {
        logs = Logp(Base);
        pows = Powp(Base);
        if (ScaleValue.At(domain(), 0) < 0)
        {
            logs = Reflect(logs);
            pows = Reflect(pows);
            transform(TransformLogn, TransformExpn);
        }
        else
        {
            transform(TransformLog, TransformExp);
        }
    }

    //   scale.base = function(_) {
    //     return arguments.length ? (base = +_, rescale()) : base;
    //   };
    public void SetBase(double value)
    {
        Base = value;
        Rescale();
    }

    //   scale.ticks = count => {
    //     const d = domain();
    //     let u = d[0];
    //     let v = d[d.length - 1];
    //     const r = v < u;
    //
    //     if (r) ([u, v] = [v, u]);
    //
    //     let i = logs(u);
    //     let j = logs(v);
    //     let k;
    //     let t;
    //     const n = count == null ? 10 : +count;
    //     let z = [];
    //
    //     if (!(base % 1) && j - i < n) {
    //       i = Math.floor(i), j = Math.ceil(j);
    //       if (u > 0) for (; i <= j; ++i) {
    //         for (k = 1; k < base; ++k) {
    //           t = i < 0 ? k / pows(-i) : k * pows(i);
    //           if (t < u) continue;
    //           if (t > v) break;
    //           z.push(t);
    //         }
    //       } else for (; i <= j; ++i) {
    //         for (k = base - 1; k >= 1; --k) {
    //           t = i > 0 ? k / pows(-i) : k * pows(i);
    //           if (t < u) continue;
    //           if (t > v) break;
    //           z.push(t);
    //         }
    //       }
    //       if (z.length * 2 < n) z = ticks(u, v, n);
    //     } else {
    //       z = ticks(i, j, Math.min(j - i, n)).map(pows);
    //     }
    //     return r ? z.reverse() : z;
    //   };
    public double[] Ticks(double? count)
    {
        var d = domain();
        var u = ScaleValue.At(d, 0);
        var v = ScaleValue.At(d, d.Length - 1);
        var r = v < u;

        if (r) (u, v) = (v, u);

        var i = logs(u);
        var j = logs(v);
        double k;
        double t;
        var n = count ?? 10;
        var z = new List<double>();

        if (!Js.Truthy(Base % 1) && j - i < n)
        {
            i = Math.Floor(i);
            j = Math.Ceiling(j);
            if (u > 0)
            {
                for (; i <= j; ++i)
                {
                    for (k = 1; k < Base; ++k)
                    {
                        t = i < 0 ? k / pows(-i) : k * pows(i);
                        if (t < u) continue;
                        if (t > v) break;
                        z.Add(t);
                    }
                }
            }
            else
            {
                for (; i <= j; ++i)
                {
                    for (k = Base - 1; k >= 1; --k)
                    {
                        t = i > 0 ? k / pows(-i) : k * pows(i);
                        if (t < u) continue;
                        if (t > v) break;
                        z.Add(t);
                    }
                }
            }
            if (z.Count * 2 < n) z = [.. D3.Ticks(u, v, n)];
        }
        else
        {
            z = [.. D3.Ticks(i, j, Js.Min(j - i, n)).Select(pows)];
        }
        if (r) z.Reverse();
        return [.. z];
    }

    //   scale.tickFormat = (count, specifier) => {
    //     if (count == null) count = 10;
    //     if (specifier == null) specifier = base === 10 ? "s" : ",";
    //     if (typeof specifier !== "function") {
    //       if (!(base % 1) && (specifier = formatSpecifier(specifier)).precision == null) specifier.trim = true;
    //       specifier = format(specifier);
    //     }
    //     if (count === Infinity) return specifier;
    //     const k = Math.max(1, base * count / scale.ticks().length); // TODO fast estimate?
    //     return d => {
    //       let i = d / pows(Math.round(logs(d)));
    //       if (i * base < base - 0.5) i *= base;
    //       return i <= k ? specifier(d) : "";
    //     };
    //   };
    public Func<double, string> TickFormat(double? count, string? specifier)
    {
        specifier ??= Base == 10 ? "s" : ",";
        NumberFormat f;
        if (!Js.Truthy(Base % 1))
        {
            var s = D3.FormatSpecifier(specifier);
            if (s.Precision == null) s.Trim = true;
            f = D3.Format(s);
        }
        else
        {
            f = D3.Format(specifier);
        }
        return TickFormat(count, (Func<double, string>)f);
    }

    public Func<double, string> TickFormat(double? countOrNull, Func<double, string> specifier)
    {
        var count = countOrNull ?? 10;
        if (count == double.PositiveInfinity) return specifier;
        var k = Js.Max(1, Base * count / Ticks(null).Length);
        // The JS closure reads the loggish variables base, logs and pows when called (not when created).
        return d =>
        {
            var i = d / pows(Js.Round(logs(d)));
            if (i * Base < Base - 0.5) i *= Base;
            return i <= k ? specifier(d) : "";
        };
    }

    //   scale.nice = () => {
    //     return domain(nice(domain(), {
    //       floor: x => pows(Math.floor(logs(x))),
    //       ceil: x => pows(Math.ceil(logs(x)))
    //     }));
    //   };
    public void Nice()
    {
        setDomain(ScaleNice.Nice(domain(),
            x => pows(Math.Floor(logs(x))),
            x => pows(Math.Ceiling(logs(x)))));
    }
}

/// <summary>
/// A logarithmic scale (JS <c>d3.scaleLog</c>): like a linear scale, except that a logarithmic transform is applied
/// to the input domain value before the output range value is computed: <c>y = m log(x) + b</c>. The domain must
/// be strictly positive or strictly negative.
/// </summary>
public sealed class ScaleLog<TRange, TOutput> : QuantitativeScale<ScaleLog<TRange, TOutput>, TRange, TOutput>
{
    private readonly ScaleLoggish loggish;

    internal ScaleLog()
    {
        loggish = new ScaleLoggish(() => Core.Domain, SetDomain, Core.SetTransform);
        // const scale = loggish(transformer()).domain([1, 10]);
        Domain([1.0, 10.0]);
    }

    // scale.domain = function(_) {
    //   return arguments.length ? (domain(_), rescale()) : domain();
    // };
    private protected override void OnDomainChanged() => loggish.Rescale();

    /// <summary>Returns the base (default 10) (JS <c>log.base()</c>).</summary>
    public double Base() => loggish.Base;

    /// <summary>Sets the base of the logarithm (JS <c>log.base(base)</c>).</summary>
    public ScaleLog<TRange, TOutput> Base(double @base)
    {
        loggish.SetBase(@base);
        return this;
    }

    /// <summary>
    /// Returns approximately <paramref name="count"/> representative values from the domain (JS <c>log.ticks(count)</c>).
    /// If the base is an integer, the returned ticks are uniformly spaced within each integer power of base;
    /// otherwise, one tick per power of base is returned.
    /// </summary>
    public double[] Ticks(double? count = null) => loggish.Ticks(count);

    /// <summary>
    /// Returns a number format function suitable for displaying a tick value (JS <c>log.tickFormat(count, specifier)</c>).
    /// The default specifier is "s" for base 10, "," otherwise; when there are too many ticks, the formatter returns
    /// the empty string for some of the tick labels. A count of +Infinity returns the unfiltered format.
    /// </summary>
    public Func<double, string> TickFormat(double? count = null, string? specifier = null) => loggish.TickFormat(count, specifier);

    /// <summary>JS <c>log.tickFormat(count, specifier)</c> with a format function as the specifier.</summary>
    public Func<double, string> TickFormat(double? count, Func<double, string> specifier) => loggish.TickFormat(count, specifier);

    /// <summary>JS <c>log.tickFormat(count, specifier)</c> with a <see cref="NumberFormat"/> as the specifier.</summary>
    public Func<double, string> TickFormat(double? count, NumberFormat specifier) => loggish.TickFormat(count, (Func<double, string>)specifier);

    /// <summary>
    /// Extends the domain to integer powers of base (JS <c>log.nice()</c>). Only the first and last values are changed.
    /// </summary>
    public ScaleLog<TRange, TOutput> Nice()
    {
        loggish.Nice();
        return this;
    }

    // scale.copy = () => copy(scale, log()).base(scale.base());
    /// <inheritdoc />
    public override ScaleLog<TRange, TOutput> Copy() => CopyTo(new ScaleLog<TRange, TOutput>()).Base(Base());
}

public static partial class D3
{
    // export default function log() {
    //   const scale = loggish(transformer()).domain([1, 10]);
    //   scale.copy = () => copy(scale, log()).base(scale.base());
    //   initRange.apply(scale, arguments);
    //   return scale;
    // }

    /// <summary>
    /// Constructs a new log scale with the domain [1, 10], the range [0, 1], the base 10, the default interpolator
    /// and clamping disabled (JS <c>d3.scaleLog()</c>).
    /// </summary>
    public static ScaleLog<double, double> ScaleLog() => new();

    /// <summary>Constructs a log scale whose range values and outputs are of type T.</summary>
    public static ScaleLog<T, T> ScaleLog<T>() => new();

    /// <summary>Constructs a log scale with range values of type TRange interpolated to TOutput.</summary>
    public static ScaleLog<TRange, TOutput> ScaleLog<TRange, TOutput>() => new();

    /// <summary>JS <c>d3.scaleLog(range)</c>.</summary>
    public static ScaleLog<double, double> ScaleLog(IEnumerable<double> range) => new ScaleLog<double, double>().Range(range);

    /// <summary>JS <c>d3.scaleLog(range)</c> with a range of strings.</summary>
    public static ScaleLog<string, string> ScaleLog(IEnumerable<string> range) => new ScaleLog<string, string>().Range(range);

    /// <summary>JS <c>d3.scaleLog(range)</c> with a dynamically typed range.</summary>
    public static ScaleLog<object?, object?> ScaleLog(IEnumerable<object?> range) => new ScaleLog<object?, object?>().Range(range);

    /// <summary>JS <c>d3.scaleLog(domain, range)</c>.</summary>
    public static ScaleLog<double, double> ScaleLog(IEnumerable<double> domain, IEnumerable<double> range) =>
        new ScaleLog<double, double>().Range(range).Domain(domain);

    /// <summary>JS <c>d3.scaleLog(domain, range)</c> with a range of strings.</summary>
    public static ScaleLog<string, string> ScaleLog(IEnumerable<double> domain, IEnumerable<string> range) =>
        new ScaleLog<string, string>().Range(range).Domain(domain);

    /// <summary>JS <c>d3.scaleLog(domain, range)</c> with a dynamically typed range.</summary>
    public static ScaleLog<object?, object?> ScaleLog(IEnumerable<double> domain, IEnumerable<object?> range) =>
        new ScaleLog<object?, object?>().Range(range).Domain(domain);
}
