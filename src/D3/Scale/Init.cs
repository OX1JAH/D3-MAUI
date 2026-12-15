// Port of d3-scale/src/init.js
namespace D3Net;

// export function initRange(domain, range) {
//   switch (arguments.length) {
//     case 0: break;
//     case 1: this.range(domain); break;
//     default: this.range(range).domain(domain); break;
//   }
//   return this;
// }
//
// export function initInterpolator(domain, interpolator) {
//   switch (arguments.length) {
//     case 0: break;
//     case 1: {
//       if (typeof domain === "function") this.interpolator(domain);
//       else this.range(domain);
//       break;
//     }
//     default: {
//       this.domain(domain);
//       if (typeof interpolator === "function") this.interpolator(interpolator);
//       else this.range(interpolator);
//       break;
//     }
//   }
//   return this;
// }
//
// C#: the argument-count dispatch is expressed as explicit factory overloads on D3 (D3.ScaleLinear(),
// D3.ScaleLinear(range), D3.ScaleLinear(domain, range); D3.ScaleSequential(interpolator), D3.ScaleSequential(range),
// D3.ScaleSequential(domain, interpolator), …). Each overload performs exactly the calls above, in the same order
// (range before domain for initRange; domain before interpolator/range for initInterpolator).
internal static class ScaleInit
{
    /// <summary>initRange with two arguments: <c>this.range(range).domain(domain)</c>.</summary>
    public static TScale InitRange<TScale>(TScale scale, Action<TScale> setRange, Action<TScale> setDomain)
    {
        setRange(scale);
        setDomain(scale);
        return scale;
    }
}
