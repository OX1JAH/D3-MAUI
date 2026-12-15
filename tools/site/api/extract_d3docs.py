"""Builds tools/site/api/d3docs.json from D3's own documentation sources (github.com/d3/d3, docs/*.md).

Only names, anchors, section titles and the one-line descriptions of D3's API index are kept, so the API reference
can link each D3.X member to its d3js.org page and group a module page the way D3's docs do.

    python3 -I tools/site/api/extract_d3docs.py <path to an extracted d3 repo docs/ folder> <exports.json>

exports.json: {"<package>": ["export", ...]} as printed by node from the real d3 packages (see api_gen.py --help).
"""
import json
import os
import re
import sys

HERE = os.path.dirname(os.path.abspath(__file__))


def main():
    docs, exports_path = sys.argv[1], sys.argv[2]
    api = open(os.path.join(docs, "api.md"), encoding="utf-8").read()
    modules = []
    mod = sec = None
    pending_desc = None
    for line in api.split("\n"):
        m = re.match(r"^## \[([^\]]+)\]\(\./([^)]+)\.md\)", line)
        if m:
            mod = {"module": m.group(1), "url": "https://d3js.org/" + m.group(2), "desc": "", "sections": []}
            modules.append(mod)
            sec = None
            pending_desc = mod
            continue
        m = re.match(r"^### \[([^\]]+)\]\(\./([^)#]+)\.md\)", line)
        if m and mod:
            sec = {"title": m.group(1), "url": "https://d3js.org/" + m.group(2), "desc": "", "items": []}
            mod["sections"].append(sec)
            pending_desc = sec
            continue
        m = re.match(r"^\* \[(.+?)\]\(\./([^)#]+)\.md(?:#([^)]+))?\)(?: - (.*))?$", line)
        if m and mod:
            label = m.group(1).replace("*", "").strip()
            item = {"label": label, "url": "https://d3js.org/" + m.group(2) + ("#" + m.group(3) if m.group(3) else ""),
                    "anchor": m.group(3) or "", "desc": (m.group(4) or "").strip()}
            if sec is None:
                sec = {"title": mod["module"], "url": mod["url"], "desc": "", "items": []}
                mod["sections"].append(sec)
            sec["items"].append(item)
            pending_desc = None
            continue
        if pending_desc is not None and line.strip() and not line.startswith("#") and not pending_desc["desc"]:
            pending_desc["desc"] = line.strip()
            pending_desc = None

    # Every heading anchor in the docs: export name -> page, for exports the API index does not list.
    anchors = {}
    for dirpath, _, files in os.walk(docs):
        for f in files:
            if not f.endswith(".md"):
                continue
            rel = os.path.relpath(os.path.join(dirpath, f), docs)[:-3].replace(os.sep, "/")
            for line in open(os.path.join(dirpath, f), encoding="utf-8"):
                for a in re.findall(r"^#+ .*\{#([A-Za-z0-9_$]+)\}\s*$", line):
                    anchors.setdefault(a, "https://d3js.org/" + rel + "#" + a)

    exports = json.load(open(exports_path, encoding="utf-8"))
    out = {"source": "github.com/d3/d3 docs/api.md and docs/**/*.md", "modules": modules, "anchors": anchors,
           "exports": exports}
    with open(os.path.join(HERE, "d3docs.json"), "w", encoding="utf-8") as f:
        json.dump(out, f, ensure_ascii=False, indent=1, sort_keys=False)
        f.write("\n")
    print(f"modules={len(modules)} sections={sum(len(m['sections']) for m in modules)} "
          f"items={sum(len(s['items']) for m in modules for s in m['sections'])} anchors={len(anchors)}")


if __name__ == "__main__":
    main()
