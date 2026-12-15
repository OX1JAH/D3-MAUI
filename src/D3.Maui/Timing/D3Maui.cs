using Microsoft.Maui.Hosting;

namespace D3Net.Maui;

/// <summary>
/// One-call setup of D3 for a MAUI app: installs a <see cref="MauiTimerHost"/> as the d3-timer host
/// (<see cref="TimerScheduler.Default"/>) and as the drag/zoom/brush timeout host (<see cref="DragTimeouts.Default"/>),
/// so transitions, force simulations, zoom animations and gesture timeouts run on the UI thread.
/// <code>
/// builder.UseMauiApp&lt;App&gt;().UseD3();      // MauiProgram.cs
/// // or, anywhere on the UI thread: D3Maui.Initialize(Application.Current!.Dispatcher);
/// </code>
/// <see cref="D3View"/> also initializes on first use with its own dispatcher when nothing was installed.
/// </summary>
public static class D3Maui
{
    private static readonly Lock Gate = new();

    /// <summary>The installed host, or null before initialization.</summary>
    public static MauiTimerHost? TimerHost { get; private set; }

    /// <summary>Whether <see cref="Initialize(IDispatcher, IFrameSource?)"/> has run.</summary>
    public static bool IsInitialized => TimerHost != null;

    /// <summary>When true, chart hosts skip update animations (mirror the app's reduce-motion setting here).</summary>
    public static bool ReduceMotion { get; set; }

    /// <summary>Installs the MAUI timer/timeout host on <paramref name="dispatcher"/> (the UI dispatcher).
    /// Calling it again replaces the host (do that only while no transition is running).</summary>
    public static MauiTimerHost Initialize(IDispatcher dispatcher, IFrameSource? frames = null)
    {
        ArgumentNullException.ThrowIfNull(dispatcher);
        lock (Gate)
        {
            var host = new MauiTimerHost(dispatcher, frames);
            TimerScheduler.Default.Host = host;
            DragTimeouts.Default = host;
            TimerHost = host;
            return host;
        }
    }

    /// <summary>Initializes once (no-op when a host is installed).</summary>
    internal static void EnsureInitialized(IDispatcher? dispatcher)
    {
        if (IsInitialized || dispatcher is null) return;
        lock (Gate)
        {
            if (!IsInitialized) Initialize(dispatcher);
        }
    }

    /// <summary>Registers D3 initialization with the app builder (runs on the UI thread at startup).</summary>
    public static MauiAppBuilder UseD3(this MauiAppBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.Services.AddSingleton<IMauiInitializeService, D3InitializeService>();
        return builder;
    }

    private sealed class D3InitializeService : IMauiInitializeService
    {
        public void Initialize(IServiceProvider services) =>
            EnsureInitialized(Dispatcher.GetForCurrentThread() ?? services.GetService<IDispatcher>());
    }
}
