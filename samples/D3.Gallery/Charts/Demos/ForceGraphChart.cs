using System;
using System.Collections.Generic;
using System.Linq;
using D3Net;
using D3Net.Maui;
using Microsoft.Maui.Graphics;

namespace D3Gallery.Charts;

/// <summary>A force-directed graph (link, many-body, centre forces). The layout is settled synchronously
/// (<c>Tick(300)</c>) for the plot's size and shape, then fitted to it (positions and forces scaled together, so it
/// stays an equilibrium) so the graph fills the plot at any size; dragging a node reheats the simulation (d3-drag).
/// Hover a node for its group and links (the tooltip hides while a node is dragged); hubs are labelled.</summary>
public sealed class ForceGraphChart : D3Chart<GraphData>
{
    private ForceSimulation<GraphNode>? _sim;
    private GraphData? _simData;
    private Selection? _links, _nodes, _labels;
    private static readonly string[] GroupNames = ["Core", "Savings", "Bills", "Leisure"];

    public ForceGraphChart()
    {
        HoverClass = "hover";
        Renderer.StyleSheet.Add("circle.hover", "stroke: var(--ink); stroke-width: 2.5");
    }

    /// <summary>A graph has no axis: the legend names the groups, and node size encodes the number of links (a sqrt
    /// scale, so area is proportional to degree; the tooltip gives the exact count).</summary>
    protected override IEnumerable<LegendItem>? GetLegend(GraphData data)
    {
        var colors = D3.SchemeTableau10;
        int max = data.Nodes.Max(n => Degree(data, n));
        return data.Nodes.Select(n => n.Group).Distinct().Order()
            .Select(g => new LegendItem(GroupNames[g % GroupNames.Length], colors[g % colors.Count], LegendSymbol.Circle))
            .Append(new LegendItem($"size = links (1–{max})", "var(--muted)", LegendSymbol.Circle));
    }

    private readonly HashSet<GraphNode> _hubs = [];

    /// <summary>A hub: the most-linked node of its group.</summary>
    private bool IsHub(GraphNode n) => _hubs.Contains(n);

    // Links name their ends by id until the link force resolves them to nodes (on its first initialization), so
    // both forms count: the legend can be built before the simulation has run.
    private static int Degree(GraphData data, GraphNode n) =>
        data.Links.Count(l => Is(l.Source, n) || Is(l.Target, n));

    private static bool Is(object? end, GraphNode n) => ReferenceEquals(end, n) || (end is not GraphNode && Equals(end, n.Id));
    private RectF _area, _laidOut;
    private double _fit = 1;

    private const double BaseDistance = 28, BaseCharge = -70;

    /// <summary>Where the graph goes: the plot, less room for the hub labels above the nodes and beside them.</summary>
    private static RectF LayoutArea(RectF bounds) =>
        new(bounds.Left + 34, bounds.Top + 28, Math.Max(20, bounds.Width - 68), Math.Max(20, bounds.Height - 40));

    /// <summary>Sets the forces for the current scale and area: link distance × fit, charge × fit² (positions scaled
    /// by f stay an equilibrium), centring towards the area's centre — weaker across the long side, so the graph
    /// takes the area's shape.</summary>
    private void ApplyForces()
    {
        if (_sim is null) return;
        double cx = _area.Center.X, cy = _area.Center.Y;
        double aspect = Math.Clamp(_area.Width / Math.Max(1, _area.Height), 0.5, 2.5);
        _sim.Force<ForceLink<GraphNode, ForceLinkDatum>>("link")?.Distance(BaseDistance * _fit);
        _sim.Force<ForceManyBody<GraphNode>>("charge")?.Strength(BaseCharge * _fit * _fit);
        _sim.Force<ForceCenter<GraphNode>>("center")?.X(cx).Y(cy);
        _sim.Force<ForceX<GraphNode>>("x")?.X(cx).Strength(0.1 / aspect);
        _sim.Force<ForceY<GraphNode>>("y")?.Y(cy).Strength(0.1 * aspect);
    }

    /// <summary>Scales the settled layout about its centre to fill the area (about 90 % of its limiting side) and the
    /// forces with it, so the graph fills the plot at any size.</summary>
    private void FitToArea(GraphData data)
    {
        double minX = data.Nodes.Min(n => n.X), maxX = data.Nodes.Max(n => n.X);
        double minY = data.Nodes.Min(n => n.Y), maxY = data.Nodes.Max(n => n.Y);
        double f = Math.Min(_area.Width * 0.92 / Math.Max(1, maxX - minX), _area.Height * 0.92 / Math.Max(1, maxY - minY));
        double mx = (minX + maxX) / 2, my = (minY + maxY) / 2;
        foreach (var n in data.Nodes)
        {
            n.X = _area.Center.X + (n.X - mx) * f;
            n.Y = _area.Center.Y + (n.Y - my) * f;
            n.Vx = 0;
            n.Vy = 0;
        }
        _fit *= f;
        // The limiting side is filled; stretch the other one (up to 1.4×) so a wide or tall plot is filled too.
        double w = (maxX - minX) * f, h = (maxY - minY) * f;
        double sx = Math.Min(1.4, _area.Width * 0.92 / Math.Max(1, w)), sy = Math.Min(1.4, _area.Height * 0.92 / Math.Max(1, h));
        foreach (var n in data.Nodes)
        {
            n.X = _area.Center.X + (n.X - _area.Center.X) * sx;
            n.Y = _area.Center.Y + (n.Y - _area.Center.Y) * sy;
        }
        ApplyForces();
    }

