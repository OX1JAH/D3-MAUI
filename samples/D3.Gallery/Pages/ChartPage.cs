using D3Gallery.Charts;
using D3Net.Maui;

namespace D3Gallery.Pages;

/// <summary>One chart: title, one-line description, the chart, "Tooltips", "Labels" and "Gridlines" switches, a
/// "Crosshair" picker, and "Update data" when the entry supports it.</summary>
public sealed class ChartPage : ContentPage
{
    public ChartPage(GalleryEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        Title = entry.Title;
        this.Bg();
        var chart = entry.Create();

        var grid = new Grid
        {
            Padding = new Thickness(16),
            RowSpacing = 12,
            RowDefinitions = { new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto) },
        };
        grid.Add(new Label { Text = entry.Description, FontSize = 13 }.Muted(), 0, 0);

        var frame = new Border { Padding = new Thickness(12), StrokeThickness = 1, Content = chart, MinimumHeightRequest = 240 };
        frame.Framed();
        grid.Add(frame, 0, 1);

        var bar = new HorizontalStackLayout { Spacing = 16 };
        if (entry.Update is { } update)
        {
            var button = new Button { Text = "Update data", HorizontalOptions = LayoutOptions.Start }.Accent();
            button.Clicked += (_, _) => update(chart);
            bar.Add(button);
        }
        bar.Add(Toggle("Tooltips", chart, ChartProperties.IsTooltipEnabled));
        // Labels apply to the chart hosts (D3Chart / D3CanvasChart), which all gallery entries are.
        bar.Add(Toggle("Labels", chart, ChartProperties.ShowDataLabels));
        bar.Add(Toggle("Gridlines", chart, ChartProperties.ShowGridLines));
        bar.Add(CrosshairPicker(chart));
        grid.Add(new ScrollView { Orientation = ScrollOrientation.Horizontal, Content = bar }, 0, 2);
        Content = grid;
    }

    /// <summary>Crosshair: Auto (the chart's choice), None, X (vertical line), Y (horizontal line) or Both.</summary>
    private static View CrosshairPicker(View chart)
    {
        (string Name, TooltipCrosshair Value)[] options =
            [("Auto", TooltipCrosshair.Auto), ("None", TooltipCrosshair.None), ("X", TooltipCrosshair.Vertical), ("Y", TooltipCrosshair.Horizontal), ("Both", TooltipCrosshair.Both)];
        var picker = new Picker { ItemsSource = options.Select(o => o.Name).ToList(), WidthRequest = 90 };
        var current = chart.GetValue(ChartProperties.Crosshair) is TooltipCrosshair c ? c : TooltipCrosshair.Auto;
        picker.SelectedIndex = Math.Max(0, Array.FindIndex(options, o => o.Value == current));
        picker.SelectedIndexChanged += (_, _) =>
        {
            if (picker.SelectedIndex >= 0) chart.SetValue(ChartProperties.Crosshair, options[picker.SelectedIndex].Value);
        };
        SemanticProperties.SetDescription(picker, "Crosshair");
        var label = new Label { Text = "Crosshair", FontSize = 13, VerticalOptions = LayoutOptions.Center }.Muted();
        return new HorizontalStackLayout { Spacing = 6, Children = { label, picker } };
    }

    private static View Toggle(string text, View chart, BindableProperty property)
    {
        var toggle = new Switch { IsToggled = chart.GetValue(property) is true };
        toggle.Toggled += (_, e) => chart.SetValue(property, e.Value);
        var label = new Label { Text = text, FontSize = 13, VerticalOptions = LayoutOptions.Center }.Muted();
        SemanticProperties.SetDescription(toggle, text);
        return new HorizontalStackLayout { Spacing = 6, Children = { label, toggle } };
    }
}
