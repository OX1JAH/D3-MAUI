namespace D3Net.Maui;

/// <summary>Chooses the frame source for the platform.</summary>
internal static class PlatformFrames
{
    public static IFrameSource Create(IDispatcher dispatcher)
    {
#if IOS || MACCATALYST
        return new DisplayLinkFrameSource();
#else
        return new DispatcherFrameSource(dispatcher);
#endif
    }
}