    protected override void Render(Selection svg, GraphData data, RectF bounds)
    {
        _area = LayoutArea(bounds);
        if (!ReferenceEquals(_simData, data) || _sim is null)
        {
            _sim?.Stop();
            _simData = data;
            _fit = 1;
            _sim = D3.ForceSimulation(data.Nodes)
                .Force("link", D3.ForceLink<GraphNode>(data.Links).Id((GraphNode n) => n.Id))
                .Force("charge", D3.ForceManyBody<GraphNode>())
                .Force("center", D3.ForceCenter<GraphNode>(_area.Center.X, _area.Center.Y))
                .Force("x", D3.ForceX<GraphNode>(_area.Center.X))
                .Force("y", D3.ForceY<GraphNode>(_area.Center.Y));
            _sim.Stop();
            _laidOut = RectF.Zero;
            _sim.On("tick", Positions);
        }
        if (_laidOut != bounds)
        {
            // First frame or a new size: settle synchronously for this area's shape, then fit it to the area.
            _laidOut = bounds;
            ApplyForces();
            _sim.Alpha(1);
            _sim.Tick(300);
            FitToArea(data);
        }

        _links = ChartKit.Layer(svg, "links").SelectAll("line").Data(data.Links).Join("line")
            .Attr("stroke", "var(--rule)").Attr("stroke-width", 1.2);
        var colors = D3.SchemeTableau10;
        // Node size grows a little with the layout (larger plots, larger nodes).
        double grow = Math.Clamp(Math.Sqrt(_fit), 1, 1.6);
        var size = D3.ScaleSqrt().Domain([1, Math.Max(2, data.Nodes.Max(n => Degree(data, n)))]).Range([3.5 * grow, 9 * grow]).Clamp(true);
        _nodes = ChartKit.Layer(svg, "nodes").SelectAll("circle").Data(data.Nodes, (GraphNode n) => n.Id).Join("circle")
            .Attr("r", (GraphNode n) => size.Invoke(Degree(data, n)))
            .Attr("fill", (GraphNode n) => colors[n.Group % colors.Count])
            .Attr("stroke", "var(--bg, white)").Attr("stroke-width", 1.5)
            .Tooltip((GraphNode n) =>
            {
                int degree = Degree(data, n);
                return TooltipContent.Create((IsHub(n) ? "Hub " : "Node ") + n.Id, n)
                    .Row("Group", GroupNames[n.Group % GroupNames.Length], colors[n.Group % colors.Count])
                    .Row("Links", degree.ToString(System.Globalization.CultureInfo.InvariantCulture));
            });
        _labels = ChartKit.Layer(svg, "hub-labels");
        _hubs.Clear();
        foreach (var grp in data.Nodes.GroupBy(n => n.Group)) _hubs.Add(grp.MaxBy(n => Degree(data, n))!);

        var sim = _sim;
        _nodes.Call(D3.Drag()
            .On("start", (DragEvent e) =>
            {
                if (e.Active == 0) sim.AlphaTarget(0.3).Restart();
                if (e.Subject is GraphNode n) { n.Fx = n.X; n.Fy = n.Y; }
            })
            .On("drag", (DragEvent e) =>
            {
                if (e.Subject is GraphNode n) { n.Fx = e.X; n.Fy = e.Y; }
            })
            .On("end", (DragEvent e) =>
            {
                if (e.Active == 0) sim.AlphaTarget(0);
                if (e.Subject is GraphNode n) { n.Fx = null; n.Fy = null; }
            }));
        Positions();
    }

    private void Positions()
    {
        // Keep every node inside the layout area (labels above and beside them stay in the plot while dragging).
        if (_simData is { } data && _area.Width > 0)
        {
            foreach (var n in data.Nodes)
            {
                n.X = Math.Clamp(n.X, _area.Left, _area.Right);
                n.Y = Math.Clamp(n.Y, _area.Top, _area.Bottom);
            }
        }
        _links?.Attr("x1", (ForceLinkDatum l) => ((GraphNode)l.Source!).X).Attr("y1", (ForceLinkDatum l) => ((GraphNode)l.Source!).Y)
               .Attr("x2", (ForceLinkDatum l) => ((GraphNode)l.Target!).X).Attr("y2", (ForceLinkDatum l) => ((GraphNode)l.Target!).Y);
        _nodes?.Attr("cx", (GraphNode n) => n.X).Attr("cy", (GraphNode n) => n.Y);
        if (_labels is not null && _simData is { } d)
            _labels.PointLabels(ChartKit.When(ShowDataLabels, d.Nodes.Where(IsHub).ToList()), n => GroupNames[n.Group % GroupNames.Length],
                n => new PointF((float)n.X, (float)n.Y), LabelPosition.Top, 9, "hub-label",
                new LabelOptions { Halo = LabelOptions.BackgroundHalo, FontWeight = 600 }, key: n => n.Id);
    }
}
