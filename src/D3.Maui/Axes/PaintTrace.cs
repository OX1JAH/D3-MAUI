using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

/// <summary>A paint-time hook for the layout tests: the axis layer reports what kind of thing it is about to draw
/// (tick labels, badges, plot lines, crosshair lines) so the text-overlap check can tell a tick label under its own
/// badge from a label struck by a plot line. Null (free) outside the tests.</summary>
internal static class PaintTrace
{
    [ThreadStatic]
    private static Action<string, RectF>? _sink;

    /// <summary>The receiver for the current thread (tests only).</summary>
    public static Action<string, RectF>? Sink
    {
        get => _sink;
        set => _sink = value;
    }

    /// <summary>Reports <paramref name="kind"/> (with an optional rectangle or segment).</summary>
    public static void Mark(string kind, RectF rect = default) => _sink?.Invoke(kind, rect);
}
