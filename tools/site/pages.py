"""The website's pages (everything under site/ except site/api/, which api_gen.py writes).
Run through build.py. Code samples come from compiled sources only: the gallery, src/, or the compile-check
project in tools/site/snippets (see source.snippet)."""
import os
import re

import source as src
from shell import GH, NAME, SITE, code, esc, json_ld, page, prefix, version_html, SITE_URL

API = None  # source.ApiLinks, set in main()


# ---------------------------------------------------------------- small helpers

def img(p, cid, alt, size="900x520", state="hover", lazy=True, theme="light"):
    b = f"{p}assets/charts/{cid}-{size}"
    w, h = (1800, 1040) if size == "900x520" else (780, 600)
    lazy_attr = 'loading="lazy" decoding="async" ' if lazy else ""
    return (f'<img {lazy_attr}data-light="{b}-light-{state}.png" data-dark="{b}-dark-{state}.png" '
            f'src="{b}-{theme}-{state}.png" alt="{esc(alt)}" width="{w}" height="{h}">')


def pic(p, cid, alt, state="hover", lazy=True):
    """The desktop render, swapped for the phone render on narrow screens; both follow the page theme."""
    b = f"{p}assets/charts/{cid}-390x300"
    return (f'<picture><source media="(max-width: 560px)" data-light="{b}-light-{state}.png" data-dark="{b}-dark-{state}.png" '
            f'srcset="{b}-light-{state}.png" width="780" height="600">{img(p, cid, alt, state=state, lazy=lazy)}</picture>')


def fixed_img(p, cid, alt, size, theme, state):
    w, h = (1800, 1040) if size == "900x520" else (780, 600)
    return (f'<img loading="lazy" decoding="async" src="{p}assets/charts/{cid}-{size}-{theme}-{state}.png" '
            f'alt="{esc(alt)}" width="{w}" height="{h}">')


def tabs(pfx, label, items):
    t = "".join(f'<button role="tab" id="{pfx}-t{i}" aria-controls="{pfx}-p{i}" aria-selected="{"true" if i == 0 else "false"}" tabindex="{0 if i == 0 else -1}">{esc(n)}</button>' for i, (n, _) in enumerate(items))
    pn = "".join(f'<div role="tabpanel" id="{pfx}-p{i}" aria-labelledby="{pfx}-t{i}"{"" if i == 0 else " hidden"}>{c}</div>' for i, (_, c) in enumerate(items))
    return f'<div class="tabs" data-tabs><div role="tablist" aria-label="{esc(label)}">{t}</div>{pn}</div>'


def table(head, rows, cls=""):
    return (f'<div class="table-wrap{" " + cls if cls else ""}"><table><thead><tr>' + "".join(f"<th>{h}</th>" for h in head) + "</tr></thead><tbody>"
            + "".join("<tr>" + "".join(f"<td>{c}</td>" for c in r) + "</tr>" for r in rows) + "</tbody></table></div>")


def snip(name, lang="csharp"):
    return code(src.snippet(name), lang)


def long_code(text, lang="csharp"):
    return code(text, lang).replace('<div class="code"', '<div class="code code--long"', 1)


def c(s):
    return f"<code>{esc(s)}</code>"


def ul(items):
    return "<ul>" + "".join(f"<li>{i}</li>" for i in items) + "</ul>"


NOTE = ('<div class="note"><strong>Pre-release.</strong> Runs on Mac Catalyst and iOS. Android and Windows are not built '
        'yet, and there is no NuGet package: reference the projects from source.</div>')

# ---------------------------------------------------------------- guide structure

TOPICS = [
    ("guides/scales-axes.html", "Scales and axes", "Axes over any D3 scale: ticks, formats, gridlines, plot lines and bands, radial axes, colour legends."),
    ("guides/tooltips.html", "Tooltips and crosshair", "Element and nearest-point tooltips, the axis-aware crosshair and its badges, and how to change them."),
    ("guides/labels.html", "Labels", "Data labels placed from each mark's shape, collision handling, titles, legends and canvas labels."),
    ("guides/input.html", "Input", "Hover, tap, drag, zoom and brush with mouse, trackpad and touch."),
    ("guides/transitions.html", "Transitions and timers", "Animated updates, d3-transition and d3-timer on the display's frame clock."),
    ("guides/theming.html", "Theming", "Every colour and the font as a named token, set app-wide, per chart or per property."),
    ("guides/light-dark.html", "Light and dark", "Following the system appearance with the built-in looks or your own."),
    ("guides/from-javascript.html", "Coming from D3 in JavaScript", "How D3 names map to C#, and what is different."),
    ("guides/platforms.html", "Platforms and limits", "What runs where, input per platform, and the SVG features not drawn yet."),
]
START = [
    ("guides/index.html", "Guides", "Everything about using D3-MAUI: setup, the chart hosts, a cookbook of every gallery chart and topic guides."),
    ("guides/getting-started.html", "Getting started", "Reference the projects, turn the library on in MauiProgram, and put a first chart on a page in C# and XAML."),
    ("guides/chart-hosts.html", "The two chart hosts", "D3Chart and D3CanvasChart: when to use which, the render cycle, data binding, redraws and sizing."),
]


def cookbook_entries():
    return src.catalog()


def all_guides():
    seq = [(f, t, d, "Start") for f, t, d in START]
    seq.append(("guides/charts/index.html", "Chart cookbook", "Every gallery chart with its source, data shape and renders.", "Cookbook"))
    for e in cookbook_entries():
        seq.append((f"guides/charts/{e['id']}.html", e["title"], e["desc"], "Cookbook"))
    seq += [(f, t, d, "Topics") for f, t, d in TOPICS]
    return seq


def docnav(file, p):
    seq = all_guides()
    out, section = [], None
    for f, t, _, s in seq:
        if s != section:
            if section is not None:
                out.append("</div>")
            out.append(f'<div class="docnav-group"><p class="docnav-h">{esc(s)}</p>')
            section = s
        cur = ' aria-current="page"' if f == file else ""
        sub = " docnav-sub" if f.startswith("guides/charts/") and not f.endswith("index.html") else ""
        out.append(f'<a class="docnav-a{sub}" href="{p}{f}"{cur}>{esc(t)}</a>')
    out.append("</div>")
    return ('<aside class="docside"><details class="docnav" open data-docnav><summary>Guides menu</summary>'
            f'<nav aria-label="Guides">{"".join(out)}</nav></details></aside>')


def pager(file, p):
    seq = all_guides()
    i = next(k for k, g in enumerate(seq) if g[0] == file)
    parts = []
    if i > 0:
        parts.append(f'<a class="pager-prev" rel="prev" href="{p}{seq[i - 1][0]}"><span>Previous</span>{esc(seq[i - 1][1])}</a>')
    else:
        parts.append("<span></span>")
    if i < len(seq) - 1:
        parts.append(f'<a class="pager-next" rel="next" href="{p}{seq[i + 1][0]}"><span>Next</span>{esc(seq[i + 1][1])}</a>')
    return f'<nav class="pager" aria-label="Previous and next">{"".join(parts)}</nav>'


def toc(article):
    heads = re.findall(r'<h2 id="([\w-]+)">(.*?)</h2>', article)
    if len(heads) < 2:
        return ""
    items = "".join(f'<li><a href="#{i}">{t}</a></li>' for i, t in heads)
    return f'<nav class="toc" aria-label="On this page"><p>On this page</p><ol>{items}</ol></nav>'


def guide(file, title, desc, article, eyebrow="Guides", lede=None, image=None, image_alt=None):
    p = prefix(file)
    head = f'<p class="eyebrow">{esc(eyebrow)}</p><h1>{esc(title)}</h1>'
    if lede:
        head += f'<p class="lede">{lede}</p>'
    body = (f'<div class="wrap doc">{docnav(file, p)}<article>{head}{toc(article)}{article}'
            f'{pager(file, p)}</article></div>')
    page(file, f"{title} · {NAME}", desc, body, "guides", image=image, image_alt=image_alt)


# ---------------------------------------------------------------- home

