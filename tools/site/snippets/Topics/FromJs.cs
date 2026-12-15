using D3Net;
using D3Net.Maui;

namespace MyApp.Topics;

public sealed record Reading(double T, double V);

public static class FromJs
{
    public static void Line(Selection svg, IReadOnlyList<Reading> rows)
    {
        var y = D3.ScaleLinear().Domain([0, 1]).Range([200, 0]);
        // [snippet:js-line-cs]
        var x = D3.ScaleLinear().Domain([0, 10]).Range([0, 300]);
        var line = D3.Line<Reading>(d => x.Invoke(d.T), d => y.Invoke(d.V)).Curve(D3.CurveMonotoneX);
        svg.SelectAll("path").Data([rows]).Join("path").Attr("d", line.Invoke(rows));
        // [/snippet]
    }

    public static void More(Selection svg, IReadOnlyList<Reading> rows)
    {
        // [snippet:js-more-cs]
        var extent = D3.Extent(rows, d => d.V);                  // double?[] { min, max }
        var money = D3.Format("$,.2f").Invoke(1234.5);           // "$1,234.50"
        var day = D3.TimeFormat("%b %-d").Invoke(new DateTime(2026, 5, 4));   // "May 4"
        var color = D3.InterpolateBlues(0.5);                    // "rgb(...)" string

        svg.Append("g").Attr("class", "dots")
            .SelectAll("circle").Data(rows).Join("circle")
            .Attr("cx", (Reading d) => d.T).Attr("cy", (Reading d) => d.V).Attr("r", 3)
            .On("click", (DomEvent e, Reading d) => Console.WriteLine(d.V));
        // [/snippet]
        _ = (extent, money, day, color);
    }
}
