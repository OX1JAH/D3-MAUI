// [snippet:spend-bars]
using D3Net;
using D3Net.Maui;
using Microsoft.Maui.Graphics;

namespace MyApp;

// The canvas host: no element tree, draw straight onto the MAUI canvas with D3 scales.
public sealed class SpendBars : D3CanvasChart<IReadOnlyList<double>>
{
    protected override void Draw(ICanvas canvas, RectF bounds, IReadOnlyList<double> data)
    {
        var x = D3.ScaleBand<int>().Domain(Enumerable.Range(0, data.Count)).Range([bounds.Left, bounds.Right]).Padding(0.2);
        var y = D3.ScaleLinear().Domain([0, data.Max()]).Range([bounds.Bottom, bounds.Top]);
        canvas.FillColor = Color(ChartTokens.Accent);   // the accent token: this chart's, else the app's
        for (int i = 0; i < data.Count; i++)
        {
            float top = (float)y.Invoke(data[i]);
            canvas.FillRectangle((float)x.Invoke(i)!.Value, top, (float)x.Bandwidth(), bounds.Bottom - top);
        }
    }
}
// [/snippet]