def home():
    file = "index.html"
    p = ""
    entries = {e["id"]: e for e in cookbook_entries()}
    show = ["pair-bars", "burndown", "donut", "stacked-area", "us-map", "chord"]
    themes = [("paper", "Paper", "#F2F1EF", "#0072CE"), ("midnight", "Midnight", "#0A0E14", "#2E9BFF"),
              ("neutral-light", "Neutral light", "#FFFFFF", "#0077CC"), ("neutral-dark", "Neutral dark", "#000000", "#00AAFF"),
              ("extremo-dark", "Extremo dark", "#000000", "#00AAFF"), ("extremo-light", "Extremo light", "#FFFFFF", "#00AAFF")]
    modules = sorted(set(src.d3_member_modules().values()))
    body = f'''
<section class="section section--flush hero"><div class="wrap">
<p class="eyebrow">D3 7.9.2 in C# · Version {version_html()}</p>
<h1>D3 for .NET MAUI.</h1>
<p class="lede">Every D3 module, ported to C# and drawn natively on a MAUI canvas. Write the D3 code you already know, feed it your data, and get charts with axes, crosshairs, tooltips and labels on iOS and Mac.</p>
<div class="actions"><a class="btn btn--primary" href="guides/getting-started.html">Get started</a><a class="btn" href="charts.html">Browse charts</a><a class="btn" href="api/index.html">API reference</a></div>
<div class="tags"><span>.NET 10</span><span>C# 14</span><span>MAUI 10</span><span>iOS</span><span>Mac Catalyst</span><span>No WebView</span></div>
{NOTE}
<div class="hero__shot">{pic(p, "forecast-line", "Balance forecast line chart with a crosshair, axis value badges and a tooltip listing high, balance and low", lazy=False)}</div>
</div></section>

<section class="section"><div class="wrap">
<p class="eyebrow">The port</p><h2>All of D3, not a lookalike</h2>
<p class="lede">The library follows D3's source module by module and is checked against the original test suites and against values produced by D3 itself.</p>
<div class="stats"><div><b>30</b><span>D3 modules</span></div><div><b>578</b><span>Exports covered</span></div><div><b>6,000+</b><span>Tests</span></div><div><b>17</b><span>Gallery charts</span></div></div>
<ul class="modules">{"".join(f'<li><a href="api/{m}.html">d3-{m}</a></li>' if API.href(m + ".html") else f"<li>d3-{m}</li>" for m in modules)}</ul>
</div></section>

<section class="section"><div class="wrap">
<p class="eyebrow">Same code</p><h2>If you know D3, you know this</h2>
<p class="lede">Names keep D3's meaning in C# casing. Everything hangs off one static class, <code>D3</code>. <a href="guides/from-javascript.html">Coming from JavaScript</a>.</p>
{tabs("lang", "Language", [("C#", snip("js-line-cs")), ("JavaScript", snip("js-line-js", "js"))])}
</div></section>

<section class="section"><div class="wrap">
<p class="eyebrow">Quick start</p><h2>A chart is a view you feed data</h2>
<p class="lede">Subclass a chart host, draw with D3, then call <code>Show</code> or bind <code>Data</code>. <a href="guides/getting-started.html">Getting started</a>.</p>
{tabs("qs", "Quick start", [("Chart", snip("spend-chart")), ("Page", snip("spend-page")), ("XAML", snip("spend-xaml", "xml")), ("Set up", snip("csproj-reference", "xml") + snip("maui-program"))])}
</div></section>

<section class="section"><div class="wrap">
<p class="eyebrow">What you get</p><h2>What's in the box</h2>
<div class="grid grid--3">
<div class="feature"><span class="n">01</span><h3>Native drawing</h3><p>D3 output is painted on a MAUI canvas. No WebView and no JavaScript engine in your app.</p></div>
<div class="feature"><span class="n">02</span><h3>Axes from scales</h3><p>Declare an axis over any D3 scale. Ticks, minor ticks, gridlines and labels come from the scale, and margins are measured for you.</p></div>
<div class="feature"><span class="n">03</span><h3>Crosshair and tooltips</h3><p>Hover or touch snaps to your data. Each axis shows the exact value, and the tooltip lists every series with its format and unit.</p></div>
<div class="feature"><span class="n">04</span><h3>Labels that fit</h3><p>Data labels are placed from each mark's shape, kept inside the view, and hidden or nudged when they would collide.</p></div>
<div class="feature"><span class="n">05</span><h3>Interaction</h3><p>d3-zoom, d3-brush and d3-drag work with mouse, wheel, touch and pinch. Transitions run on the display's frame clock.</p></div>
<div class="feature"><span class="n">06</span><h3>Themeable</h3><p>Every colour and the font is a named token with a built-in default. Set your own once and every chart follows, in light or dark.</p></div>
</div></div></section>

<section class="section"><div class="wrap">
<p class="eyebrow">Charts</p><h2>From the gallery app</h2>
<p class="lede">Every chart image on this site is drawn by the library on the Apple canvas, not mocked up. Each one has a cookbook page with its full source.</p>
<div class="showcase">{"".join(f'<a href="guides/charts/{cid}.html">{img(p, cid, entries[cid]["title"] + " chart")}<span>{esc(entries[cid]["title"])}</span></a>' for cid in show)}</div>
<p class="count"><a href="charts.html">See all 17 charts</a> · <a href="guides/charts/index.html">Chart cookbook</a></p>
</div></section>

<section class="section"><div class="wrap">
<p class="eyebrow">Themes</p><h2>Try a theme on this page</h2>
<p class="lede">The chart images switch between their light and dark renders with the page. Charts in your app take their colours from <a href="guides/theming.html">tokens</a>.</p>
<div class="themes">{"".join(f'<button type="button" data-theme-btn="{t}" aria-pressed="{"true" if t == "paper" else "false"}"><span class="chip" style="background:{bg}"><i style="background:{ac}"></i></span><span class="name">{n}</span></button>' for t, n, bg, ac in themes)}</div>
</div></section>
'''
    ld = json_ld({
        "@context": "https://schema.org", "@type": "SoftwareSourceCode", "name": NAME,
        "description": "A full C# port of D3 7.9.2 with a .NET MAUI rendering layer: native charts with axes, crosshairs, tooltips and labels.",
        "url": SITE_URL, "codeRepository": GH, "programmingLanguage": "C#",
        "runtimePlatform": ".NET 10", "targetProduct": {"@type": "SoftwareApplication", "name": ".NET MAUI", "operatingSystem": "iOS, macOS (Mac Catalyst)"},
        "image": SITE_URL + "assets/social/card.png",
    })
    page(file, f"{NAME}: D3 for .NET MAUI", "A full C# port of D3 7.9.2 with a .NET MAUI layer: native charts with axes, crosshairs, tooltips and labels.",
         body, None, extra_head=ld)


# ---------------------------------------------------------------- charts gallery

def charts_page():
    figs = "".join(
        f'<figure data-group="{esc(e["group"])}" data-name="{esc(e["title"])}" data-id="{e["id"]}"><a class="frame" href="guides/charts/{e["id"]}.html" aria-label="{esc(e["title"])}: source and guide">'
        f'<img loading="lazy" decoding="async" src="assets/charts/{e["id"]}-900x520-light-hover.png" alt="{esc(e["title"])} chart" width="1800" height="1040"></a>'
        f'<figcaption><a href="guides/charts/{e["id"]}.html">{esc(e["title"])}</a><span class="g">{esc(e["group"])}</span></figcaption><p>{esc(e["desc"])}</p></figure>'
        for e in cookbook_entries())
    body = f'''
<section class="section section--flush"><div class="wrap">
<p class="eyebrow">Charts</p><h1 class="page-h1">Every gallery chart</h1>
<p class="lede page-lede">Drawn by the library on the Apple canvas at desktop and phone sizes, in light and dark. Open a chart for its source and how to use it.</p>
<div class="toolbar">
<div class="group" role="group" aria-label="Group"><button type="button" data-group-btn="all" aria-pressed="true">All</button><button type="button" data-group-btn="Finance" aria-pressed="false">Finance</button><button type="button" data-group-btn="D3 demos" aria-pressed="false">D3 demos</button></div>
<span class="spacer"></span>
<div class="group" role="group" aria-label="Appearance"><button type="button" data-variant-btn="light" aria-pressed="true">Light</button><button type="button" data-variant-btn="dark" aria-pressed="false">Dark</button></div>
<div class="group" role="group" aria-label="Size"><button type="button" data-size-btn="900x520" aria-pressed="true">Desktop</button><button type="button" data-size-btn="390x300" aria-pressed="false">Phone</button></div>
<div class="group" role="group" aria-label="Tooltip"><button type="button" data-hover-btn="hover" aria-pressed="true">Tooltip</button><button type="button" data-hover-btn="plain" aria-pressed="false">Plain</button></div>
<input type="search" data-search placeholder="Search charts" aria-label="Search charts">
</div>
<p class="count" data-count aria-live="polite"></p>
<div class="gallery" data-gallery data-variant="light" data-size="900x520">{figs}</div>
</div></section>
'''
    page("charts.html", f"Charts · {NAME}", "Every chart in the D3-MAUI gallery, at desktop and phone sizes, in light and dark, with its source.",
         body, "charts", image="assets/social/charts/index.png", image_alt="D3-MAUI chart gallery: a stacked area chart drawn by the library")


# ---------------------------------------------------------------- guides index

def guides_index():
    file = "guides/index.html"
    p = prefix(file)
    start = "".join(f'<a class="card" href="{p}{f}"><b>{esc(t)}</b><span>{esc(d)}</span></a>' for f, t, d in START[1:])
    topics = "".join(f'<a class="card" href="{p}{f}"><b>{esc(t)}</b><span>{esc(d)}</span></a>' for f, t, d in TOPICS)
    charts = "".join(f'<li><a href="{p}guides/charts/{e["id"]}.html">{esc(e["title"])}</a> <span class="muted">· {esc(e["group"])}</span></li>' for e in cookbook_entries())
    art = f'''
{NOTE}
<h2 id="start">Start here</h2>
<div class="cards">{start}</div>
<h2 id="cookbook">Chart cookbook</h2>
<p>One page per gallery chart: the renders, the full source, the data it expects and how to adapt it. <a href="{p}guides/charts/index.html">Open the cookbook</a>.</p>
<ul class="cols">{charts}</ul>
<h2 id="topics">Topics</h2>
<div class="cards">{topics}</div>
<h2 id="api">API reference</h2>
<p>Every type and member of the D3 port and the MAUI layer: <a href="{p}api/index.html">API reference</a>.</p>
'''
    guide(file, "Guides", START[0][2], art, eyebrow="Documentation",
          lede="How to set up D3-MAUI, how the chart hosts work, and how each gallery chart is built.")


# ---------------------------------------------------------------- getting started

