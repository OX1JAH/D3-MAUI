using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

/// <summary>A point a chart registered for nearest-point tooltips.</summary>
/// <param name="X">View x.</param>
/// <param name="Y">View y.</param>
/// <param name="Content">What to show.</param>
/// <param name="Markers">Highlight markers (null: one marker at the point; empty: none).</param>
public sealed record TooltipTarget(double X, double Y, TooltipContent Content, IReadOnlyList<TooltipMarker>? Markers = null);

/// <summary>
/// The points a chart offers for nearest-point tooltips (<see cref="TooltipMode.Nearest"/> and
/// <see cref="TooltipMode.NearestX"/>). Fill it while rendering (it is cleared before each render of a chart host)
/// and the view finds the target under the pointer with the ported d3-quadtree (2-D nearest within a radius) or
/// d3-array's bisector (nearest x). Index structures are rebuilt lazily after changes, so re-registering on every
/// zoom event is fine.
/// <code>
/// TooltipTargets.Clear();
/// foreach (var p in data)
///     TooltipTargets.Add(x.Invoke(p.Date), y.Invoke(p.Value),
///         TooltipContent.Create(p.Date.ToString("MMM d")).Row("Balance", p.Value, "$,.0f", "var(--accent)"));
/// </code>
/// </summary>
public sealed class TooltipTargets
{
    private readonly List<TooltipTarget> _items = [];
    private Quadtree<TooltipTarget>? _tree;
    private List<TooltipTarget>? _byX;
    private static readonly Bisector<TooltipTarget, double> ByX = D3.Bisector<TooltipTarget, double>(t => t.X);

    /// <summary>The registered targets.</summary>
    public IReadOnlyList<TooltipTarget> Items => _items;

    /// <summary>The data area in view coordinates (e.g. the axes' frame): nearest-point lookups only happen inside
    /// it (plus a small margin) and crosshair rules span it. Null: the view's plot bounds. Cleared with the targets.</summary>
    public RectF? Area { get; set; }

    /// <summary>The number of targets.</summary>
    public int Count => _items.Count;

    /// <summary>Raised when targets are added or cleared.</summary>
    public event EventHandler? Changed;

    /// <summary>Adds a target at (<paramref name="x"/>, <paramref name="y"/>) in view coordinates.</summary>
    public TooltipTargets Add(double x, double y, TooltipContent content, IReadOnlyList<TooltipMarker>? markers = null) =>
        Add(new TooltipTarget(x, y, content ?? throw new ArgumentNullException(nameof(content)), markers));

    /// <summary>Adds a target.</summary>
    public TooltipTargets Add(TooltipTarget target)
    {
        ArgumentNullException.ThrowIfNull(target);
        if (double.IsNaN(target.X) || double.IsNaN(target.Y)) return this;
        _items.Add(target);
        Invalidate();
        return this;
    }

    /// <summary>Adds one target per item.</summary>
    public TooltipTargets AddRange<T>(IEnumerable<T> items, Func<T, double> x, Func<T, double> y, Func<T, TooltipContent?> content,
        Func<T, IReadOnlyList<TooltipMarker>?>? markers = null)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(x);
        ArgumentNullException.ThrowIfNull(y);
        ArgumentNullException.ThrowIfNull(content);
        foreach (var item in items)
            if (content(item) is { } c) _items.Add(new TooltipTarget(x(item), y(item), c, markers?.Invoke(item)));
        Invalidate();
        return this;
    }

    /// <summary>Removes every target.</summary>
    public void Clear()
    {
        Area = null;
        if (_items.Count == 0) return;
        _items.Clear();
        Invalidate();
    }

    /// <summary>The target nearest to <paramref name="p"/> within <paramref name="maxDistance"/> (d3-quadtree
    /// <c>find</c>), or null.</summary>
    public TooltipTarget? FindNearest(PointF p, double maxDistance = double.PositiveInfinity)
    {
        if (_items.Count == 0) return null;
        _tree ??= D3.Quadtree(_items, t => t.X, t => t.Y);
        return _tree.Find(p.X, p.Y, double.IsPositiveInfinity(maxDistance) ? null : maxDistance);
    }

    /// <summary>The target whose x is nearest to <paramref name="p"/>.X (d3.bisector <c>center</c>); among targets
    /// with that same x, the one nearest in y. Null when none is within <paramref name="maxDistance"/> in x.</summary>
    public TooltipTarget? FindNearestX(PointF p, double maxDistance = double.PositiveInfinity)
    {
        if (_items.Count == 0) return null;
        _byX ??= [.. _items.OrderBy(t => t.X)];
        int i = ByX.Center(_byX, p.X);
        if (i < 0 || i >= _byX.Count) return null;
        var best = _byX[i];
        if (Math.Abs(best.X - p.X) > maxDistance) return null;
        // Several targets can share an x (one per series): pick the closest in y.
        for (int k = i - 1; k >= 0 && _byX[k].X == best.X; k--) if (Math.Abs(_byX[k].Y - p.Y) < Math.Abs(best.Y - p.Y)) best = _byX[k];
        for (int k = i + 1; k < _byX.Count && _byX[k].X == _byX[i].X; k++) if (Math.Abs(_byX[k].Y - p.Y) < Math.Abs(best.Y - p.Y)) best = _byX[k];
        return best;
    }

    private void Invalidate()
    {
        _tree = null;
        _byX = null;
        Changed?.Invoke(this, EventArgs.Empty);
    }
}
