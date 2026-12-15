using Microsoft.Maui.Graphics;

namespace D3Net.Maui.Tests;

/// <summary>An SVG document + renderer for tests.</summary>
public sealed class TestScene
{
    public TestScene(string svgMarkup, float width = 200, float height = 100)
    {
        if (!svgMarkup.Contains("xmlns=", StringComparison.Ordinal))
            svgMarkup = svgMarkup.Replace("<svg", "<svg xmlns=\"http://www.w3.org/2000/svg\" xmlns:xlink=\"http://www.w3.org/1999/xlink\"", StringComparison.Ordinal);
        // Parse as XML (exact SVG namespaces), then move into an HTML document with a window, as in a browser page.
        var parsed = DomDocument.ParseXml(svgMarkup, "image/svg+xml");
        Document = DomDocument.CreateHtmlDocument();
        Root = (DomElement)Document.AdoptNode(parsed.DocumentElement!);
        Document.Body!.AppendChild(Root);
        Renderer = new DomCanvasRenderer(new DesignTokens()) { TextMeasurer = ApproximateTextMeasurer.Instance, MeasureWithCanvas = false };
        Renderer.Attach(Document);
        Viewport = new RectF(0, 0, width, height);
    }

    public DomDocument Document { get; }
    public DomElement Root { get; }
    public DomCanvasRenderer Renderer { get; }
    public RectF Viewport { get; set; }

    public DomElement this[string id] => Document.GetElementById(id) ?? throw new KeyNotFoundException(id);

    /// <summary>Renders into a fresh recording canvas.</summary>
    public RecordingCanvas Paint()
    {
        var canvas = new RecordingCanvas();
        Renderer.Render(canvas, Root, Viewport);
        Assert.Equal(0, canvas.SaveDepth);
        return canvas;
    }

    /// <summary>Lays out without painting.</summary>
    public TestScene Layout()
    {
        Renderer.Update(Root, Viewport);
        return this;
    }
}

/// <summary>A dispatcher whose queued work runs only when the test pumps it.</summary>
public sealed class ManualDispatcher : IDispatcher
{
    private readonly List<(double Due, Action Action)> _queue = [];

    public double Now { get; private set; }
    public bool IsDispatchRequired => false;
    public int Pending => _queue.Count;
    public List<ManualTimer> Timers { get; } = [];

    public bool Dispatch(Action action)
    {
        _queue.Add((Now, action));
        return true;
    }

    public bool DispatchDelayed(TimeSpan delay, Action action)
    {
        _queue.Add((Now + delay.TotalMilliseconds, action));
        return true;
    }

    public IDispatcherTimer CreateTimer()
    {
        var t = new ManualTimer();
        Timers.Add(t);
        return t;
    }

    /// <summary>Runs everything due by now (including work queued while running); returns how many ran.</summary>
    public int RunPending()
    {
        int ran = 0;
        while (true)
        {
            int i = _queue.FindIndex(q => q.Due <= Now);
            if (i < 0) return ran;
            var a = _queue[i].Action;
            _queue.RemoveAt(i);
            a();
            ran++;
        }
    }

    /// <summary>Advances the clock and runs what became due, in due order.</summary>
    public void Advance(double ms)
    {
        double end = Now + ms;
        while (true)
        {
            var next = _queue.Where(q => q.Due <= end).OrderBy(q => q.Due).Cast<(double, Action)?>().FirstOrDefault();
            if (next is null) break;
            Now = Math.Max(Now, next.Value.Item1);
            RunPending();
        }
        Now = end;
        RunPending();
    }
}

public sealed class ManualTimer : IDispatcherTimer
{
    public TimeSpan Interval { get; set; }
    public bool IsRepeating { get; set; } = true;
    public bool IsRunning { get; private set; }
    public event EventHandler? Tick;
    public void Start() => IsRunning = true;
    public void Stop() => IsRunning = false;
    public void Fire() => Tick?.Invoke(this, EventArgs.Empty);
}
