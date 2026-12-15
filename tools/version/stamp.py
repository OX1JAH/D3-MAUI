#!/usr/bin/env python3
"""Write the project version into the places that display it.

Markers (nothing happens where a marker is absent):
  README.md              <!--version-->1.00<!--/version-->
  site/**/*.html         <span data-version>1.00</span>
  site/api/index.json    a top-level "version" string key

Usage: stamp.py [--root DIR] [--version X.YY] [--dry-run]
Python 3 standard library only. Stamping is idempotent.
"""
import argparse
import json
import os
import re
import sys

VERSION_RE = re.compile(r"^(\d+)\.(\d{2})$")

README_RE = re.compile(r"(<!--\s*version\s*-->)(.*?)(<!--\s*/version\s*-->)", re.S)
# A <span> carrying the bare attribute data-version (also data-version="..."), not data-version-foo.
SPAN_RE = re.compile(r"(<span\b[^>]*?\sdata-version(?=[\s>=/])[^>]*>)([^<]*)(</span>)", re.I)


def repo_root():
    return os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", ".."))


def read_version(root):
    """The display version from VERSION, or '1.00' if the file is missing."""
    path = os.path.join(root, "VERSION")
    if not os.path.exists(path):
        return "1.00"
    with open(path, encoding="utf-8") as f:
        value = f.read().strip()
    if not VERSION_RE.match(value):
        raise ValueError("VERSION must look like 1.00 (got %r)" % value)
    return value


def stamp_readme(text, version):
    return README_RE.sub(lambda m: m.group(1) + version + m.group(3), text)


def stamp_html(text, version):
    return SPAN_RE.sub(lambda m: m.group(1) + version + m.group(3), text)


def _skip_ws(s, i):
    while i < len(s) and s[i] in " \t\r\n":
        i += 1
    return i


def _string_end(s, i):
    """s[i] is '"'; return the index just past the closing quote."""
    i += 1
    while i < len(s):
        c = s[i]
        if c == "\\":
            i += 2
            continue
        if c == '"':
            return i + 1
        i += 1
    raise ValueError("unterminated string")


def stamp_json(text, version):
    """Replace the value of a top-level "version" key, keeping all other formatting."""
    try:
        data = json.loads(text)
    except ValueError:
        return text
    if not isinstance(data, dict) or "version" not in data:
        return text
    # Walk the text to find the top-level "version" key's value span.
    depth = 0
    i = 0
    n = len(text)
    while i < n:
        c = text[i]
        if c == '"':
            end = _string_end(text, i)
            if depth == 1 and json.loads(text[i:end]) == "version":
                j = _skip_ws(text, end)
                if j < n and text[j] == ":":
                    v = _skip_ws(text, j + 1)
                    # Find the end of the value with the decoder.
                    _, vend = json.JSONDecoder().raw_decode(text, v)
                    return text[:v] + json.dumps(version) + text[vend:]
            i = end
            continue
        if c in "{[":
            depth += 1
        elif c in "}]":
            depth -= 1
        i += 1
    return text


def targets(root):
    """(relative path, stamp function) for every existing file that may carry a marker."""
    out = []
    if os.path.isfile(os.path.join(root, "README.md")):
        out.append(("README.md", stamp_readme))
    site = os.path.join(root, "site")
    if os.path.isdir(site):
        for dirpath, dirnames, filenames in os.walk(site):
            dirnames[:] = sorted(d for d in dirnames if d != "node_modules")
            for name in sorted(filenames):
                if name.lower().endswith(".html"):
                    rel = os.path.relpath(os.path.join(dirpath, name), root).replace(os.sep, "/")
                    out.append((rel, stamp_html))
    if os.path.isfile(os.path.join(root, "site", "api", "index.json")):
        out.append(("site/api/index.json", stamp_json))
    return out


def stamper_for(rel):
    """The stamp function for a repo-relative path, or None."""
    rel = rel.replace(os.sep, "/")
    if rel == "README.md":
        return stamp_readme
    if rel == "site/api/index.json":
        return stamp_json
    if rel.startswith("site/") and rel.lower().endswith(".html"):
        return stamp_html
    return None


def read_text(path):
    with open(path, encoding="utf-8", newline="") as f:
        return f.read()


def write_text(path, text):
    with open(path, "w", encoding="utf-8", newline="") as f:
        f.write(text)


def stamp_tree(root, version, dry_run=False):
    """Stamp all marker files under root. Returns the repo-relative paths that changed."""
    changed = []
    for rel, fn in targets(root):
        path = os.path.join(root, rel)
        old = read_text(path)
        new = fn(old, version)
        if new != old:
            changed.append(rel)
            if not dry_run:
                write_text(path, new)
    return changed


def main(argv=None):
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("--root", default=repo_root(), help="project root (default: this repo)")
    ap.add_argument("--version", help="version to write (default: contents of VERSION)")
    ap.add_argument("--dry-run", action="store_true", help="report what would change, write nothing")
    args = ap.parse_args(argv)
    version = args.version or read_version(args.root)
    if not VERSION_RE.match(version):
        print("stamp: bad version %r (expected e.g. 1.00)" % version, file=sys.stderr)
        return 2
    changed = stamp_tree(args.root, version, args.dry_run)
    verb = "would stamp" if args.dry_run else "stamped"
    for rel in changed:
        print("stamp: %s %s -> %s" % (verb, rel, version))
    if not changed:
        print("stamp: nothing to change (%s)" % version)
    return 0


if __name__ == "__main__":
    sys.exit(main())
