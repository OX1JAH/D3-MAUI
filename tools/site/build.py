"""Builds the website in site/. Run from anywhere:  python3 tools/site/build.py [--cards]

1. social cards and icons (tools/site/cards.swift; only when missing, or always with --cards)
2. the pages (pages.py), then the API reference (api_gen.py, when present); the pages are built again when the
   API index changed, so links into the API reference resolve
3. sitemap.xml and robots.txt
4. the link check (check_links.py)
"""
import hashlib
import importlib
import json
import os
import subprocess
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)

import shell  # noqa: E402
import source  # noqa: E402

SITE = shell.SITE
WORK = os.path.join(shell.ROOT, ".work", "site")


def cards(force):
    entries = source.catalog()
    spec = [
        dict(out="assets/social/card.png", kind="home", title=shell.NAME, eyebrow="", tagline=shell.TAGLINE,
             foot="A full C# port of D3 7.9.2, drawn natively on iOS and Mac Catalyst.", image="assets/charts/forecast-line-900x520-light-hover.png"),
        dict(out="assets/social/charts/index.png", kind="chart", title="Chart gallery", eyebrow="Charts",
             tagline="17 charts drawn by the library, each with its full source.", foot="", image="assets/charts/stacked-area-900x520-light-hover.png"),
        dict(out="assets/social/charts/theming.png", kind="chart", title="Theming", eyebrow="Guides",
             tagline="Every colour and the font as a named token.", foot="", image="assets/theme/forecast-line-custom-light.png"),
    ]
    for e in entries:
        spec.append(dict(out=f"assets/social/charts/{e['id']}.png", kind="chart", title=e["title"], eyebrow="Chart cookbook",
                         tagline=e["group"] + " example", foot="", image=f"assets/charts/{e['id']}-900x520-light-hover.png"))
    icons = ["assets/icons/favicon-32.png", "assets/icons/apple-touch-icon.png"]
    missing = [s for s in spec if not os.path.exists(os.path.join(SITE, s["out"]))] + [i for i in icons if not os.path.exists(os.path.join(SITE, i))]
    if not force and not missing:
        return "cards: up to date"
    os.makedirs(WORK, exist_ok=True)
    path = os.path.join(WORK, "cards.json")
    with open(path, "w") as f:
        json.dump({"site": SITE, "cards": spec, "icons": True}, f)
    r = subprocess.run(["swift", os.path.join(HERE, "cards.swift"), path], capture_output=True, text=True, timeout=300)
    if r.returncode != 0:
        raise SystemExit("cards.swift failed:\n" + r.stdout + r.stderr)
    big = [s["out"] for s in spec if os.path.getsize(os.path.join(SITE, s["out"])) > 300_000]
    return r.stdout.strip() + (f"; over 300 KB: {big}" if big else "")


def index_hash():
    p = os.path.join(SITE, "api", "index.json")
    return hashlib.sha1(open(p, "rb").read()).hexdigest() if os.path.exists(p) else None


def sitemap():
    pages = []
    for dirpath, _, files in os.walk(SITE):
        for fn in files:
            if not fn.endswith(".html"):
                continue
            rel = os.path.relpath(os.path.join(dirpath, fn), SITE).replace(os.sep, "/")
            if rel in ("404.html", "docs.html"):
                continue
            with open(os.path.join(dirpath, fn), encoding="utf-8") as f:
                if 'name="robots" content="noindex' in f.read(4000):
                    continue
            pages.append(rel)
    pages.sort(key=lambda r: (r != "index.html", r.count("/"), r))
    xml = ['<?xml version="1.0" encoding="UTF-8"?>', '<urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9">']
    xml += [f"  <url><loc>{shell.esc(shell.url(r))}</loc></url>" for r in pages]
    xml.append("</urlset>")
    with open(os.path.join(SITE, "sitemap.xml"), "w") as f:
        f.write("\n".join(xml) + "\n")
    with open(os.path.join(SITE, "robots.txt"), "w") as f:
        f.write(f"User-agent: *\nAllow: /\n\nSitemap: {shell.SITE_URL}sitemap.xml\n")
    return len(pages)


def main():
    force = "--cards" in sys.argv
    print(cards(force))
    import pages
    api = pages.main()
    print(f"pages: done (API links: {api.linked} linked, {api.pending} plain until the API reference has them)")
    if os.path.exists(os.path.join(HERE, "api_gen.py")):
        before = index_hash()
        api_gen = importlib.import_module("api_gen")
        api_gen.main()
        print("api_gen: done")
        if index_hash() != before:
            importlib.reload(source)
            importlib.reload(pages)
            api = pages.main()
            print(f"pages: rebuilt (API links: {api.linked} linked, {api.pending} plain)")
    else:
        print("api_gen: not present yet")
    print(f"sitemap: {sitemap()} pages")
    import check_links
    ok = check_links.main()
    if not ok:
        sys.exit(1)


if __name__ == "__main__":
    main()
