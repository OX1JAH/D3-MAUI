"""Shared page shell for the D3-MAUI website (site/).

Imported by build.py, pages.py and api_gen.py. Importing it has no side effects.

    page(file, title, desc, body, current=None, image=None, image_alt=None, extra_head="", extra_scripts="")
        file          path relative to site/, may be in a subfolder ("api/array.html").
        body          inner HTML of <main>. Links inside it are yours to make relative; prefix(file) helps.
        current       "charts" | "guides" | "api" | "docs" (docs is shown as Guides).
        image         social card: a path relative to site/ ("assets/social/card.png") or an absolute URL.
                      Default: assets/social/card.png. Cards are 1200x630.
        extra_head    raw HTML appended inside <head>.
        extra_scripts raw HTML appended before </body>, after js/site.js.
    code(src, lang="csharp")   highlighted code block with a copy button. lang: csharp, xml, bash, js, text.
    esc(s)                     HTML escape.
"""
import html
import json
import os
import re

SITE_URL = "https://ox1jah.github.io/D3-MAUI/"
GH = "https://github.com/OX1JAH/D3-MAUI"
NAME = "D3-MAUI"
TAGLINE = "D3 for .NET MAUI"

ROOT = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", ".."))
SITE = os.path.join(ROOT, "site")

def _read_version():
    try:
        with open(os.path.join(ROOT, "VERSION"), encoding="utf-8") as f:
            return f.read().strip() or "1.00"
    except OSError:
        return "1.00"


VERSION = _read_version()


def version_html():
    """The version as <span data-version>…</span> (tools/version/stamp.py rewrites the text inside)."""
    return f"<span data-version>{esc(VERSION)}</span>"


DEFAULT_IMAGE = "assets/social/card.png"
DEFAULT_IMAGE_ALT = "D3-MAUI: D3 for .NET MAUI, with a chart drawn by the library"
CARD_W, CARD_H = 1200, 630

# Pages written by page(); build.py uses it for the sitemap.
WRITTEN = []


def esc(s):
    return html.escape(str(s), quote=True)


def prefix(file):
    """Relative prefix from a page to the site root ("" or "../" ...). 404.html is served at any
    path by GitHub Pages, so it uses root-absolute links."""
    if file == "404.html":
        return "/D3-MAUI/"
    return "../" * file.count("/")


def url(file):
    """Absolute URL of a page; index.html becomes its folder."""
    if file.endswith("index.html"):
        file = file[: -len("index.html")]
    return SITE_URL + file


def abs_url(path):
    return path if re.match(r"^https?://", path) else SITE_URL + path.lstrip("/")


_COMMENTS = {
    "csharp": ("//",), "cs": ("//",), "js": ("//",),
    "bash": ("#",), "sh": ("#",),
    "xml": ("<!--",), "xaml": ("<!--",),
    "text": (),
}


def code(src, lang="csharp"):
    prefixes = _COMMENTS.get(lang, ("//",))
    out = []
    for line in src.strip("\n").split("\n"):
        s = line.lstrip()
        if prefixes and s.startswith(prefixes):
            out.append(f'<span class="c">{esc(line)}</span>')
            continue
        e = esc(line)
        if prefixes and lang in ("csharp", "cs", "js"):
            # trailing // comment, outside a string literal
            i = _trailing_comment(line)
            if i > 0:
                e = esc(line[:i]) + f'<span class="c">{esc(line[i:])}</span>'
        out.append(e)
    return (f'<div class="code" data-lang="{esc(lang)}"><pre><code>' + "\n".join(out)
            + '</code></pre><button class="copy" type="button">Copy</button></div>')


def _trailing_comment(line):
    inq = None
    i = 0
    while i < len(line) - 1:
        ch = line[i]
        if inq:
            if ch == "\\":
                i += 2
                continue
            if ch == inq:
                inq = None
        elif ch in "\"'":
            inq = ch
        elif ch == "/" and line[i + 1] == "/" and (i == 0 or line[i - 1] in " \t;)"):
            return i
        i += 1
    return -1


