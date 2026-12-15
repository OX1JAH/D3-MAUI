using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using D3Net;
using D3Net.Maui;

namespace D3Gallery.Charts;

/// <summary>Small helpers shared by the gallery charts.</summary>
internal static class ChartKit
{
    /// <summary>The one element <c>&lt;tag class="cls"&gt;</c> under <paramref name="parent"/>, created on first use
    /// (a one-datum join, so re-renders reuse it).</summary>
    public static Selection Layer(Selection parent, string cls, string tag = "g") =>
        parent.SelectAll(tag + "." + cls).Data([0]).Join(tag).Attr("class", cls);

    /// <summary>The chart's plot group: a <c>g</c> translated to the plot rectangle's corner, so the chart can draw
    /// in local coordinates (0…width, 0…height) while the host reserves room for titles and legends.</summary>
    public static Selection Plot(Selection svg, Microsoft.Maui.Graphics.RectF bounds) =>
        Layer(svg, "plot").Attr("transform", $"translate({Num(bounds.X)},{Num(bounds.Y)})");

    /// <summary>The chart's root group for host-managed axes: the axes' scales are ranged in view coordinates, so the
    /// group is not translated.</summary>
    public static Selection Root(Selection svg) => Layer(svg, "plot").Attr("transform", "translate(0,0)");

    /// <summary>Money tick labels per value ("$200", "$1.5k", "$12k"): d3's <c>scale.tickFormat(count, "$~s")</c> fixes
    /// the SI prefix of the largest tick for every label ("$0.2k"); this formats each tick on its own.</summary>
    public static ChartAxis MoneyTicks(this ChartAxis axis)
    {
        var f = D3.Format("$~s");
        axis.Formatter = v => f.Invoke(Convert.ToDouble(v, CultureInfo.InvariantCulture));
        return axis;
    }

    /// <summary>d3-format a number ("$,.0f", ".1%", "~s"…).</summary>
    public static string Fmt(string specifier, double v) => D3.Format(specifier).Invoke(v);

    /// <summary>"$1,234".</summary>
    public static string Usd(double v) => D3.Format("$,.0f").Invoke(v);

    /// <summary>d3-time-format a date ("%b %-d"…).</summary>
    public static string Date(string specifier, DateTime d) => D3.TimeFormat(specifier).Invoke(d);

    /// <summary>An empty list when labels are off (a label join with no data removes the labels).</summary>
    public static IReadOnlyList<T> When<T>(bool on, IReadOnlyList<T> items) => on ? items : Array.Empty<T>();

    /// <summary>An embedded data file (<c>Charts/Data/&lt;name&gt;</c>) as text.</summary>
    public static string Resource(string name)
    {
        using var stream = typeof(GalleryCatalog).Assembly.GetManifestResourceStream("D3Gallery." + name)
            ?? throw new FileNotFoundException("Missing embedded resource D3Gallery." + name);
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    /// <summary>"$7k", "$950", "-$1.2k".</summary>
    public static string Money(double v)
    {
        string sign = v < 0 ? "-" : "";
        v = Math.Abs(v);
        if (v >= 1000)
        {
            double k = v / 1000;
            return sign + "$" + (k >= 10 || Math.Abs(k - Math.Round(k)) < 0.05 ? Math.Round(k).ToString(CultureInfo.InvariantCulture) : k.ToString("0.0", CultureInfo.InvariantCulture)) + "k";
        }
        return sign + "$" + Math.Round(v).ToString(CultureInfo.InvariantCulture);
    }

    public static string Num(double v, string format = "0.##") => v.ToString(format, CultureInfo.InvariantCulture);

    /// <summary>The points of a polyline as an SVG path ("M x,y L x,y …").</summary>
    public static string PathOf(IEnumerable<(double X, double Y)> points)
    {
        var sb = new System.Text.StringBuilder();
        foreach (var (x, y) in points)
            sb.Append(sb.Length == 0 ? 'M' : 'L').Append(Num(x, "0.###")).Append(',').Append(Num(y, "0.###"));
        return sb.ToString();
    }
}
