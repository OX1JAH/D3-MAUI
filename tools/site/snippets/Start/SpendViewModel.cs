// [snippet:spend-viewmodel]
using System.Collections.ObjectModel;

namespace MyApp;

public sealed class SpendViewModel
{
    // ObservableCollection<double> is an IReadOnlyList<double>: the chart re-renders on every change.
    public ObservableCollection<double> Spending { get; } = [12, 30, 18, 44, 27];

    public void AddDay(double amount) => Spending.Add(amount);
}
// [/snippet]
