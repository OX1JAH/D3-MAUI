// [snippet:maui-program]
using D3Net.Maui;

namespace MyApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>().UseD3();   // drives d3-timer from the display: transitions, forces, zoom
        return builder.Build();
    }
}
// [/snippet]
