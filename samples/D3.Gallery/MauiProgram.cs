using D3Net.Maui;

namespace D3Gallery;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>().UseD3();
        return builder.Build();
    }
}
