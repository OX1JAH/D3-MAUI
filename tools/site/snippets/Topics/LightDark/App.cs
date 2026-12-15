using D3Net.Maui;

namespace MyApp.LightDark;

// [snippet:light-dark-app]
public sealed class App : Application
{
    public App()
    {
        ApplyTheme();
        RequestedThemeChanged += (_, _) => ApplyTheme();   // the user switched light/dark
    }

    // Only color-scheme is set: every other token takes its built-in light or dark value.
    private void ApplyTheme() =>
        DesignTokens.Global.Set(ChartTokens.ColorScheme, RequestedTheme == AppTheme.Dark ? "dark" : "light");
}
// [/snippet]
