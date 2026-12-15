#if !(IOS || MACCATALYST)
namespace D3Net.Maui;

/// <summary>
/// Platform input for <see cref="D3View"/>. On this platform no extra recognizers are attached: the view uses
/// <see cref="GraphicsView"/>'s interaction and hover events (one pointer, as a mouse). Android and Windows are
/// untested.
/// </summary>
internal static class PlatformInput
{
    /// <summary>The value for <c>navigator.maxTouchPoints</c>.</summary>
    public static int MaxTouchPoints => 0;

    /// <summary>Attaches platform recognizers; false when the view should use GraphicsView events.</summary>
    public static bool Attach(D3View view, object? platformView)
    {
        _ = view;
        _ = platformView;
        return false;
    }

    /// <summary>Removes what <see cref="Attach"/> added.</summary>
    public static void Detach(D3View view, object? platformView)
    {
        _ = view;
        _ = platformView;
    }
}
#endif
