"""Checks every internal link, image, script, stylesheet and #anchor in site/ (and the images and site links in
README.md). Run from anywhere: python3 tools/site/check_links.py. Exit code 1 on a broken link."""
import os
import re
import sys
from html.parser import HTMLParser
from urllib.parse import unquote, urlsplit

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
from shell import ROOT, SITE, SITE_URL  # noqa: E402

URL_ATTRS = {"href", "src", "data-light", "data-dark", "poster"}
META_URLS = {"og:image", "og:url", "twitter:image"}


class Page(HTMLParser):
    def __init__(self):
        super().__init__(convert_charrefs=True)
        self.ids = set()
        self.refs = []

    def handle_starttag(self, tag, attrs):
        a = dict(attrs)
        if "id" in a:
            self.ids.add(a["id"])
        if tag == "a" and "name" in a:
            self.ids.add(a["name"])
        for k in URL_ATTRS:
            if a.get(k):
                self.refs.append((tag, k, a[k]))
        if tag == "img" and a.get("srcset"):
            for part in a["srcset"].split(","):
                self.refs.append((tag, "srcset", part.strip().split(" ")[0]))
        if tag == "source" and a.get("srcset"):
            self.refs.append((tag, "srcset", a["srcset"].split(" ")[0]))
        if tag == "meta" and (a.get("property") in META_URLS or a.get("name") in META_URLS):
            self.refs.append((tag, a.get("property") or a.get("name"), a.get("content", "")))
        if tag == "link" and a.get("rel") == "canonical":
            pass


def parse(path):
    p = Page()
    with open(path, encoding="utf-8") as f:
        p.feed(f.read())
    return p


def resolve(page_rel, ref):
    """site-relative path and fragment for an internal ref, or None for external ones."""
    if ref.startswith(SITE_URL):
        ref = "/D3-MAUI/" + ref[len(SITE_URL):]
    parts = urlsplit(ref)
    if parts.scheme or ref.startswith("//") or ref.startswith(("mailto:", "data:", "javascript:")):
        return None
    path = unquote(parts.path)
    if path.startswith("/D3-MAUI/") or path == "/D3-MAUI":
        target = path[len("/D3-MAUI/"):]
    elif path.startswith("/"):
        return ("<root-absolute>" + path, parts.fragment)
    elif path == "":
        target = page_rel
    else:
        target = os.path.normpath(os.path.join(os.path.dirname(page_rel), path)).replace(os.sep, "/")
        if path.endswith("/"):
            target += "/"
    if target in ("", ".") or target.endswith("/"):
        target = target.rstrip("/").lstrip(".") + ("/" if target.rstrip("/").lstrip(".") else "") + "index.html"
    return (target, parts.fragment)


def main():
    pages = {}
    for dirpath, _, files in os.walk(SITE):
        for fn in files:
            if fn.endswith(".html"):
                rel = os.path.relpath(os.path.join(dirpath, fn), SITE).replace(os.sep, "/")
                pages[rel] = parse(os.path.join(dirpath, fn))
    broken, api_pending, checked = [], [], 0
    for rel, p in sorted(pages.items()):
        for tag, attr, ref in p.refs:
            r = resolve(rel, ref)
            if r is None:
                continue
            checked += 1
            target, frag = r
            in_api = target.startswith("api/")
            exists = os.path.isfile(os.path.join(SITE, target))
            if not exists:
                (api_pending if in_api and not rel.startswith("api/") else broken).append(f"{rel}: {tag}[{attr}] {ref}")
                continue
            if frag and target.endswith(".html"):
                ids = pages[target].ids if target in pages else set()
                if frag not in ids:
                    (api_pending if in_api and not rel.startswith("api/") else broken).append(f"{rel}: #{frag} missing in {target}")

    # README: relative images/links must exist; links to the site must resolve to a page (and anchor).
    readme = os.path.join(ROOT, "README.md")
    text = open(readme, encoding="utf-8").read()
    refs = re.findall(r'(?:src|href|srcset)="([^"]+)"', text) + re.findall(r"\]\(([^)\s]+)\)", text)
    for ref in refs:
        if ref.startswith(SITE_URL):
            target, frag = resolve("index.html", ref)
            checked += 1
            if not os.path.isfile(os.path.join(SITE, target)):
                broken.append(f"README.md: {ref}")
            elif frag and target in pages and frag not in pages[target].ids:
                broken.append(f"README.md: #{frag} missing in {target}")
        elif not re.match(r"^[a-z]+:", ref) and not ref.startswith("#"):
            checked += 1
            if not os.path.exists(os.path.join(ROOT, unquote(ref.split("#")[0]))):
                broken.append(f"README.md: {ref}")
        if "docs/port" in ref:
            broken.append(f"README.md links into docs/port (git-ignored): {ref}")

    print(f"links: {checked} checked in {len(pages)} pages + README, {len(broken)} broken, {len(api_pending)} pending in the API reference")
    for b in broken[:60]:
        print("  BROKEN", b)
    if api_pending:
        for b in api_pending[:10]:
            print("  pending", b)
    return not broken


if __name__ == "__main__":
    sys.exit(0 if main() else 1)
