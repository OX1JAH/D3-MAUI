// [snippet:spend-page]
namespace MyApp;

public sealed class SpendPage : ContentPage
{
    public SpendPage()
    {
        var chart = new SpendChart { HeightRequest = 160 };
        chart.Show([12, 30, 18, 44, 27]);   // renders once the view has a size

        var update = new Button { Text = "Update" };
        update.Clicked += (_, _) => chart.Show([20, 14, 38, 26, 41]);   // animates: UpdateDuration > 0

        Content = new VerticalStackLayout { Padding = 16, Spacing = 12, Children = { chart, update } };
    }
}
// [/snippet]