def _nav(p, current):
    items = [("charts", "charts.html", "Charts"), ("guides", "guides/index.html", "Guides"),
             ("api", "api/index.html", "API")]
    cur = "guides" if current == "docs" else current
    out = []
    for key, href, text in items:
        a = ' aria-current="page"' if key == cur else ""
        out.append(f'<a href="{p}{href}"{a}>{text}</a>')
    out.append(f'<a href="{GH}">GitHub</a>')
    return "".join(out)


def page(file, title, desc, body, current=None, image=None, image_alt=None, extra_head="", extra_scripts=""):
    p = prefix(file)
    img = abs_url(image or DEFAULT_IMAGE)
    img_alt = image_alt or DEFAULT_IMAGE_ALT
    canonical = url(file)
    doc = f'''<!doctype html>
<html lang="en-US" data-theme="paper" data-base="{p}">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1">
<title>{esc(title)}</title>
<meta name="description" content="{esc(desc)}">
<link rel="canonical" href="{esc(canonical)}">
<meta property="og:type" content="{"website" if file == "index.html" else "article"}">
<meta property="og:site_name" content="{NAME}">
<meta property="og:title" content="{esc(title)}">
<meta property="og:description" content="{esc(desc)}">
<meta property="og:url" content="{esc(canonical)}">
<meta property="og:image" content="{esc(img)}">
<meta property="og:image:width" content="{CARD_W}">
<meta property="og:image:height" content="{CARD_H}">
<meta property="og:image:alt" content="{esc(img_alt)}">
<meta property="og:locale" content="en_US">
<meta name="twitter:card" content="summary_large_image">
<meta name="twitter:title" content="{esc(title)}">
<meta name="twitter:description" content="{esc(desc)}">
<meta name="twitter:image" content="{esc(img)}">
<meta name="twitter:image:alt" content="{esc(img_alt)}">
<meta name="theme-color" content="#F2F1EF" media="(prefers-color-scheme: light)">
<meta name="theme-color" content="#0A0E14" media="(prefers-color-scheme: dark)">
<link rel="icon" href="{p}favicon.svg" type="image/svg+xml">
<link rel="icon" href="{p}assets/icons/favicon-32.png" type="image/png" sizes="32x32">
<link rel="apple-touch-icon" href="{p}assets/icons/apple-touch-icon.png" sizes="180x180">
<link rel="preload" href="{p}assets/fonts/ibm-plex-mono-latin-400-normal.woff2" as="font" type="font/woff2" crossorigin>
<link rel="preload" href="{p}assets/fonts/ibm-plex-sans-condensed-latin-700-normal.woff2" as="font" type="font/woff2" crossorigin>
<link rel="stylesheet" href="{p}css/tokens.css">
<link rel="stylesheet" href="{p}css/base.css">
<link rel="stylesheet" href="{p}css/site.css">
<script>try{{var t=localStorage.getItem('d3maui.theme');if(t)document.documentElement.dataset.theme=t}}catch(e){{}}</script>
{extra_head}
</head>
<body>
<a class="skip" href="#main">Skip to content</a>
<header class="site-header"><div class="wrap">
<a class="brand" href="{p}index.html"><img src="{p}assets/mark-light.svg" alt="" width="28" height="28" data-mark>{NAME}</a>
<nav aria-label="Main">{_nav(p, current)}</nav></div></header>
<main id="main">
{body}
</main>
<footer class="site-footer"><div class="wrap">
<p>Version {version_html()}. A C# port of D3 7.9.2. D3 is © Mike Bostock and contributors, ISC licence. Not affiliated with D3 or Observable. IBM Plex fonts are under SIL OFL 1.1.</p>
<ul><li><a href="{GH}">GitHub</a></li><li><a href="{GH}/issues">Issues</a></li><li><a href="{p}guides/index.html">Guides</a></li><li><a href="{p}api/index.html">API</a></li><li><a href="{p}charts.html">Charts</a></li></ul>
</div></footer>
<script src="{p}js/site.js" defer></script>
{extra_scripts}
</body></html>
'''
    path = os.path.join(SITE, file)
    os.makedirs(os.path.dirname(path), exist_ok=True)
    with open(path, "w", encoding="utf-8") as f:
        f.write(doc)
    if file not in WRITTEN:
        WRITTEN.append(file)
    return path


def json_ld(obj):
    return '<script type="application/ld+json">' + json.dumps(obj, ensure_ascii=False).replace("</", "<\\/") + "</script>"