def getting_started():
    file = "guides/getting-started.html"
    p = prefix(file)
    art = f'''
{NOTE}
<h2 id="requirements">Requirements</h2>
<ul>
<li>The .NET 10 SDK. The repository pins it in <code>global.json</code> (10.0.401, latest patch).</li>
<li>The <code>maui-maccatalyst</code> and <code>ios</code> workloads, and Xcode, for the Apple targets.</li>
<li>Your app on .NET MAUI 10 (the library uses Microsoft.Maui.Controls 10.0.20, so 10.0.20 or later works).</li>
</ul>
{code("dotnet workload install maui-maccatalyst ios" + chr(10) + "git clone " + GH + ".git", "bash")}

<h2 id="reference">Reference the projects</h2>
<p>There is no NuGet package yet. Add a project reference to <code>src/D3.Maui/D3.Maui.csproj</code> in your app's <code>.csproj</code>. It brings the D3 port (<code>src/D3</code>) with it. The property keeps the clone's location in one place; in this example the clone is three folders up from the project, so change the path to yours.</p>
{snip("csproj-reference", "xml")}
{table(["Project", "Namespace", "What"], [
    ["<code>src/D3</code>", "<code>D3Net</code>", "The D3 port, behind the static class <code>D3</code>. Plain <code>net10.0</code>, no MAUI dependency."],
    ["<code>src/D3.Maui</code>", "<code>D3Net.Maui</code>", "Canvas rendering, input, timing, the chart hosts, axes, tooltips, labels and tokens. Targets <code>net10.0</code>, <code>net10.0-ios</code> and <code>net10.0-maccatalyst</code>."],
    ["<code>samples/D3.Gallery</code>", "<code>D3Gallery</code>", "The gallery app. Its chart classes are plain C# you can copy or compile into your app."]])}
<p>D3.Maui builds cleanly with <code>TreatWarningsAsErrors</code> and <code>latest-recommended</code> analysis, so it will not add warnings to a strict app.</p>

<h2 id="mauiprogram">Turn it on in MauiProgram</h2>
<p>Call <code>UseD3()</code> once. It installs the timer host that drives d3-timer from the display, so transitions, force simulations, zoom animations and gesture timeouts run.</p>
{snip("maui-program")}
<p><code>D3Maui.Initialize(dispatcher)</code> does the same without the builder, and a chart view also initialises the library on first use.</p>
<p>If a file imports both <code>D3Net</code> and <code>Microsoft.Maui.Graphics</code> and uses <code>Color</code>, add <code>using Color = Microsoft.Maui.Graphics.Color;</code>: both namespaces define a <code>Color</code>.</p>

<h2 id="first-chart">A first chart</h2>
<p>A chart is a MAUI view. Subclass {API.maui(p, "D3Chart", text="D3Chart<TData>")}, say what data it takes, and draw it in <code>Render</code> with ordinary D3 code. <code>svg</code> is a selection on the chart's root element; <code>bounds</code> is the area to draw in, in view coordinates.</p>
{snip("spend-chart")}
<p>Colours written as <code>var(--accent)</code> come from the <a href="{p}guides/theming.html">theme tokens</a>, so the chart follows light and dark without re-rendering. <code>Describe</code> gives screen readers a summary.</p>

<h2 id="csharp">Put it on a page in C#</h2>
<p>Create it like any view, give it a height, and call <code>Show</code>. Calling <code>Show</code> again with new data re-renders, animated here because <code>UpdateDuration</code> is set.</p>
{snip("spend-page")}

<h2 id="xaml">Put it on a page in XAML</h2>
<p>Import your namespace and bind <code>Data</code>. An <code>ObservableCollection</code> works: every change re-renders the chart, at most once per dispatcher turn.</p>
{snip("spend-xaml", "xml")}
{snip("spend-xaml-cs")}
{snip("spend-viewmodel")}

<h2 id="canvas">Or draw straight to the canvas</h2>
<p>For a static chart with no selections, transitions or element tooltips, {API.maui(p, "D3CanvasChart", text="D3CanvasChart<TData>")} skips the element tree: D3 scales and shapes draw on the MAUI <code>ICanvas</code>. It takes data the same way. <a href="{p}guides/chart-hosts.html">The two chart hosts</a> compares them.</p>
{snip("spend-bars")}

<h2 id="gallery">Use a gallery chart</h2>
<p>The 17 gallery charts are plain classes in <code>samples/D3.Gallery/Charts</code>. Copy the ones you want, or compile the folder into your app (the map needs its embedded GeoJSON):</p>
{snip("csproj-gallery", "xml")}
<p>Each chart's <a href="{p}guides/charts/index.html">cookbook page</a> shows how to place it and what data it takes.</p>

<h2 id="run-gallery">Run the gallery</h2>
{code("dotnet build samples/D3.Gallery/D3.Gallery.csproj -t:Run -f net10.0-maccatalyst   # on a Mac" + chr(10) + "dotnet test  D3.Core.slnf -p:D3MauiHeadless=true                            # library and tests only", "bash")}
<p>The gallery lists every chart. Each chart page has switches for tooltips, labels and gridlines, a crosshair picker, and an update button where the chart supports one.</p>
'''
    guide(file, "Getting started", START[1][2], art, lede="From a clone to a data-fed chart, in C# and in XAML.")


# ---------------------------------------------------------------- chart hosts

def chart_hosts():
    file = "guides/chart-hosts.html"
    p = prefix(file)
    props = src.members("src/D3.Maui/Charts/D3Chart.cs")
    prop_rows = [[f"<code>{esc(n)}</code>", f"<code>{esc(t)}</code>", d] for n, t, d in props]
    art = f'''
<h2 id="which">Which host</h2>
{table(["", API.maui(p, "D3Chart", text="D3Chart<TData>"), API.maui(p, "D3CanvasChart", text="D3CanvasChart<TData>")], [
    ["You write", "<code>Render(Selection svg, TData data, RectF bounds)</code>", "<code>Draw(ICanvas canvas, RectF bounds, TData data)</code>"],
    ["Drawing", "D3 selections on a C# element tree (SVG semantics), painted on the canvas", "Direct <code>ICanvas</code> calls; D3 shapes give <code>PathF</code> through <code>ToPathF</code>"],
    ["Updates", "Data joins reuse elements; <code>selection.Transition()</code> animates", "The whole chart is redrawn"],
    ["Interaction", "d3-zoom, d3-brush, d3-drag on elements; element tooltips (<code>.Tooltip(...)</code>)", "Axis and nearest-point tooltips (<code>TooltipTargets</code>, <code>FindTooltip</code>); no element mode"],
    ["Cost", "Keeps a scene of elements", "Records the drawing once and replays it; hovering repaints only the overlay"],
    ["Gallery", "forecast-line, share-bars, score-radial and all D3 demos except colour swatches", "forecast-line-canvas, pair-bars, burndown, color-swatches"]])}
<p>Both hosts share the data API, the axes, series, tooltips, labels, titles, legends and theme tokens. Start with <code>D3Chart</code>; move a static chart to <code>D3CanvasChart</code> when you want the lighter path. <a href="{p}guides/charts/forecast-line.html">Balance forecast</a> and <a href="{p}guides/charts/forecast-line-canvas.html">its canvas twin</a> draw the same chart both ways from one shared file.</p>

<h2 id="cycle">The render cycle</h2>
<p>Each render, both hosts:</p>
<ol>
<li>clear the series, radial axes and tooltip targets, then call <code>ConfigureAxes(data)</code>, where you declare axes and series;</li>
<li>arrange the title, subtitle, axis titles and legend, and reserve their space;</li>
<li>lay out the axes: nice the domains, range every scale to the plot in view coordinates, measure tick labels and reserve the margins;</li>
<li>call <code>Render</code> (or <code>Draw</code>) with the remaining plot rectangle;</li>
<li>paint gridlines under the marks and axes over them. Hover then repaints only the overlay: crosshair, badges and tooltip.</li>
</ol>
<p>Without data, <code>RenderEmpty</code> (or <code>DrawEmpty</code>) is called instead; the default clears everything.</p>
{snip("host-hooks")}
<p><code>Animated</code> is true only while rendering an update after the first render, when <code>UpdateDuration</code> is above zero and <code>D3Maui.ReduceMotion</code> is false. <code>IsFirstRender</code> is true during the first render with data.</p>

<h2 id="data">Data and redraws</h2>
<ul>
<li>Setting <code>Data</code> or calling <code>Show</code> renders once, on the next dispatcher turn. Several changes in one turn cost one render.</li>
<li><code>Show</code> with the same object re-renders anyway, for lists changed in place.</li>
<li>A value that implements <code>INotifyCollectionChanged</code>, such as <code>ObservableCollection</code>, re-renders on every change, coalesced the same way.</li>
<li><code>RenderNow()</code> renders at once; <code>Refresh()</code> schedules a render with the current data. Canvas charts use <code>Redraw()</code>.</li>
<li>Changing a token or a token property (<code>Accent</code>, <code>Ink</code> …) repaints without rendering again.</li>
<li>A data change hides the tooltip.</li>
</ul>
{snip("host-feeding")}

<h2 id="sizing">Sizing</h2>
<p>The hosts are <code>GraphicsView</code>s: they take the size their layout gives them and render again on every resize. In a stack, set <code>HeightRequest</code>; in a grid, use a star row. A chart that gets data while it is still 0×0 stores it and renders when it first gets a size.</p>
{snip("host-sizing")}
<p>Margins for axes, titles and legends are measured from the real text, so the plot shrinks to fit them. Gallery charts adapt to phone width; their renders at 390×300 are on every cookbook page.</p>

<h2 id="properties">Bindable properties</h2>
<p>The same set on both hosts (the table is generated from the <code>D3Chart</code> source). Tooltip settings are on the views: see <a href="{p}guides/tooltips.html">Tooltips</a>.</p>
{table(["Property", "Type", "What"], prop_rows)}
<p><code>ChartProperties</code> exposes the shared <code>BindableProperty</code> objects (<code>ShowDataLabels</code>, <code>ShowGridLines</code>, <code>CrosshairSnap</code>, <code>Crosshair</code>, <code>IsTooltipEnabled</code>), so a settings page can toggle them on any chart without knowing its type, as the gallery's chart page does:</p>
{code(src.excerpt("samples/D3.Gallery/Pages/ChartPage.cs", 'bar.Add(Toggle("Tooltips"', 'bar.Add(CrosshairPicker(chart));'))}
'''
    guide(file, "The two chart hosts", START[2][2], art, lede="D3Chart and D3CanvasChart: what each one does for you, and when to pick which.")


# ---------------------------------------------------------------- cookbook

