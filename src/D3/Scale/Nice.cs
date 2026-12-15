// Port of d3-scale/src/nice.js
namespace D3Net;

internal static class ScaleNice
{
    // export default function nice(domain, interval) {
    //   domain = domain.slice();
    //   var i0 = 0, i1 = domain.length - 1, x0 = domain[i0], x1 = domain[i1], t;
    //   if (x1 < x0) { t = i0, i0 = i1, i1 = t; t = x0, x0 = x1, x1 = t; }
    //   domain[i0] = interval.floor(x0);
    //   domain[i1] = interval.ceil(x1);
    //   return domain;
    // }
    public static double[] Nice(double[] domain, Func<double, double> floor, Func<double, double> ceil)
    {
        if (domain.Length == 0)
        {
            // JS: domain[0] = floor(undefined); domain[-1] = ceil(undefined) is a non-index property, which the
            // subsequent Array.from(domain) ignores. (Both callbacks are still called, in this order.)
            var f = floor(double.NaN);
            ceil(double.NaN);
            return [f];
        }

        domain = (double[])domain.Clone();

        int i0 = 0,
            i1 = domain.Length - 1;
        double x0 = domain[i0],
            x1 = domain[i1];

        if (x1 < x0)
        {
            (i0, i1) = (i1, i0);
            (x0, x1) = (x1, x0);
        }

        domain[i0] = floor(x0);
        domain[i1] = ceil(x1);
        return domain;
    }
}
