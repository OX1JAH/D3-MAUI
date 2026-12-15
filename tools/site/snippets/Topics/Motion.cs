using D3Net;
using D3Net.Maui;
using Microsoft.Maui.Graphics;

namespace MyApp.Topics;

// [snippet:transition-bars]
public sealed class GrowBars : D3Chart<IReadOnlyList<double>>
{
    public GrowBars() => UpdateDuration = 600;

    protected override void Render(Selection svg, IReadOnlyList<double> data, RectF bounds)
    {
        var x = D3.ScaleBand<int>().Domain(Enumerable.Range(0, data.Count)).Range([bounds.Left, bounds.Right]).Padding(0.1);
        var y = D3.ScaleLinear().Domain([0, data.Max()]).Range([bounds.Bottom, bounds.Top]);
        var bars = svg.SelectAll("rect").Data(data).Join("rect")
            .Attr("x", (double _, int i) => x.Invoke(i) ?? 0).Attr("width", x.Bandwidth())
            .Attr("fill", "var(--accent)");

        if (Animated)                                   // not the first render, and motion is allowed
            bars.Transition().Duration(UpdateDuration).Ease(D3.EaseCubicInOut)
                .Attr("y", (double d) => y.Invoke(d)).Attr("height", (double d) => bounds.Bottom - y.Invoke(d));
        else
            bars.Attr("y", (double d) => y.Invoke(d)).Attr("height", (double d) => bounds.Bottom - y.Invoke(d));
    }
}
// [/snippet]

public static class TimerSnippets
{
    public static void Run(ProgressBar progress)
    {
        // [snippet:timer]
        // d3-timer runs on the display's frames once UseD3() is called.
        var timer = D3.Timer(elapsed => progress.Progress = Math.Min(1, elapsed / 2000));
        D3.Timeout(_ => timer.Stop(), 2000);          // stop it after two seconds

        // Honour the system setting: charts then draw their final state with no animation.
        D3Maui.ReduceMotion = true;
        // [/snippet]
    }
}
