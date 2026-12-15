using D3Net.Maui;

namespace D3Gallery.Pages;

/// <summary>Page colours taken from the SAME token set the charts draw with (<see cref="DesignTokens.Global"/>), so a
/// chart's ink and the surface behind it can never come from two different themes.</summary>
internal static class Ui
{
    private static Color Token(string name, Color fallback) => DesignTokens.Global.GetColor(name) ?? fallback;

    /// <summary>Applies <paramref name="apply"/> now and again whenever the tokens change, while the element is loaded.</summary>
    private static T Themed<T>(this T element, Action<T> apply) where T : VisualElement
    {
        void Run() => apply(element);
        void OnChanged(object? sender, EventArgs e) => element.Dispatcher.Dispatch(Run);
        Run();
        element.Loaded += (_, _) => { Run(); DesignTokens.Global.Changed -= OnChanged; DesignTokens.Global.Changed += OnChanged; };
        element.Unloaded += (_, _) => DesignTokens.Global.Changed -= OnChanged;
        return element;
    }

    public static T Bg<T>(this T element) where T : VisualElement =>
        element.Themed(e => e.BackgroundColor = Token("bg", Colors.White));

    public static Border Framed(this Border border) =>
        border.Themed(b => { b.BackgroundColor = Token("bg", Colors.White); b.Stroke = Token("rule-faint", Colors.LightGray); });

    public static BoxView Rule(this BoxView box) => box.Themed(b => b.Color = Token("rule-faint", Colors.LightGray));

    public static Button Accent(this Button button) =>
        button.Themed(b => { b.BackgroundColor = Token("accent", Colors.Blue); b.TextColor = Token("on-accent", Colors.White); });

    public static Label Ink(this Label label) => label.Themed(l => l.TextColor = Token("ink", Colors.Black));

    public static Label Muted(this Label label) => label.Themed(l => l.TextColor = Token("muted", Colors.Gray));
}
