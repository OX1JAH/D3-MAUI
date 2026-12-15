using D3Gallery.Charts;
using D3Gallery.Pages;
using D3Net.Maui;

namespace D3Gallery;

public sealed class App : Application
{
    public App()
    {
        ApplyTheme();
        RequestedThemeChanged += (_, _) => ApplyTheme();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = new Window(new NavigationPage(new GalleryListPage())) { Title = "D3 Gallery" };
        return window;
    }

    private void ApplyTheme() => GalleryTheme.Apply(DesignTokens.Global, RequestedTheme == AppTheme.Dark);
}
