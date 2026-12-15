using D3Net;
using D3Net.Maui;
using Microsoft.Maui.Graphics;

namespace MyApp.Hosts;

// [snippet:host-hooks]
public sealed class BalanceSpark : D3Chart<IReadOnlyList<double>>
{
    public BalanceSpark()
    {
        UpdateDuration = 250;                     // > 0: updates after the first render are animated
        Rendered += (_, _) => RenderCount++;      // raised after every render
    }

    public int RenderCount { get; private set; }

    protected override void Render(Selection svg, IReadOnlyList<double> data, RectF bounds)
    {
        svg.SelectAll("text.empty").Remove();     // left over from RenderEmpty
        var x = D3.ScaleLinear().Domain([0, data.Count - 1]).Range([bounds.Left, bounds.Right]);
        var y = D3.ScaleLinear().Domain([data.Min(), data.Max()]).Range([bounds.Bottom, bounds.Top]);
        var line = D3.Line<double>((d, i, _) => x.Invoke(i), (d, _, _) => y.Invoke(d));
        var path = svg.SelectAll("path").Data([data]).Join("path")
            .Attr("fill", "none").Attr("stroke", "var(--accent)").Attr("stroke-width", 2);
        if (Animated) path.Transition().Duration(UpdateDuration).Attr("d", line.Invoke(data));
        else path.Attr("d", line.Invoke(data));
    }

    // Data is null: say so instead of drawing nothing (the default removes everything).
    protected override void RenderEmpty(Selection svg, RectF bounds)
    {
        svg.SelectAll("*").Remove();
        svg.Append("text").Attr("class", "empty")
            .Attr("x", bounds.Center.X).Attr("y", bounds.Center.Y).Attr("text-anchor", "middle")
            .Attr("fill", "var(--muted)").Text("No data yet");
    }

    // Read by screen readers (SemanticProperties.Description).
    protected override string? Describe(IReadOnlyList<double> data) => $"Balance over {data.Count} days";
}
// [/snippet]

public static class HostFeeding
{
    public static void Feed(List<double> values)
    {
        // [snippet:host-feeding]
        var chart = new BalanceSpark { HeightRequest = 200 };

        chart.Show(values);            // sets Data; renders once, on the next dispatcher turn
        values[2] = 50;
        chart.Show(values);            // the same list changed in place: Show still re-renders
        chart.Data = null;             // RenderEmpty
        chart.Show(values);
        chart.RenderNow();             // render immediately instead of on the next turn

        // Or bind Data like any bindable property (an ObservableCollection re-renders on each change)
        chart.SetBinding(BalanceSpark.DataProperty, nameof(SpendViewModel.Spending));

        // Theme values repaint only: no re-render
        chart.SetDynamicResource(BalanceSpark.AccentProperty, "AccentColor");
        // [/snippet]
    }

    public static View Sizing()
    {
        // [snippet:host-sizing]
        // A chart fills the space its layout gives it. Give it a height in a stack...
        var spark = new BalanceSpark { HeightRequest = 120 };

        // ...or a star row in a grid, and it re-renders with the new bounds on every resize.
        var grid = new Grid { RowDefinitions = { new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star) } };
        grid.Add(new Label { Text = "Balance" }, 0, 0);
        grid.Add(spark, 0, 1);
        // [/snippet]
        return grid;
    }
}
