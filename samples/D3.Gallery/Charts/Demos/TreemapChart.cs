using System;
using System.Collections.Generic;
using System.Linq;
using D3Net;
using D3Net.Maui;
using Microsoft.Maui.Graphics;

namespace D3Gallery.Charts;

/// <summary>A budget as a squarified treemap (d3.hierarchy + d3.treemap), coloured by top-level category. Cell
/// labels (name, amount) are shortened or dropped when they do not fit; the tooltip shows the path, the amount and
/// its share of the category and of the total. A treemap has no quantitative axis (area encodes the amount); the
/// legend names each category with its total.</summary>
public sealed class TreemapChart : D3Chart<BudgetNode>
{
    public TreemapChart()
    {
        HoverClass = "hover";
        Renderer.StyleSheet.Add("g.cell.hover rect", "stroke: var(--ink); stroke-width: 2");
    }

    protected override IEnumerable<LegendItem>? GetLegend(BudgetNode data)
    {
        var colors = D3.SchemeTableau10;
        return (data.Children ?? []).OrderByDescending(Total).Select((c, i) => new LegendItem($"{c.Name} {ChartKit.Money(Total(c))}", colors[i % colors.Count]));
    }

    private static double Total(BudgetNode n) => n.Children is null ? n.Value : n.Children.Sum(Total);

    protected override void Render(Selection svg, BudgetNode data, RectF bounds)
    {
        var root = D3.Hierarchy(data, d => d.Children)
            .Sum(d => d.Children is null ? d.Value : 0)
            .Sort((a, b) => (b.Value ?? 0) - (a.Value ?? 0));
        D3.Treemap().Size(new double[] { bounds.Width, bounds.Height }).PaddingInner(2).PaddingOuter(0).Round(true).Invoke(root);
        var plot = ChartKit.Plot(svg, bounds);

        var tops = root.Children?.Select(c => c.Data.Name).ToList() ?? [];
        var colors = D3.SchemeTableau10;
        string ColorOf(HierarchyNode<BudgetNode> n)
        {
            var top = n;
            while (top.Parent is { Parent: not null } p) top = p;
            return colors[Math.Max(0, tops.IndexOf(top.Data.Name)) % colors.Count];
        }
        double total = root.Value ?? 1;
        var usd = D3.Format("$,.0f");
        var pct = D3.Format(".1%");

        var leaves = root.Leaves();
        var cell = plot.SelectAll("g.cell").Data(leaves, (HierarchyNode<BudgetNode> n) => n.Data.Name)
            .Join(enter =>
            {
                var g = enter.Append("g").Attr("class", "cell");
                g.Append("rect").Attr("fill-opacity", 0.9);
                return g;
            })
            .Attr("transform", (HierarchyNode<BudgetNode> n) => $"translate({ChartKit.Num(n.X0)},{ChartKit.Num(n.Y0)})")
            .Tooltip((HierarchyNode<BudgetNode> n) => TooltipContent.Create(string.Join(" › ", n.Ancestors().AsEnumerable().Reverse().Skip(1).Select(a => a.Data.Name)), n.Data)
                .Row("Amount", usd.Invoke(n.Value ?? 0), ColorOf(n))
                .Row("Of " + n.Parent!.Data.Name, pct.Invoke((n.Value ?? 0) / (n.Parent.Value ?? 1)))
                .Row("Of total", pct.Invoke((n.Value ?? 0) / total)));
        cell.Select("rect")
            .Attr("width", (HierarchyNode<BudgetNode> n) => n.X1 - n.X0)
            .Attr("height", (HierarchyNode<BudgetNode> n) => n.Y1 - n.Y0)
            .Attr("fill", (HierarchyNode<BudgetNode> n) => ColorOf(n));

        // Name and amount inside each cell, in the cell's contrast colour; shortened or dropped when they do not fit.
        ChartKit.Layer(plot, "cell-labels").CellLabels(ChartKit.When(ShowDataLabels, leaves), n => [n.Data.Name, ChartKit.Usd(n.Value ?? 0)],
            n => new RectF((float)n.X0, (float)n.Y0, (float)(n.X1 - n.X0), (float)(n.Y1 - n.Y0)), n => ColorOf(n),
            key: n => n.Data.Name);
    }
}