ADAPT = {
    "forecast-line": [
        "Different data: <code>ForecastData</code> is one point per day with <code>Value</code>, <code>Low</code> and <code>High</code>, plus the index of today. Keep that shape, or change <code>ForecastLayout.Configure</code>, <code>Line</code> and <code>Band</code>, which are the only places that read it.",
        "Money format: the y axis uses <code>WithFormat(\"$~s\", \"$,.0f\")</code> for ticks and exact values. Use another d3-format specifier, or drop <code>MoneyTicks()</code> for d3's own tick format.",
        "No forecast band: remove the <code>PlotBands</code> line and the High/Low series.",
        "No animation: set <code>UpdateDuration = 0</code>.",
    ],
    "forecast-line-canvas": [
        "It shares <code>ForecastLayout</code> with the SVG version, so axes, series and tooltip stay identical: change them there.",
        "Colours are read with <code>Color(\"accent\")</code>, <code>Color(\"ink\")</code> …: any token name works, including your own.",
        "Labels go through <code>Labels(canvas)</code>, a <code>LabelPainter</code> with the chart's font and halo.",
    ],
    "pair-bars": [
        "More than two bars per month: add a series per bar with <code>Dodge = (slot, count, inner)</code>, and one band in the inner <code>x1</code> scale per bar.",
        "Colours: the series and the bars use <code>var(--positive)</code> and <code>var(--ink)</code>; change both places.",
        "Labels: <code>labels.FontSize</code> and <code>LabelCollision.Hide</code> keep them inside the bars; remove the <code>AddBar</code> calls for none.",
    ],
    "share-bars": [
        "Any list of label + value works; the chart ranks it itself.",
        "Show amounts on the axis instead of shares: change the x domain to <code>[0, max]</code> and the series' value to <code>r.Value</code>.",
        "The largest bar uses <code>var(--accent)</code> and the rest <code>var(--ink)</code>: change the fill lambda.",
    ],
    "burndown": [
        "The ideal line is linear from <code>StartBalance</code> to zero over <code>Start</code>…<code>End</code>; change <code>Ideal</code> for another plan.",
        "The actual balance uses <code>D3.CurveStepAfter</code>; use <code>D3.CurveLinear</code> for a straight line.",
        "Weekly snapping comes from the series samples in <code>ConfigureAxes</code>; sample daily for finer hover.",
    ],
    "score-radial": [
        "The gauge spans 270°: change <code>Angle</code> for another sweep, and the axis <code>StartAngle</code> / <code>EndAngle</code> follow it.",
        "Bands: edit <code>Bands</code> (ranges and token colours); the tooltip names come from <code>BandName</code>.",
        "Ticks come from the <code>RadialAxis</code> (<code>TickStep = 10</code>, <code>MinorTicks = 1</code>), never typed by hand.",
    ],
    "line-update": [
        "Feed it any list of <code>XY</code>. Calling <code>Show</code> with new data animates the line, the dots and the y axis.",
        "Labels: the highest, lowest and last points get labels; remove the <code>PointLabels</code> loop for none.",
        "<code>Axes.PlotPadding</code> keeps room on the right for the last label, measured with <code>MeasureText</code>.",
    ],
    "stacked-area": [
        "<code>StackedData</code> is keys (series), labels (x categories) and one dictionary per row; d3.stack does the rest.",
        "Colours come from <code>D3.SchemeTableau10</code>; use <code>ChartTokens.Series(i)</code> to follow the theme's series colours instead.",
        "<code>Series.Stacked</code> and <code>Series.TotalLabel</code> give the shared tooltip its top-to-bottom rows and total.",
    ],
    "donut": [
        "Any list of label + value. <code>Sort(null)</code> keeps your order; remove it to let d3.pie sort by value.",
        "Ring thickness: the inner radius is <code>r * 0.58</code>; the percent ring follows it.",
        "<code>HoverClass</code> plus a style sheet rule outlines the hovered slice; change the rule for another highlight.",
    ],
    "bar-axes": [
        "Any list of label + value. The y format is a percentage (<code>\"%\"</code>); use <code>\"$~s\"</code> or <code>\",.0f\"</code> for other units.",
        "Label density: <code>LabelCollision.Hide</code> with <code>priority: d =&gt; d.Value</code> keeps the larger values' labels when space runs out.",
    ],
    "scatter-zoom": [
        "Zoom limits: <code>ScaleExtent(new double[] {{ 0.5, 40 }})</code>.",
        "The axes follow the zoom through <code>Axes.X.Zoom(transform)</code> and <code>InvalidateAxes()</code>; marks read the zoomed scales.",
        "Groups: each group is its own <code>SeriesKind.Point</code> series, so hover and the legend know them.",
    ],
    "brush": [
        "The brush is d3.brushX on a layer above the marks; <code>Axes.X.Range</code> shows the selection as badges on the time axis.",
        "React to the selection in <code>ShowRange</code>: filter other views, or zoom another chart.",
        "The initial selection comes from <code>_brush.Move(...)</code>; remove it to start empty.",
    ],
    "force-graph": [
        "<code>GraphData</code> is nodes (subclasses of <code>ForceNode</code>, also <code>IDragSubject</code> for dragging) and links by id.",
        "Forces: change <code>BaseDistance</code> and <code>BaseCharge</code>, or add forces in the <code>D3.ForceSimulation</code> call.",
        "The layout settles synchronously with <code>Tick(300)</code> before drawing, so the first frame is already laid out.",
    ],
    "treemap": [
        "<code>BudgetNode</code> is a tree of name + value; leaves carry the values, d3.hierarchy sums them.",
        "Tiling: <code>D3.Treemap()</code> uses squarify by default; set <code>.Tile(D3.TreemapBinary)</code> or another tiling.",
        "Cell labels shorten or drop lines that do not fit (<code>CellLabels</code>).",
    ],
    "chord": [
        "<code>ChordData</code> is names plus a square matrix of flows (row = from, column = to).",
        "The ring is turned so small groups sit at 9 o'clock; remove that block to keep d3's start at 12 o'clock.",
        "Each group has its own <code>RadialAxis</code>, so hovering marks a flow's span on its source's scale.",
    ],
    "us-map": [
        "<code>MapData.States</code> is a GeoJSON feature collection keyed by FIPS id; <code>Values</code> maps those ids to 0…1.",
        "Colours: <code>Fill</code> uses <code>D3.InterpolateBlues</code>; any d3-scale-chromatic interpolator works, and the <code>ColorScaleLegend</code> follows it.",
        "Projection: <code>D3.GeoAlbersUsa().FitExtent(...)</code>; for other regions use another projection, such as <code>D3.GeoMercator()</code>.",
    ],
    "color-swatches": [
        "Each row is a name and its colours as CSS strings; continuous ramps are sampled interpolators.",
        "Custom hover: <code>FindTooltip</code> is overridden to read the swatch under the pointer from the axes (<code>Axes.HoverAt</code>).",
    ],
}

DATA_TYPES = {
    "forecast-line": ["ForecastData", "ForecastPoint"], "forecast-line-canvas": ["ForecastData", "ForecastPoint"],
    "pair-bars": ["PairBar"], "share-bars": ["ShareItem"], "burndown": ["BurndownData", "BurndownPoint"], "score-radial": [],
    "line-update": ["XY"], "stacked-area": ["StackedData"], "donut": ["Slice"], "bar-axes": ["Slice"], "scatter-zoom": ["ScatterPoint"],
    "brush": ["TimePoint"], "force-graph": ["GraphData", "GraphNode"], "treemap": ["BudgetNode"], "chord": ["ChordData"],
    "us-map": ["MapData"], "color-swatches": ["SwatchRow"],
}

SELECTION_HELPERS = {
    "Tooltip": "TooltipSelectionExtensions", "Labels": "LabelSelectionExtensions", "PointLabels": "LabelSelectionExtensions",
    "EndLabels": "LabelSelectionExtensions", "ArcLabels": "LabelSelectionExtensions", "CellLabels": "LabelSelectionExtensions",
    "CenterLabel": "LabelSelectionExtensions",
}


def chart_page(e, entries, idx):
    file = f"guides/charts/{e['id']}.html"
    p = prefix(file)
    rel = src.class_file(e["cls"])
    host, tdata = src.host_of(e["cls"])
    text = src.gallery_file(rel)
    cid, title = e["id"], e["title"]
    summary = src.class_summary("samples/D3.Gallery/" + rel, e["cls"])

    # D3 calls and modules, read from the source
    d3names = sorted(set(re.findall(r"\bD3\.([A-Z]\w+)", text)))
    mods = sorted({src.d3_member_modules()[n] for n in d3names if n in src.d3_member_modules()})
    maui_types = sorted(n for n in src.maui_type_areas() if re.search(r"\b" + n + r"\b", text) and n not in ("D3Maui",))
    helpers = sorted(h for h in SELECTION_HELPERS if re.search(r"\." + h + r"\(", text) and (h != "Labels" or ".Labels((" in text))

    def shot(size, theme, state, label):
        return f'<figure class="shot shot--{theme}">{fixed_img(p, cid, f"{title}, {label}", size, theme, state)}<figcaption>{esc(label)}</figcaption></figure>'

    def shots(size):
        return '<div class="shots">' + "".join(shot(size, th, st, f"{th.capitalize()}, {'tooltip' if st == 'hover' else 'plain'}") for th in ("light", "dark") for st in ("hover", "plain")) + "</div>"

    renders = tabs("sz", "Size", [("Desktop 900×520", shots("900x520")), ("Phone 390×300", shots("390x300"))])

    types = "\n\n".join(src.type_decl(t) for t in DATA_TYPES[cid])
    data_html = (f"<p>The chart is a {c(host + '<' + tdata + '>')}, so it takes {c(tdata)}.</p>")
    if types:
        data_html += code(types)
    else:
        data_html += "<p>A single number: the score, 0 to 100.</p>"
    data_html += f"<p>The gallery feeds it {c(e['data'])} from <code>samples/D3.Gallery/Charts/SampleData.cs</code>.</p>"

    d3_links = ", ".join(API.d3(p, n) for n in d3names)
    maui_links = ", ".join([API.maui(p, n) for n in maui_types] + [API.maui(p, SELECTION_HELPERS[h], h, text="." + h + "()") for h in helpers])
    shared = ""
    if "ForecastLayout" in text:
        shared = '<p>This file holds both forecast charts: <code>ForecastLayout</code> (axes, series, tooltip, shapes) is shared by <code>ForecastChart</code> (SVG host) and <code>ForecastCanvasChart</code> (canvas host).</p>'
    uses_kit = "ChartKit." in text

    other = [x for x in entries if x["id"] != cid and x["group"] == e["group"]][:3]
    art = f'''
<div class="chart-hero">{pic(p, cid, title + " chart with a tooltip", lazy=False)}</div>
<h2 id="shows">What it shows</h2>
<p>{summary}</p>
<p>Host: {API.maui(p, host)} · file: <a href="{GH}/blob/main/samples/D3.Gallery/{rel}"><code>samples/D3.Gallery/{rel}</code></a></p>

<h2 id="renders">Renders</h2>
<p>Drawn by the library on the Apple canvas, light and dark, with and without a tooltip.</p>
{renders}

<h2 id="uses">What it uses</h2>
{table(["", ""], [
    ["D3 modules", ", ".join("d3-" + m for m in mods) or "none"],
    ["D3 calls", d3_links or "none"],
    ["MAUI layer", maui_links or "none"]], cls="kv")}

<h2 id="data">Data</h2>
{data_html}

<h2 id="source">Source</h2>
{shared}
<p>The complete file, as it is in the repository.</p>
{long_code(text)}
{"<details class='more'><summary>Helpers it uses: ChartKit.cs</summary>" + long_code(src.gallery_file("Charts/ChartKit.cs")) + "</details>" if uses_kit else ""}

<h2 id="use">Put it on a page</h2>
<p>Compile the gallery's chart folder into your app (see <a href="{p}guides/getting-started.html#gallery">Getting started</a>) or copy the file and the types it uses. Then, in C#:</p>
{snip("place-" + cid)}
<p>Or in XAML, with <code>xmlns:charts="clr-namespace:D3Gallery.Charts"</code> and a view model property of type {c(tdata)}:</p>
{snip("xaml-" + cid, "xml")}

<h2 id="adapt">Adapt it</h2>
{ul(ADAPT[cid])}
<p>See also: {", ".join(f'<a href="{p}guides/charts/{x["id"]}.html">{esc(x["title"])}</a>' for x in other)}.</p>
'''
    guide(file, title, f"{title}: {e['desc']} Source, data shape and how to use it.", art,
          eyebrow=f"Chart cookbook · {e['group']}",
          image=f"assets/social/charts/{cid}.png", image_alt=f"{title}, drawn by D3-MAUI")


