"""Verification for the generated API reference (run through `python3 tools/site/api_gen.py --check`).

Checks: every page parses as well-formed HTML (balanced tags, no duplicate ids); every index.json anchor exists;
every internal link resolves to a file and, if it has a fragment, to an id there; overload and type counts in the
HTML equal the dump; no absolute local paths or private names leaked into site/api or tools/site.
"""
import html.parser
import json
import os
import re
from collections import defaultdict
from urllib.parse import urldefrag, unquote

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.normpath(os.path.join(HERE, "..", "..", ".."))
SITE = os.path.join(ROOT, "site")
API = os.path.join(SITE, "api")

VOID = {"area", "base", "br", "col", "embed", "hr", "img", "input", "link", "meta", "source", "track", "wbr"}
# html.parser does not know about optional end tags; the generator never omits them, so treat all as required.


class Page(html.parser.HTMLParser):
    def __init__(self):
        super().__init__(convert_charrefs=True)
        self.stack = []
        self.errors = []
        self.ids = defaultdict(int)
        self.links = []
        self.overloads = 0
        self.types = 0

    def handle_starttag(self, tag, attrs):
        a = dict(attrs)
        if "id" in a:
            self.ids[a["id"]] += 1
        if tag in ("a", "link") and a.get("href"):
            self.links.append(a["href"])
        if tag == "script" and a.get("src"):
            self.links.append(a["src"])
        cls = (a.get("class") or "").split()
        if tag == "div" and "overload" in cls:
            self.overloads += 1
        if tag == "section" and "type" in cls:
            self.types += 1
        if tag not in VOID:
            self.stack.append((tag, self.getpos()))

    def handle_startendtag(self, tag, attrs):
        self.handle_starttag(tag, attrs)
        if tag not in VOID:
            self.stack.pop()

    def handle_endtag(self, tag):
        if tag in VOID:
            return
        if not self.stack:
            self.errors.append(f"stray </{tag}> at {self.getpos()}")
            return
        top, pos = self.stack[-1]
        if top != tag:
            self.errors.append(f"</{tag}> at {self.getpos()} closes <{top}> opened at {pos}")
            # recover: pop until match if present
            if any(t == tag for t, _ in self.stack):
                while self.stack and self.stack[-1][0] != tag:
                    self.stack.pop()
                self.stack.pop()
            return
        self.stack.pop()


def parse(path):
    p = Page()
    with open(path, encoding="utf-8") as f:
        p.feed(f.read())
    p.close()
    if p.stack:
        p.errors.append("unclosed: " + ", ".join(f"<{t}> {pos}" for t, pos in p.stack[:5]))
    return p


def check(model, entries):
    problems = []
    pages = {}
    for f in sorted(os.listdir(API)):
        if f.endswith(".html"):
            pages[f] = parse(os.path.join(API, f))
    # 1. well-formed, unique ids
    for f, p in pages.items():
        for e in p.errors[:10]:
            problems.append(f"{f}: {e}")
        for i, n in p.ids.items():
            if n > 1:
                problems.append(f"{f}: duplicate id {i!r} x{n}")
    # 2. index.json anchors
    missing = 0
    for e in entries:
        u, frag = urldefrag(e["url"])
        f = os.path.basename(u)
        if f not in pages or frag not in pages[f].ids:
            missing += 1
            problems.append(f"index.json anchor missing: {e['url']}")
    # 3. internal links
    n_links = n_ext = 0
    outside = set()
    id_cache = {}
    for f, p in pages.items():
        for href in p.links:
            if re.match(r"^(https?:|mailto:)", href):
                n_ext += 1
                continue
            n_links += 1
            u, frag = urldefrag(href)
            target = os.path.normpath(os.path.join(API, unquote(u))) if u else os.path.join(API, f)
            if not os.path.exists(target):
                rel = os.path.relpath(target, SITE)
                if target.startswith(API):
                    problems.append(f"{f}: broken link {href}")
                else:
                    outside.add(rel)
                continue
            if frag:
                if target.endswith(".html"):
                    if target not in id_cache:
                        name = os.path.relpath(target, API)
                        id_cache[target] = pages[name].ids if name in pages else parse(target).ids
                    if frag not in id_cache[target]:
                        problems.append(f"{f}: missing fragment {href}")
    # 4. counts
    dump_types = len(model.dump["types"])
    dump_members = sum(len(t["members"]) for t in model.dump["types"])
    html_overloads = sum(p.overloads for p in pages.values())
    html_types = sum(p.types for p in pages.values())
    if html_overloads != dump_members:
        problems.append(f"overload blocks in HTML {html_overloads} != dump members {dump_members}")
    if html_types != dump_types:
        problems.append(f"type sections in HTML {html_types} != dump types {dump_types}")
    # 5. leaks
    bad = re.compile("|".join(["Met" + "ron", "/" + "Users/", "/" + "Volumes/", "/" + "private/", "PROJECTS" + "SSD"]))
    leaks = []
    for base in (os.path.join(SITE, "api"), os.path.join(SITE, "css", "api.css"), os.path.join(SITE, "js", "api.js"),
                 os.path.dirname(HERE)):
        paths = [base] if os.path.isfile(base) else [os.path.join(d, x) for d, _, fs in os.walk(base) for x in fs]
        for path in paths:
            if "__pycache__" in path or not path.endswith((".html", ".json", ".css", ".js", ".py", ".cs", ".csproj", ".props")):
                continue
            with open(path, encoding="utf-8", errors="replace") as fh:
                for n, line in enumerate(fh, 1):
                    if bad.search(line):
                        leaks.append(f"{os.path.relpath(path, ROOT)}:{n}")
    for l in leaks:
        problems.append("leak: " + l)

    print(f"check: {len(pages)} pages parsed; {sum(len(p.errors) for p in pages.values())} HTML errors; "
          f"{sum(len(p.ids) for p in pages.values())} ids")
    print(f"check: index.json entries {len(entries)}, anchors missing {missing}")
    print(f"check: internal links {n_links} (+{n_ext} external); targets outside site/api not present yet: "
          f"{sorted(outside) if outside else 'none'}")
    print(f"check: HTML overload blocks {html_overloads} / dump members {dump_members}; "
          f"HTML type sections {html_types} / dump types {dump_types}")
    print(f"check: leaks {len(leaks)}")
    if problems:
        for p in problems[:60]:
            print("  PROBLEM", p)
        raise SystemExit(f"check: {len(problems)} problems")
    print("check: OK")
