using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

/// <summary>Measures text for layout (<c>getBBox</c> of text, text-anchor, hit testing).</summary>
public interface ITextMeasurer
{
    /// <summary>The advance width and line height of <paramref name="text"/> in <paramref name="font"/> at
    /// <paramref name="fontSize"/> px.</summary>
    SizeF Measure(string text, IFont font, float fontSize);
}

/// <summary>A measurer over MAUI's <see cref="IStringSizeService"/> or an <see cref="ICanvas"/>.</summary>
public sealed class StringSizeTextMeasurer : ITextMeasurer
{
    private readonly Func<string, IFont, float, SizeF> _measure;

    /// <summary>Measures with a string-size service (e.g. the platform's <c>PlatformStringSizeService</c>).</summary>
    public StringSizeTextMeasurer(IStringSizeService service)
    {
        ArgumentNullException.ThrowIfNull(service);
        _measure = service.GetStringSize;
    }

    /// <summary>Measures with a canvas (what it will draw with).</summary>
    public StringSizeTextMeasurer(ICanvas canvas)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        _measure = canvas.GetStringSize;
    }

    /// <inheritdoc/>
    public SizeF Measure(string text, IFont font, float fontSize) => _measure(text, font, fontSize);
}

/// <summary>
/// A platform-free estimate (per-character advance widths of a typical sans-serif face); used where no platform
/// font service exists (headless builds) or before the first paint.
/// </summary>
public sealed class ApproximateTextMeasurer : ITextMeasurer
{
    /// <summary>The shared instance.</summary>
    public static ApproximateTextMeasurer Instance { get; } = new();

    /// <inheritdoc/>
    public SizeF Measure(string text, IFont font, float fontSize)
    {
        ArgumentNullException.ThrowIfNull(text);
        double em = 0;
        bool mono = font?.Name?.Contains("mono", StringComparison.OrdinalIgnoreCase) == true || font?.Name == "Menlo";
        foreach (char c in text) em += mono ? 0.6 : Advance(c);
        if (font is not null && font.Weight >= 600) em *= 1.06;
        return new SizeF((float)(em * fontSize), fontSize * 1.2f);
    }

    private static double Advance(char c) => c switch
    {
        ' ' => 0.28,
        'i' or 'j' or 'l' or '.' or ',' or ':' or ';' or '\'' or '!' or '|' => 0.24,
        'f' or 't' or 'r' or 'I' or '(' or ')' or '[' or ']' or '-' => 0.34,
        'm' or 'w' or 'M' or 'W' or '%' or '@' => 0.85,
        >= 'A' and <= 'Z' => 0.66,
        >= '0' and <= '9' => 0.56,
        _ => 0.52,
    };
}