def cookbook_index():
    file = "guides/charts/index.html"
    p = prefix(file)
    entries = cookbook_entries()
    groups = []
    for g in dict.fromkeys(e["group"] for e in entries):
        items = "".join(
            f'<a class="cb" href="{p}guides/charts/{e["id"]}.html">{img(p, e["id"], e["title"] + " chart", state="plain")}'
            f'<b>{esc(e["title"])}</b><span>{esc(e["desc"])}</span><em>{esc(src.host_of(e["cls"])[0])}</em></a>' for e in entries if e["group"] == g)
        gid = re.sub(r"\W+", "-", g.lower()).strip("-")
        groups.append(f'<h2 id="{gid}">{esc(g)}</h2><div class="cbgrid">{items}</div>')
    art = f'''
<p>Each page has the renders, what the chart uses, the data it expects, its full source and how to place and adapt it. The source on every page is read from the repository when the site is built.</p>
{"".join(groups)}
'''
    guide(file, "Chart cookbook", "Every D3-MAUI gallery chart with its renders, full source, data shape and how to use it.", art,
          eyebrow="Guides", lede="Seventeen charts from the gallery, each one a plain class you can use or copy.",
          image="assets/social/charts/index.png", image_alt="D3-MAUI chart cookbook")


# ---------------------------------------------------------------- topics

def scales_axes():
    file = "guides/scales-axes.html"
    p = prefix(file)
    axis_rows = [[f"<code>{esc(n)}</code>", f"<code>{esc(t)}</code>", d] for n, t, d in src.members("src/D3.Maui/Axes/ChartAxis.cs")]
    radial_rows = [[f"<code>{esc(n)}</code>", d] for n, t, d in src.members("src/D3.Maui/Axes/RadialAxis.cs")]
    series_rows = [[f"<code>{esc(n)}</code>", d] for n, t, d in src.members("src/D3.Maui/Axes/ChartSeries.cs")]
    kinds = ", ".join(c(v) for v in src.enum_values("src/D3.Maui/Axes/ChartSeries.cs", "SeriesKind"))
    art = f'''
<h2 id="declare">Declare axes, the host lays them out</h2>
<p>Override <code>ConfigureAxes(data)</code> and set {API.maui(p, "ChartAxes", "X", "Axes.X")}, <code>Axes.Y</code> and, for secondary axes, <code>Axes.X2</code> / <code>Axes.Y2</code>, each a {API.maui(p, "ChartAxis")} over a D3 scale. Register the series there too. The host then measures the labels, reserves the margins, nices the domains, ranges every scale to the plot in view coordinates and calls <code>Render</code> with that plot. Read the ranged scale back with <code>ScaleAs&lt;T&gt;()</code>.</p>
{snip("axes-day")}
{snip("axes-balance")}

<h2 id="scales">Scales</h2>
<p><code>ChartAxis.Bottom</code>, <code>Left</code>, <code>Right</code> and <code>Top</code> take the D3 scales an axis can show:</p>
{table(["Scale", "Create it with", "Notes"], [
    ["Linear", API.d3(p, "ScaleLinear"), "Nice by default"],
    ["Log", API.d3(p, "ScaleLog"), "Minor ticks at 2…9 per decade"],
    ["Pow / sqrt", API.d3(p, "ScalePow") + ", " + API.d3(p, "ScaleSqrt"), ""],
    ["Symlog", API.d3(p, "ScaleSymlog"), ""],
    ["Time", API.d3(p, "ScaleTime") + ", " + API.d3(p, "ScaleUtc"), "Two label levels (day, then month; month, then year)"],
    ["Band", API.d3(p, "ScaleBand"), "Categories; hover highlights the band"],
    ["Point", API.d3(p, "ScalePoint"), "Categories at points"]])}

<h2 id="ticks">Ticks come from the scale</h2>
<p>Major and minor ticks, gridlines and labels always come from the scale (<code>scale.ticks</code>, <code>scale.tickFormat</code>); nothing is typed by hand. You steer them with <code>TickCount</code>, <code>TickStep</code>, <code>TickInterval</code> (time) or <code>MinorTicks</code>. <code>Format</code> is passed to <code>scale.tickFormat(count, specifier)</code>, so the precision follows the tick step; <code>ValueFormat</code> formats exact values in badges and tooltips.</p>
<p>Labels that would collide are thinned, or rotated 45° when that keeps more of them (<code>AllowRotation</code>). d3's <code>tickFormat(count, "$~s")</code> fixes the SI prefix of the largest tick for every label ("$0.2k"); for per-value money labels the gallery sets a <code>Formatter</code>:</p>
{code(src.excerpt("samples/D3.Gallery/Charts/ChartKit.cs", "public static ChartAxis MoneyTicks", before=0))}

<h2 id="options">More options</h2>
{snip("axes-options")}
<p>The second series names its value axis with <code>valueAxis:</code>. A band axis on the left with bars growing right is an index axis on Y: see <a href="{p}guides/charts/share-bars.html">Spending share</a>.</p>

<h2 id="chartaxis">ChartAxis properties</h2>
<p>Generated from the <code>ChartAxis</code> source.</p>
{table(["Property", "Type", "What"], axis_rows)}

<h2 id="series">Series</h2>
<p><code>Series.Add(name, color, data, x, y, kind, plotY, valueAxis, indexAxis)</code> registers what hover, the crosshair snap, the default tooltip and the legend read. Kinds: {kinds}. A series added without a colour takes <code>var(--series-1)</code>, <code>var(--series-2)</code> … in order. Two or more series give an automatic legend.</p>
{table(["Property", "What"], series_rows)}

<h2 id="radial">Radial axes</h2>
<p>A {API.maui(p, "RadialAxis")} puts a scale on an arc: gauges, donut percent rings, chord groups. Add it to <code>Axes.Radial</code> in <code>Render</code>; the host paints it and hover can mark values on it (<code>TooltipContent.MarkOn</code>). From the score gauge:</p>
{code(src.excerpt("samples/D3.Gallery/Charts/Finance/ScoreRadialChart.cs", "var axis = _axis = new RadialAxis", "Axes.Radial.Add(axis);"))}
{table(["Property", "What"], radial_rows)}

<h2 id="colorlegend">Colour legends</h2>
<p>A {API.maui(p, "ColorScaleLegend")} shows a continuous or stepped colour scale with ticks from an internal axis. The host reserves its space. From the map:</p>
{code(src.excerpt("samples/D3.Gallery/Charts/Demos/UsMapChart.cs", "protected override void ConfigureAxes"))}
<p>Stepped legends come from <code>ColorScaleLegend.From(ScaleQuantize)</code> or <code>From(ScaleThreshold)</code>; <code>From(ScaleSequential)</code> makes a continuous one.</p>

<h2 id="zoom">Zoomed axes</h2>
<p><code>axis.Zoom(transform)</code> rescales an axis by a d3-zoom transform (d3's <code>rescaleX</code> / <code>rescaleY</code>); call <code>InvalidateAxes()</code> to repaint them. The chart renders again only when new tick labels need wider margins. See <a href="{p}guides/input.html#zoom">Input: zoom</a>.</p>
'''
    guide(file, "Scales and axes", TOPICS[0][2], art, lede="Axes are declared over D3 scales; the host measures, lays out and paints them.")


