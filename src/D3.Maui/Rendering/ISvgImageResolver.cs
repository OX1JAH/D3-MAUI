using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

/// <summary>Turns an <c>&lt;image href&gt;</c> into a MAUI Graphics image (return null to skip the element).</summary>
public interface ISvgImageResolver
{
    /// <summary>The image for <paramref name="href"/>, or null when unavailable (yet).</summary>
    IImage? Resolve(string href);
}

/// <summary>
/// The default image resolver: decodes <c>data:</c> URLs (base64 PNG/JPEG…) and looks up other hrefs in
/// <see cref="Images"/> (fill it from <c>D3.Image(url)</c> / resources). Decoding uses
/// <see cref="Loader"/> (the platform decoder on iOS/Mac Catalyst/Android/Windows; none on plain net10.0).
/// Decoded images are cached per href.
/// </summary>
public sealed class SvgImageResolver : ISvgImageResolver
{
    private readonly Dictionary<string, IImage?> _cache = new(StringComparer.Ordinal);
    private readonly Lock _gate = new();

    /// <summary>Images registered by href.</summary>
    public IDictionary<string, IImage> Images { get; } = new Dictionary<string, IImage>(StringComparer.Ordinal);

    /// <summary>Decodes an image stream; null means "no decoder available".</summary>
    public Func<Stream, IImage?>? Loader { get; set; } = DefaultLoader;

    /// <summary>The platform decoder (null on plain net10.0).</summary>
    public static Func<Stream, IImage?>? DefaultLoader
    {
        get
        {
#if IOS || MACCATALYST || ANDROID || WINDOWS
            return static s => Microsoft.Maui.Graphics.Platform.PlatformImage.FromStream(s);
#else
            return null;
#endif
        }
    }

    /// <inheritdoc/>
    public IImage? Resolve(string href)
    {
        ArgumentNullException.ThrowIfNull(href);
        if (Images.TryGetValue(href, out var registered)) return registered;
        lock (_gate)
        {
            if (_cache.TryGetValue(href, out var cached)) return cached;
        }
        IImage? image = null;
        if (href.StartsWith("data:", StringComparison.OrdinalIgnoreCase) && Loader is { } loader)
        {
            int comma = href.IndexOf(',', StringComparison.Ordinal);
            if (comma > 0 && href.AsSpan(0, comma).Contains(";base64", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    using var ms = new MemoryStream(Convert.FromBase64String(href[(comma + 1)..]));
                    image = loader(ms);
                }
                catch (FormatException)
                {
                    image = null;
                }
            }
        }
        lock (_gate) _cache[href] = image;
        return image;
    }
}
