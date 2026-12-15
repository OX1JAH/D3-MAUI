// [snippet:spend-chart]
using D3Net;
using D3Net.Maui;
using Microsoft.Maui.Graphics;

namespace MyApp;

// A chart is a view: subclass D3Chart<TData> and draw with ordinary D3 code.
public sealed class SpendChart : D3Chart<IReadOnlyList<double>>
{
    public SpendChart() => UpdateDuration = 300;   // animate updates after the first render

    protected override void Render(Selection svg, IReadOnlyList<double> data, RectF bounds)
    {
        var x = D3.ScaleLinear().Domain([0, data.Count - 1]).Range([bounds.Left + 4, bounds.Right - 4]);
        var y = D3.ScaleLinear().Domain([0, data.Max()]).Nice().Range([bounds.Bottom - 4, bounds.Top + 4]);
        var line = D3.Line<double>((d, i, _) => x.Invoke(i), (d, _, _) => y.Invoke(d));

        var path = svg.SelectAll("path").Data([data]).Join("path")
            .Attr("fill", "none").Attr("stroke", "var(--accent)").Attr("stroke-width", 2);
        if (Animated) path.Transition().Duration(UpdateDuration).Attr("d", line.Invoke(data));
        else path.Attr("d", line.Invoke(data));
    }

    protected override string? Describe(IReadOnlyList<double> data) => $"Spending, {data.Count} days";
}
// [/snippet]