def tooltips():
    file = "guides/tooltips.html"
    p = prefix(file)
    props = [[f"<code>{esc(n)}</code>", d] for n, t, d in src.members("src/D3.Maui/Views/D3View.Tooltips.cs")]
    art = f'''
<h2 id="axis">Axis hover</h2>
<p>When a chart has axes and series, hover is axis-aware. The crosshair snaps to the data (or follows the pointer with <code>CrosshairSnap = false</code>), a badge on each axis reads the exact value with the axis format and unit, category axes highlight the hovered band, and the tooltip is generated from the axes: the x title and value as the header, then one row per series with its swatch, name and formatted value. <code>Series.TotalLabel</code> adds a total row, <code>Series.ShowPercent</code> adds shares.</p>
<p>Override <code>ComposeTooltip</code> to add rows to the generated content, or return null for none:</p>
{snip("tooltip-compose")}
<div class="shots shots--2">
<figure class="shot">{fixed_img(p, "forecast-line", "Forecast line with crosshair, badges and a shared tooltip", "900x520", "light", "hover")}<figcaption>Shared rows, badges on both axes</figcaption></figure>
<figure class="shot">{fixed_img(p, "pair-bars", "Bars with the hovered month highlighted", "900x520", "light", "hover")}<figcaption>Band highlight on a category axis</figcaption></figure>
</div>

<h2 id="modes">Modes</h2>
{table(["<code>TooltipMode</code>", "Finds"], [
    ["<code>Element</code>", "The mark under the pointer, walking up to the nearest element with a tooltip (the default on views)."],
    ["<code>Nearest</code>", "The nearest point within <code>TooltipMaxDistance</code> (d3-quadtree)."],
    ["<code>NearestX</code>", "The nearest x value (d3.bisector), then rows for every series there."]])}
<p>Crosshair (<code>TooltipCrosshair</code>): {", ".join(c(v) for v in ["Auto", "None", "Vertical", "Horizontal", "Both"])}. Placement (<code>TooltipPlacement</code>): {", ".join(c(v) for v in ["Auto", "FollowPointer", "Anchor"])}.</p>

<h2 id="element">Tooltips on marks</h2>
<p>For charts without axes, attach content to the marks. The view finds the element under the pointer.</p>
{snip("tooltip-element")}
<p><code>TooltipContent.Row</code> takes a string, a number with a d3-format specifier, or a date with a d3-time-format specifier, and an optional swatch colour. <code>MarkOn(scale, value[, to])</code> marks a value or range on a <code>ChartAxis</code>, <code>RadialAxis</code> or <code>ColorScaleLegend</code>, as the donut does for its slices:</p>
{code(src.excerpt("samples/D3.Gallery/Charts/Demos/DonutChart.cs", ".Tooltip((PieArc<Slice> a)", ".MarkOn(ring,"))}

<h2 id="nearest">Nearest-point tooltips without axes</h2>
<p>Register points in view coordinates during <code>Render</code>; they are cleared before each render.</p>
{snip("tooltip-nearest")}
<p>For other shapes, override <code>FindTooltip(PointF)</code> and return a <code>TooltipHit</code>: the score gauge and the colour swatches do this.</p>

<h2 id="settings">Settings and events</h2>
{snip("tooltip-settings")}
{table(["Property", "What"], props)}
<p>Colours come from the tokens <code>tooltip-bg</code>, <code>tooltip-ink</code>, <code>tooltip-muted</code>, <code>tooltip-border</code> and <code>tooltip-shadow</code> (see <a href="{p}guides/theming.html">Theming</a>). <code>HoveredChanged</code> reports the hovered element; <code>DrawTooltip</code> and <code>PaintOverlay</code> can be overridden.</p>

<h2 id="behaviour">Behaviour</h2>
{table(["", "Mac Catalyst", "iOS"], [
    ["Show", "Hover, no button needed", "Touch down, then follow the finger"],
    ["Hide", "Pointer leaves the view; click on empty space", "Tap on empty space; <code>TouchTooltipDuration</code> after the finger lifts"],
    ["During gestures", "Hidden while d3-drag, d3-zoom or d3-brush handles a drag, shown again after", "Same; two or more fingers count as a gesture"]])}
<ul>
<li>Moving the pointer repaints only the overlay; the chart is not rendered again.</li>
<li>Panels are placed beside the hovered marks, on the side with more room, inside the view, avoiding badges, axes and data labels where they can. Below 480 px of width they are compact, and shared tooltips with three rows or more dock at the top.</li>
<li>Tooltip text is announced to screen readers on press and touch.</li>
</ul>
'''
    guide(file, "Tooltips and crosshair", TOPICS[1][2], art, lede="Hover on a Mac, touch on iOS: the crosshair snaps to data and every axis reads its value.")


def labels():
    file = "guides/labels.html"
    p = prefix(file)
    opt_rows = [[f"<code>{esc(n)}</code>", d] for n, t, d in src.members("src/D3.Maui/Labels/LabelOptions.cs")]
    pos = coll = ""
    for fn in sorted(os.listdir(os.path.join(src.MAUI, "Labels"))):
        t = src.read(os.path.join(src.MAUI, "Labels", fn))
        if "enum LabelPosition" in t:
            pos = ", ".join(c(v) for v in src.enum_values("src/D3.Maui/Labels/" + fn, "LabelPosition"))
        if "enum LabelCollision" in t:
            coll = ", ".join(c(v) for v in src.enum_values("src/D3.Maui/Labels/" + fn, "LabelCollision"))
    art = f'''
<h2 id="data-labels">Data labels on marks</h2>
<p><code>selection.Labels(text, position, …)</code> puts a label on each mark of a selection. Placement comes from the mark's own geometry (rect, circle, ellipse, line or path box, with its transform). Labels stay inside the view, and collisions are resolved by priority. Positions: {pos}. Collisions: {coll}.</p>
{snip("labels-bars")}
<p><code>Inside</code> falls back to <code>Outside</code> when the label does not fit (or is dropped with <code>InsideOnly</code>), and inside labels take <code>contrast-color()</code> of the mark's fill. Charts read <code>ShowDataLabels</code>, so users can turn labels off.</p>

<h2 id="helpers">Other helpers</h2>
{table(["Helper", "For", "Gallery example"], [
    ["<code>PointLabels</code>", "Labels at points you compute", "<a href=\"" + p + "guides/charts/line-update.html\">line-update</a>, <a href=\"" + p + "guides/charts/us-map.html\">us-map</a>"],
    ["<code>EndLabels</code>", "Series names at line ends, nudged apart, with a halo", ""],
    ["<code>ArcLabels</code>", "Pie and chord labels at the centroid or outside on leader lines", "<a href=\"" + p + "guides/charts/donut.html\">donut</a>, <a href=\"" + p + "guides/charts/chord.html\">chord</a>"],
    ["<code>CellLabels</code>", "Multi-line labels in cells, shortened or dropped when they do not fit", "<a href=\"" + p + "guides/charts/treemap.html\">treemap</a>"],
    ["<code>CenterLabel</code>", "A value and caption in the middle of a gauge or donut", "<a href=\"" + p + "guides/charts/score-radial.html\">score-radial</a>"]])}
{code(src.excerpt("samples/D3.Gallery/Charts/Demos/DonutChart.cs", "// Outside labels with leader lines", "a => a.StartAngle, a => a.EndAngle"))}

<h2 id="options">LabelOptions</h2>
<p>Generated from the <code>LabelOptions</code> source.</p>
{table(["Property", "What"], opt_rows)}

<h2 id="canvas">Labels on canvas charts</h2>
<p>Canvas charts have no elements to label. <code>Labels(canvas)</code> returns a <code>LabelPainter</code> with the chart's font, ink and halo; add labels, then draw them once so collisions are resolved together. From money in / out:</p>
{code(src.excerpt("samples/D3.Gallery/Charts/Finance/PairBarsChart.cs", "var labels = Labels(canvas);", "labels.Collision = LabelCollision.Hide;"))}
{code(src.excerpt("samples/D3.Gallery/Charts/Finance/PairBarsChart.cs", "if (ShowDataLabels)", after=0))}

<h2 id="chrome">Titles, axis titles and legends</h2>
<p>Both hosts have <code>Title</code>, <code>Subtitle</code>, <code>XAxisTitle</code>, <code>YAxisTitle</code>, <code>ShowLegend</code>, <code>LegendPosition</code> (Top, Bottom, Right) and <code>LegendItems</code>. They reserve their own space, so <code>Render</code> gets a smaller plot. Override <code>GetLegend(data)</code> to build the legend from data, as the stacked area chart does:</p>
{code(src.excerpt("samples/D3.Gallery/Charts/Demos/StackedAreaChart.cs", "protected override IEnumerable<LegendItem>? GetLegend", after=1))}
'''
    guide(file, "Labels", TOPICS[2][2], art, lede="Labels are placed from each mark's shape, kept inside the view and thinned when they collide.")


def input_page():
    file = "guides/input.html"
    p = prefix(file)
    art = f'''
<h2 id="how">How input reaches D3</h2>
<p>A chart turns MAUI pointer, touch, wheel and pinch input into the DOM events d3-drag, d3-zoom and d3-brush expect, on its C# element tree. On iOS and Mac Catalyst platform gesture recognizers feed it; elsewhere the <code>GraphicsView</code> interaction events drive a single mouse pointer, so drag, brush and pan still work there. You write the same D3 code as in a browser.</p>
{table(["", "iOS", "Mac Catalyst"], [
    ["Touch", "Multi-touch as touch events (up to 5)", "n/a"],
    ["Mouse / trackpad", "Pointer as mouse events", "Primary and secondary buttons"],
    ["Wheel / scroll", "Scroll gestures", "Scroll gestures"],
    ["Pinch", "Two-finger touch (d3-zoom)", "Trackpad pinch as ctrl+wheel, the browser convention"],
    ["Hover", "With a pointer device", "Yes"],
    ["Modifier keys", "From a hardware keyboard", "Yes"]])}

<h2 id="hover">Hover and tap</h2>
<p>Hover and tap drive the tooltip (<a href="{p}guides/tooltips.html">Tooltips</a>). To style the hovered mark, set <code>HoverClass</code> and add a style sheet rule; to react in code, handle <code>HoveredChanged</code>. From the map, which outlines the hovered state and raises it above its neighbours:</p>
{code(src.excerpt("samples/D3.Gallery/Charts/Demos/UsMapChart.cs", 'HoverClass = "hover";', "};"))}
<p>Ordinary D3 event listeners work too: <code>selection.On("click", (DomEvent e, T d) =&gt; …)</code>.</p>

<h2 id="drag">Drag</h2>
<p>d3-drag, as in the force graph: dragging a node fixes it under the pointer and reheats the simulation. Nodes implement <code>IDragSubject</code> so d3-drag can read and write their position.</p>
{code(src.excerpt("samples/D3.Gallery/Charts/Demos/ForceGraphChart.cs", "_nodes.Call(D3.Drag()", "}));"))}

<h2 id="zoom">Zoom and pan</h2>
<p>d3-zoom handles wheel, pinch, drag and double-click. The scatter chart keeps the transform, rescales its axes with it and repositions the dots:</p>
{code(src.excerpt("samples/D3.Gallery/Charts/Demos/ScatterZoomChart.cs", "private readonly ZoomBehavior _zoom"))}
{code(src.excerpt("samples/D3.Gallery/Charts/Demos/ScatterZoomChart.cs", "_zoom.Extent(", "svg.Call(_zoom);"))}

<h2 id="brush">Brush</h2>
<p>d3.brushX selects a range; the chart shows it as badges on the time axis (<code>Axes.X.Range</code>) and a summary in the subtitle:</p>
{code(src.excerpt("samples/D3.Gallery/Charts/Demos/BrushChart.cs", "_brush.Extent(", "ShowRange(D3.BrushSelection", after=1))}

<h2 id="gestures">Tooltips during gestures</h2>
<p>While d3-drag, d3-zoom or d3-brush handles a gesture (they call <code>preventDefault</code> on the moves), the tooltip is hidden. It is looked up again after a zoom, and badges follow zoomed axes.</p>
<p>Real input on a device was tested by hand in the gallery; automated tests send synthetic event sequences through the same input path.</p>
'''
    guide(file, "Input", TOPICS[3][2], art, lede="Mouse, trackpad and touch reach d3-drag, d3-zoom and d3-brush as DOM events.")


