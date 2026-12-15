// Port of d3-scale/src/constant.js
namespace D3Net;

internal static class ScaleConstant
{
    // export default function constants(x) {
    //   return function() {
    //     return x;
    //   };
    // }
    public static Func<double, T> Constant<T>(T x) => _ => x;
}
