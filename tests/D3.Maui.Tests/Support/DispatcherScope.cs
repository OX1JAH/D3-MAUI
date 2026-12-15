using Microsoft.Maui.Dispatching;

namespace D3Net.Maui.Tests;

/// <summary>Makes <see cref="Dispatcher.GetForCurrentThread"/> (and so every new BindableObject's Dispatcher)
/// return a <see cref="ManualDispatcher"/> while alive.</summary>
public sealed class DispatcherScope : IDisposable
{
    private static readonly Provider Shared = new();

    public DispatcherScope()
    {
        DispatcherProvider.SetCurrent(Shared);
        Shared.Current = Dispatcher = new ManualDispatcher();
    }

    public ManualDispatcher Dispatcher { get; }

    public void Dispose() => Shared.Current = null;

    private sealed class Provider : IDispatcherProvider
    {
        public ManualDispatcher? Current { get; set; }
        public IDispatcher? GetForCurrentThread() => Current;
    }
}
