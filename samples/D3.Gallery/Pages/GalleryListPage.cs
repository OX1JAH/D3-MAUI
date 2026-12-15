using D3Gallery.Charts;

namespace D3Gallery.Pages;

/// <summary>The chart list, grouped "Finance" / "D3 demos".</summary>
public sealed class GalleryListPage : ContentPage
{
    public GalleryListPage()
    {
        Title = "D3 Gallery";
        this.Bg();
        var list = new VerticalStackLayout { Padding = new Thickness(16, 8, 16, 24), Spacing = 0 };
        foreach (var group in GalleryCatalog.All.GroupBy(e => e.Group))
        {
            list.Add(new Label
            {
                Text = group.Key.ToUpperInvariant(),
                FontSize = 12,
                FontAttributes = FontAttributes.Bold,
                CharacterSpacing = 1.2,
                Margin = new Thickness(0, 20, 0, 6),
            }.Muted());
            foreach (var entry in group) list.Add(Row(entry));
        }
        Content = new ScrollView { Content = list };
    }

    private View Row(GalleryEntry entry)
    {
        var row = new Border
        {
            StrokeThickness = 0,
            Padding = new Thickness(0, 10),
            Content = new VerticalStackLayout
            {
                Spacing = 2,
                Children =
                {
                    new Label { Text = entry.Title, FontSize = 16 }.Ink(),
                    new Label { Text = entry.Description, FontSize = 12, LineBreakMode = LineBreakMode.TailTruncation }.Muted(),
                },
            },
        };
        row.Bg();
        var tap = new TapGestureRecognizer();
        tap.Tapped += async (_, _) => await Navigation.PushAsync(new ChartPage(entry));
        row.GestureRecognizers.Add(tap);
        SemanticProperties.SetDescription(row, entry.Title + ". " + entry.Description);

        var rule = new BoxView { HeightRequest = 1 }.Rule();
        return new VerticalStackLayout { Children = { row, rule } };
    }
}