def transitions():
    file = "guides/transitions.html"
    p = prefix(file)
    art = f'''
<h2 id="updates">Animated updates</h2>
<p>Set <code>UpdateDuration</code> (milliseconds) on a chart. During a render that updates an already rendered chart, <code>Animated</code> is true: use <code>selection.Transition()</code> then, and plain attributes otherwise. The first render is never animated, and <code>D3Maui.ReduceMotion</code> turns animation off everywhere.</p>
{snip("transition-bars")}
<p>Axes animate on their own when their scale changes, with d3-axis enter, update and exit semantics. The forecast chart animates its band, line and marker this way:</p>
{code(src.excerpt("samples/D3.Gallery/Charts/Finance/ForecastChart.cs", "        if (Animated)", 'marker.Attr("cx", tx).Attr("cy", ty);', after=1))}

<h2 id="transition">d3-transition</h2>
<p>{API.d3(p, "Transition", "selection.Transition()")} works as in D3: <code>Duration</code>, <code>Delay</code>, <code>Ease</code>, <code>Attr</code>, <code>Style</code>, <code>AttrTween</code>, named transitions and interruption. Easing functions are on <code>D3</code> ({API.d3(p, "EaseCubicInOut")}, {API.d3(p, "EaseLinear")} …). Labels can follow animated marks with <code>LabelOptions.Duration</code>.</p>

<h2 id="timers">d3-timer</h2>
<p>{API.d3(p, "Timer")}, {API.d3(p, "Timeout")} and {API.d3(p, "Interval")} run on the display's frames once <code>UseD3()</code> is called (CADisplayLink on iOS and Mac Catalyst, paused while nothing runs). Force simulations use the same clock.</p>
{snip("timer")}

<h2 id="frames">Redraws</h2>
<p>Any burst of changes to the element tree, a data join or one frame of a transition or force tick, costs one repaint per dispatcher turn. Charts drawn in snapshots and tests show the final state of a transition.</p>
'''
    guide(file, "Transitions and timers", TOPICS[4][2], art, lede="Transitions and timers run on the display's frame clock.")


def theming():
    file = "guides/theming.html"
    p = prefix(file)
    rows = [[f"<code>{esc(n)}</code>", esc(d), esc(dflt)] for n, d, dflt in src.token_rows()]
    art = f'''
<h2 id="tokens">One mechanism: tokens</h2>
<p>{API.maui(p, "DesignTokens")} is the only theming mechanism. A chart takes every colour and its font from named tokens. Set a token once for the whole app on <code>DesignTokens.Global</code>, for one chart on its <code>Tokens</code>, or through the chart's own properties (<code>Accent</code>, <code>Ink</code>, <code>Muted</code>, <code>Rule</code>, <code>FontFamily</code>, <code>TooltipBackground</code>, <code>TooltipInk</code>, <code>TooltipBorder</code>). The most specific one wins: chart property, then the chart's <code>Tokens</code>, then <code>DesignTokens.Global</code>, then the built-in value. With nothing set, charts draw the built-in light look.</p>
{snip("theme-global")}
<div class="shots shots--2">
<figure class="shot shot--light"><img loading="lazy" decoding="async" src="{p}assets/theme/forecast-line-custom-light.png" alt="Forecast line in a custom warm theme: cream background, brown ink, orange accent, serif font" width="1800" height="1040"><figcaption>Custom theme, light</figcaption></figure>
<figure class="shot shot--dark"><img loading="lazy" decoding="async" src="{p}assets/theme/forecast-line-custom-dark.png" alt="Forecast line in a custom dark theme: slate background, cream ink, orange accent" width="1800" height="1040"><figcaption>Custom theme, dark</figcaption></figure>
</div>
<p>Both renders are the gallery's sample custom theme, set only through tokens:</p>
{long_code(src.excerpt("samples/D3.Gallery/Charts/GalleryTheme.cs", "public static void ApplyCustom"))}

<h2 id="per-chart">Per chart</h2>
{snip("theme-chart")}

<h2 id="rules">Rules</h2>
<ul>
<li>Values are CSS: <code>#RRGGBB</code>, <code>rgba(...)</code>, colour names, or references to other tokens (<code>var(--accent)</code>). Changing a token repaints every chart that uses it; nothing is rendered again.</li>
<li><code>color-scheme</code> decides which built-in values unset tokens take. Left unset, it is inferred from the nearest token set (the chart's, then <code>Global</code>) that has an <code>ink</code> (a light ink means dark) or a <code>bg</code> (a dark background means dark). <code>DesignTokens.IsDark</code> gives the answer.</li>
<li>Built-in values are fixed per scheme. When you replace the look, set the tokens whose default below is a colour; tokens whose default names another token follow it.</li>
<li>A token with a built-in value always has a value, so the fallback in <code>var(--accent, red)</code> is not used for it; fallbacks still apply to derived tokens and to names of your own.</li>
<li>The chart does not paint <code>bg</code>: set it to the colour behind the chart (label halos and marker centres use it).</li>
<li><code>positive</code>, <code>warning</code>, <code>negative</code>, <code>on-accent</code> and <code>accent-dim</code> are for chart code (<code>var(--positive)</code>); the library itself does not draw with them.</li>
<li>Canvas charts read tokens with <code>Color("accent")</code>.</li>
</ul>

<h2 id="table">Every token</h2>
<p>Generated from <code>ChartTokens.Catalog</code>, the library's list of every token it reads.</p>
{table(["Token", "Used for", "When not set (light / dark)"], rows)}
<p>Text sizes are properties, not tokens: <code>LabelFontSize</code> and <code>TitleFontSize</code> on an axis, <code>TooltipFontSize</code> on a chart, <code>FontSize</code> in <code>LabelOptions</code>. Colours chart code passes itself (a <code>D3.SchemeTableau10</code> fill, a series added with an explicit colour) are the chart's, not the theme's: pass <code>var(--series-n)</code> or another token to make them follow the theme.</p>

<h2 id="fonts">Fonts</h2>
<p>The <code>font</code> token names a CSS family. Generic names (<code>sans-serif</code>, <code>system-ui</code>) map to the system font. To use a font bundled with your app, map the family name to the registered MAUI font first:</p>
{snip("theme-font")}

<h2 id="css">Styling elements</h2>
<p>SVG charts also have a small style sheet for rules by selector, used by the gallery for hover outlines:</p>
{code(src.excerpt("samples/D3.Gallery/Charts/Demos/ChordDiagramChart.cs", 'Renderer.StyleSheet.Add("path.ribbon.hover"', 'Renderer.StyleSheet.Add("g.group.hover path"'))}
'''
    guide(file, "Theming", TOPICS[5][2], art, lede="Every colour and the font are named tokens with built-in defaults.",
          image="assets/social/charts/theming.png", image_alt="A D3-MAUI chart in a custom theme")


def light_dark():
    file = "guides/light-dark.html"
    p = prefix(file)
    art = f'''
<h2 id="follow">Follow the system</h2>
<p>Set <code>color-scheme</code> when the app starts and whenever the system appearance changes. Every token you have not set takes its built-in light or dark value.</p>
{snip("light-dark-app")}
<p>The gallery does exactly this, through a small helper that also clears earlier tokens:</p>
{code(src.excerpt("samples/D3.Gallery/Charts/GalleryTheme.cs", "public static void Apply(DesignTokens tokens, bool dark)"))}

<h2 id="own">Your own light and dark</h2>
<p>For your own look, set a full set of tokens for each appearance and switch them in the same handler, as the gallery's <code>ApplyCustom</code> does (<a href="{p}guides/theming.html#tokens">Theming</a>). Wrap the change in <code>BeginUpdate()</code> so charts repaint once. Because charts refer to <code>var(--ink)</code> and friends, a switch repaints without rendering again.</p>

<h2 id="surface">Match the surface</h2>
<p>A chart does not paint its background. Set <code>bg</code> to the colour behind it (for the built-in looks: white and black), so label halos, marker centres and plates behind axis labels match. If one chart sits on a different surface, set <code>bg</code> on that chart's <code>Tokens</code>; a chart whose <code>Ink</code> is light gets dark badges and tooltips even in a light app.</p>

<h2 id="renders">The built-in looks</h2>
<div class="shots shots--2">
<figure class="shot shot--light">{fixed_img(p, "stacked-area", "Stacked area chart, built-in light look", "900x520", "light", "hover")}<figcaption>Light</figcaption></figure>
<figure class="shot shot--dark">{fixed_img(p, "stacked-area", "Stacked area chart, built-in dark look", "900x520", "dark", "hover")}<figcaption>Dark</figcaption></figure>
</div>
'''
    guide(file, "Light and dark", TOPICS[6][2], art, lede="One token switches every chart between the built-in light and dark looks.")


