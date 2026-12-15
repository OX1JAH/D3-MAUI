using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

/// <summary>
/// Maps CSS <c>font-family</c> names to MAUI Graphics fonts. A canvas looks fonts up by the platform's own name
/// (the PostScript name on iOS/Mac Catalyst), not by the MAUI alias a <c>Label</c> uses, so register the app's
/// fonts here under the names the charts use:
/// <code>SvgFontRegistry.Global.Register("Body", CanvasFonts.Body);   // then font-family="Body" or var(--font-body)</code>
/// Unregistered names: the generic families map to platform fonts (<c>sans-serif</c>/<c>system-ui</c> → the system
/// UI font, <c>serif</c> → Georgia, <c>monospace</c> → Menlo); anything else is passed to the platform as is.
/// </summary>
public sealed class SvgFontRegistry
{
    private readonly Dictionary<string, List<(int? Weight, bool Italic, IFont Font)>> _fonts = new(StringComparer.OrdinalIgnoreCase);
    private readonly Lock _gate = new();

    /// <summary>Creates a registry that falls back to <paramref name="parent"/> for unknown names.</summary>
    public SvgFontRegistry(SvgFontRegistry? parent = null) => Parent = parent;

    /// <summary>The process-wide registry (the default parent of every renderer's registry).</summary>
    public static SvgFontRegistry Global { get; } = new();

    /// <summary>The registry consulted for names not registered here.</summary>
    public SvgFontRegistry? Parent { get; set; }

    /// <summary>Registers <paramref name="font"/> for <paramref name="family"/>; with a <paramref name="weight"/> it is
    /// used only for that weight (otherwise for every weight without a more specific entry).</summary>
    public SvgFontRegistry Register(string family, IFont font, int? weight = null, bool italic = false)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(family);
        ArgumentNullException.ThrowIfNull(font);
        lock (_gate)
        {
            if (!_fonts.TryGetValue(family, out var list)) _fonts[family] = list = [];
            list.RemoveAll(e => e.Weight == weight && e.Italic == italic);
            list.Add((weight, italic, font));
        }
        return this;
    }

    /// <summary>The font for a family, weight (100–900) and style.</summary>
    public IFont Resolve(string family, int weight, bool italic)
    {
        if (Find(family, weight, italic) is { } f) return f;
        var style = italic ? FontStyleType.Italic : FontStyleType.Normal;
        return family.ToLowerInvariant() switch
        {
            "sans-serif" or "system-ui" or "-apple-system" or "blinkmacsystemfont" or "ui-sans-serif" or "" =>
                weight == 400 && !italic ? Microsoft.Maui.Graphics.Font.Default
                : weight == 700 && !italic ? Microsoft.Maui.Graphics.Font.DefaultBold
                : new Microsoft.Maui.Graphics.Font(Microsoft.Maui.Graphics.Font.Default.Name, weight, style),
            "serif" or "ui-serif" => new Microsoft.Maui.Graphics.Font("Georgia", weight, style),
            "monospace" or "ui-monospace" => new Microsoft.Maui.Graphics.Font("Menlo", weight, style),
            _ => new Microsoft.Maui.Graphics.Font(family, weight, style),
        };
    }

    private IFont? Find(string family, int weight, bool italic)
    {
        for (var r = this; r != null; r = r.Parent)
        {
            lock (r._gate)
            {
                if (!r._fonts.TryGetValue(family, out var list)) continue;
                IFont? best = null;
                int bestScore = int.MaxValue;
                foreach (var (w, it, font) in list)
                {
                    int score = (w is null ? 500 : Math.Abs(w.Value - weight)) + (it == italic ? 0 : 1000);
                    if (score < bestScore) { bestScore = score; best = font; }
                }
                if (best != null) return best;
            }
        }
        return null;
    }
}
