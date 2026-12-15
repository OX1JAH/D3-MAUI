using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

/// <summary>Settings shared by the label helpers (<see cref="LabelSelectionExtensions"/>, <see cref="LabelPainter"/>).</summary>
public sealed class LabelOptions
{
    /// <summary>Font size in px (default 11).</summary>
    public float FontSize { get; set; } = 11;

    /// <summary>Font weight (default 500).</summary>
    public int FontWeight { get; set; } = 500;

    /// <summary>Text colour (CSS, <c>var()</c> allowed). Null picks automatically: <c>var(--ink)</c> outside marks,
    /// <c>contrast-color(&lt;mark fill&gt;)</c> inside them.</summary>
    public string? Fill { get; set; }

    /// <summary>A halo (CSS colour) painted under the text so it stays readable over lines and fills (SVG
    /// <c>paint-order: stroke</c>); null for none. <see cref="BackgroundHalo"/> is the usual value.</summary>
    public string? Halo { get; set; }

    /// <summary>Halo width in px (default 3).</summary>
    public float HaloWidth { get; set; } = 3;

    /// <summary>Overlap handling (default <see cref="LabelCollision.Hide"/>).</summary>
    public LabelCollision Collision { get; set; } = LabelCollision.Hide;

    /// <summary>Labels stay inside this rectangle, in the labels' own coordinates (null: the view).</summary>
    public RectF? Bounds { get; set; }

    /// <summary>Bars grow horizontally (value end on the right); default false (vertical bars, value end on top).</summary>
    public bool Horizontal { get; set; }

    /// <summary>When &gt; 0, positions transition over this many ms (labels follow animated marks).</summary>
    public double Duration { get; set; }

    /// <summary>For <see cref="LabelPosition.Inside"/>: hide a label that does not fit inside its mark instead of
    /// moving it outside.</summary>
    public bool InsideOnly { get; set; }

    /// <summary>Free space kept between labels in collision checks (default 2).</summary>
    public float Padding { get; set; } = 2;

    /// <summary>The halo colour that matches the chart background: <c>var(--bg, white)</c>.</summary>
    public const string BackgroundHalo = "var(--bg, white)";

    internal LabelOptions Clone() => (LabelOptions)MemberwiseClone();
}