def from_js():
    file = "guides/from-javascript.html"
    p = prefix(file)
    names = [("d3.scaleLinear()", "ScaleLinear", "D3.ScaleLinear()"), ("d3.scaleBand()", "ScaleBand", "D3.ScaleBand<string>()"),
             ("d3.line()", "Line", "D3.Line<T>(x, y)"), ("d3.arc()", "Arc", "D3.Arc()"), ("d3.select(node)", "Select", "D3.Select(node)"),
             ("d3.format(\",.2f\")", "Format", "D3.Format(\",.2f\")"), ("d3.timeFormat(\"%b %-d\")", "TimeFormat", "D3.TimeFormat(\"%b %-d\")"),
             ("d3.schemeTableau10", "SchemeTableau10", "D3.SchemeTableau10"), ("d3.interpolateBlues", "InterpolateBlues", "D3.InterpolateBlues"),
             ("d3.forceSimulation(nodes)", "ForceSimulation", "D3.ForceSimulation(nodes)"), ("d3.zoom()", "Zoom", "D3.Zoom()"),
             ("d3.geoAlbersUsa()", "GeoAlbersUsa", "D3.GeoAlbersUsa()")]
    for _, n, _ in names:
        assert n in src.d3_member_modules(), n
    rows = [[c(js), API.d3(p, n, cs)] for js, n, cs in names]
    art = f'''
<h2 id="names">Names</h2>
<p>Every D3 export is a static member of one class, <code>D3</code>, with its D3 name in C# casing: <code>d3.scaleLinear()</code> is <code>D3.ScaleLinear()</code>. Methods keep their names too: <code>.domain()</code> is <code>.Domain()</code>, <code>.attr()</code> is <code>.Attr()</code>. All 578 exports of d3 7.9.2 are covered.</p>
{table(["JavaScript", "C#"], rows)}

<h2 id="side-by-side">Side by side</h2>
{tabs("js1", "Language", [("C#", snip("js-line-cs")), ("JavaScript", snip("js-line-js", "js"))])}
{tabs("js2", "Language", [("C#", snip("js-more-cs")), ("JavaScript", snip("js-more-js", "js"))])}

<h2 id="differences">What is different</h2>
<ul>
<li><strong>Calling.</strong> Scales, shapes, formats and interpolators are objects; call them with <code>Invoke</code>: <code>x.Invoke(d.T)</code>, <code>line.Invoke(rows)</code>, <code>D3.Format("$,.0f").Invoke(v)</code>.</li>
<li><strong>Types.</strong> Generators are generic over your data (<code>D3.Line&lt;Reading&gt;</code>), and data callbacks name the datum type: <code>.Attr("cx", (Reading d) =&gt; …)</code>, or <code>(Reading d, int i) =&gt; …</code> with the index.</li>
<li><strong>Missing values.</strong> Where D3 returns <code>undefined</code>, C# returns null: a band scale gives <code>double?</code>, so write <code>x.Invoke(name) ?? 0</code>.</li>
<li><strong>Arrays.</strong> Use collection expressions: <code>.Domain([0, 10])</code>.</li>
<li><strong>The document.</strong> Selections work on a C# element tree, not a browser DOM. Each chart has its own document with an <code>&lt;svg&gt;</code> root sized to the view; the MAUI layer paints it on the canvas, measures it (<code>getBBox</code>, <code>getBoundingClientRect</code>) and hit-tests it. There is no HTML, and no CSS beyond SVG presentation attributes, inline <code>style</code>, <code>var()</code> tokens and a small style sheet.</li>
<li><strong>Events.</strong> <code>.On("click", (DomEvent e, T d) =&gt; …)</code>. Pointer, touch, wheel and pinch come from MAUI (<a href="{p}guides/input.html">Input</a>).</li>
<li><strong>Time.</strong> Dates are <code>DateTime</code>. Timers need <code>UseD3()</code> (<a href="{p}guides/transitions.html">Transitions and timers</a>).</li>
<li><strong>Not drawn.</strong> Some SVG features are not painted yet (<a href="{p}guides/platforms.html#svg">Platforms and limits</a>).</li>
<li><strong>Charts.</strong> On top of plain D3, the chart hosts add measured axes, crosshair, tooltips, labels, legends and tokens. You can ignore them and draw everything with D3, or use them and keep your D3 code for the marks.</li>
</ul>

<h2 id="verified">How faithful</h2>
<p>The port follows D3's source module by module. The upstream test suites are ported, and outputs are compared with values produced by D3 7.9.2 itself; the library has more than 6,000 tests.</p>
'''
    guide(file, "Coming from D3 in JavaScript", TOPICS[7][2], art, lede="Same functions, same names in C# casing, on a C# element tree instead of a browser DOM.")


def platforms():
    file = "guides/platforms.html"
    p = prefix(file)
    art = f'''
<h2 id="status">Status</h2>
{table(["Platform", "Status"], [
    ["Mac Catalyst", "Built and run. Every gallery chart is rendered on the platform canvas for this site."],
    ["iOS", "Built. Same canvas and text drawing as Mac Catalyst."],
    ["Android", "Not built yet. The target is added only when its workload is installed; untested."],
    ["Windows", "Not built yet; untested."],
    ["net10.0 (no UI)", "Built. Used by the tests: any MAUI <code>ICanvas</code> can be drawn to, for example a bitmap or PDF."]])}
<p>There is no NuGet package yet: <a href="{p}guides/getting-started.html#reference">reference the projects</a>.</p>

<h2 id="input">Input</h2>
<p>On iOS and Mac Catalyst platform recognizers deliver touch, mouse, wheel, pinch and modifier keys. Elsewhere only a single pointer from <code>GraphicsView</code> interactions is wired: no wheel, pinch or multi-touch. Details in <a href="{p}guides/input.html">Input</a>.</p>

<h2 id="text">Text</h2>
<p>On iOS and Mac Catalyst chart text is drawn and measured with UIKit, so layout, collisions, badges and tooltip sizes match what is drawn, and font weights are honoured. Fonts are matched by family and PostScript name (see <a href="{p}guides/theming.html#fonts">Fonts</a>).</p>

<h2 id="svg">SVG features not drawn</h2>
<ul>
<li>No <code>pattern</code>, <code>mask</code>, <code>filter</code>, <code>marker</code>, <code>textPath</code> or <code>foreignObject</code>: such elements are skipped.</li>
<li>No group opacity: <code>opacity</code> multiplies down the tree per element, so overlapping children of a semi-transparent group show through each other, unlike a browser.</li>
<li>Gradient strokes use their first stop colour; no <code>gradientTransform</code>, <code>spreadMethod</code> or focal points. Gradient fills work.</li>
<li>Text: per-glyph position lists use their first value; no <code>textLength</code>, <code>letter-spacing</code> or <code>writing-mode</code>.</li>
<li><code>cursor</code> is parsed but not applied.</li>
<li>SVG <code>&lt;text&gt;</code> without a <code>fill</code> is black, as in a browser. Use <code>fill="var(--ink)"</code> or <code>currentColor</code> in themed charts; d3-axis already does.</li>
</ul>
<p>Drawn: <code>svg</code>, <code>g</code>, <code>defs</code>, <code>symbol</code>, <code>use</code>, every basic shape and the full path grammar, <code>text</code> and <code>tspan</code>, <code>image</code>, <code>clipPath</code>, linear and radial gradient fills, transforms, dashes and the paint properties.</p>

<h2 id="known">Other known limits</h2>
<ul>
<li>No keyboard navigation between data points yet.</li>
<li>Canvas charts have no element tooltips (there are no elements); use axes, <code>TooltipTargets</code> or <code>FindTooltip</code>.</li>
<li>Labels are not laid out again during a transition; they move to their final positions.</li>
<li>Leader lines are straight segments, and label nudging is a greedy search.</li>
</ul>
'''
    guide(file, "Platforms and limits", TOPICS[8][2], art, lede="Mac Catalyst and iOS run today. Here is what is built, what is not, and what is not drawn yet.")


def not_found():
    body = '''
<section class="section section--flush hero"><div class="wrap">
<p class="eyebrow">404</p><h1>Page not found.</h1>
<div class="actions"><a class="btn btn--primary" href="/D3-MAUI/index.html">Home</a><a class="btn" href="/D3-MAUI/charts.html">Charts</a><a class="btn" href="/D3-MAUI/guides/index.html">Guides</a><a class="btn" href="/D3-MAUI/api/index.html">API</a></div>
</div></section>
'''
    page("404.html", f"Not found · {NAME}", "Page not found.", body)


def docs_redirect():
    body = '''
<section class="section section--flush hero"><div class="wrap">
<p class="eyebrow">Guides</p><h1>The docs moved.</h1>
<div class="actions"><a class="btn btn--primary" href="guides/getting-started.html">Getting started</a><a class="btn" href="guides/index.html">All guides</a></div>
</div></section>
'''
    page("docs.html", f"Guides · {NAME}", "D3-MAUI guides: getting started, the chart hosts, a chart cookbook and topic guides.", body, "guides",
         extra_head='<meta http-equiv="refresh" content="0; url=guides/getting-started.html"><meta name="robots" content="noindex">')


def main():
    global API
    API = src.ApiLinks()
    home()
    charts_page()
    guides_index()
    getting_started()
    chart_hosts()
    cookbook_index()
    entries = cookbook_entries()
    for i, e in enumerate(entries):
        chart_page(e, entries, i)
    scales_axes()
    tooltips()
    labels()
    input_page()
    transitions()
    theming()
    light_dark()
    from_js()
    platforms()
    not_found()
    docs_redirect()
    return API


if __name__ == "__main__":
    main()
