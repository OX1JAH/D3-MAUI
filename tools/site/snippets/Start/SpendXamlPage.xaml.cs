// [snippet:spend-xaml-cs]
namespace MyApp;

public partial class SpendXamlPage : ContentPage
{
    public SpendXamlPage()
    {
        InitializeComponent();
        BindingContext = new SpendViewModel();
    }
}
// [/snippet]
