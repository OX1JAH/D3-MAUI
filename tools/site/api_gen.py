"""API reference generator for the D3-MAUI website: writes site/api/*.html and site/api/index.json.

Runs from the committed dump tools/site/api/api.json (no .NET needed). The dump is made by the ApiDump tool from the
compiled D3.dll / D3.Maui.dll and their XML docs:

    python3 tools/site/api_gen.py              # regenerate site/api/ from tools/site/api/api.json
    python3 tools/site/api_gen.py --refresh    # rebuild both libraries (into .work/site-api/), re-dump, regenerate
    python3 tools/site/api_gen.py --check      # regenerate, then verify anchors, links, HTML and counts

tools/site/build.py calls main(). D3 module grouping and the d3js.org links come from tools/site/api/d3docs.json
(made by tools/site/api/extract_d3docs.py from D3's own docs and the real d3 export list).
"""
import html
import json
import os
import re
import subprocess
import sys
import xml.etree.ElementTree as ET
from collections import Counter, OrderedDict, defaultdict

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.normpath(os.path.join(HERE, "..", ".."))
SITE = os.path.join(ROOT, "site")
API_DIR = os.path.join(SITE, "api")
DUMP = os.path.join(HERE, "api", "api.json")
D3DOCS = os.path.join(HERE, "api", "d3docs.json")
WORK = os.path.join(ROOT, ".work", "site-api")

sys.path.insert(0, HERE)
try:
    import shell  # noqa: E402  (the shared page shell, owned by the site build)
except ImportError:  # pragma: no cover - stand-in only used when shell.py is missing
    shell = None

GH = getattr(shell, "GH", "https://github.com/OX1JAH/D3-MAUI")

# ------------------------------------------------------------------------------------------------ pages / modules

D3_MODULES = ["array", "axis", "brush", "chord", "color", "contour", "delaunay", "dispatch", "drag", "dsv", "ease",
              "fetch", "force", "format", "geo", "hierarchy", "interpolate", "path", "polygon", "quadtree", "random",
              "scale", "scale-chromatic", "selection", "shape", "time", "time-format", "timer", "transition", "zoom"]
SUPPORT = OrderedDict([
    ("core", ("Core", "The D3 entry class, d3.version, and the shared contracts and JS-semantics types every module uses.")),
    ("dom", ("Dom", "The C# element tree that stands in for the browser DOM (documents, elements, events, CSS, SVG).")),
    ("internmap", ("internmap", "Maps and sets keyed by primitive values (port of the internmap package).")),
    ("delaunator", ("delaunator", "Fast Delaunay triangulation of 2D points (port of the delaunator package).")),
    ("robust-predicates", ("robust-predicates", "Exact orientation and in-circle tests (port of the robust-predicates package).")),
])
SUPPORT_FOLDERS = {"Core": "core", "Dom": "dom", "InternMap": "internmap", "Delaunator": "delaunator",
                   "RobustPredicates": "robust-predicates"}
MAUI = OrderedDict([
    ("Views", "The chart views: D3View (element tree) and D3CanvasView (direct drawing)."),
    ("Charts", "Ready-made chart controls and their bindable properties and design tokens."),
    ("Axes", "Axes, plot bands and lines, axis hover, and colour-scale legends for MAUI charts."),
    ("Tooltips", "Hover and tap tooltips: content, layout, crosshairs and markers."),
    ("Labels", "Data labels and legends: placement, collision handling and painting."),
    ("Input", "Pointer, touch and keyboard input routed into the element tree."),
    ("Rendering", "Draws the element tree (SVG semantics, CSS styles, paint servers) on a MAUI canvas."),
    ("Drawing", "Path, colour and text helpers between D3 and Microsoft.Maui.Graphics."),
    ("Layout", "Text measurement and render layout."),
    ("Timing", "Frame sources and the MAUI timer host that drives D3 timers and transitions."),
])

JS_TYPE_RENAMES = {
    # JS class -> C# type, where the port renamed it (docs/port/reports/Hierarchy.md: JS `Node` -> HierarchyNode<T>).
    "Node": "T:D3Net.HierarchyNode`1",
}


def kebab(folder):
    if folder in SUPPORT_FOLDERS:
        return SUPPORT_FOLDERS[folder]
    return re.sub(r"(?<!^)(?=[A-Z])", "-", folder).lower()


def page_of_file(path):
    parts = path.split("/")
    if parts[0] == "src" and parts[1] == "D3":
        return kebab(parts[2]) if len(parts) > 3 else "core"
    if parts[0] == "src" and parts[1] == "D3.Maui":
        return "maui-" + parts[2].lower()
    raise ValueError("unexpected source path " + path)


# ------------------------------------------------------------------------------------------------ helpers

def esc(s):
    return html.escape(str(s), quote=True)


def md_plain(s):
    """D3's API index descriptions use *emphasis*; show them as plain text."""
    s = re.sub(r"\[([^\]]+)\]\([^)]*\)", r"\1", s or "")
    return re.sub(r"\*([^*]+)\*", r"\1", s)


def lower_first(s):
    return s[:1].lower() + s[1:]


def short_type_name(name):
    return name.split("<")[0]


# ------------------------------------------------------------------------------------------------ model

class Model:
    def __init__(self, dump, d3docs):
        self.dump = dump
        self.d3docs = d3docs
        self.types = dump["types"]
        self.by_id = {}          # doc id -> (page, anchor)
        self.pages = OrderedDict()
        self.entries = []        # index.json entries
        self.exports = set(d3docs["exports"]["d3"])
        self.export_pkg = {}
        for pkg, names in d3docs["exports"].items():
            if pkg == "d3" or not isinstance(names, list):
                continue
            for n in names:
                self.export_pkg.setdefault(n, pkg)
        self.doc_url = {}
        self.doc_section = {}
        for mod in d3docs["modules"]:
            for si, sec in enumerate(mod["sections"]):
                for it in sec["items"]:
                    label = it["label"].replace("new ", "").replace("d3.", "").strip()
                    if re.fullmatch(r"[A-Za-z_$][\w$]*", label) and it["anchor"]:
                        self.doc_url.setdefault(label, it["url"])
                        self.doc_section.setdefault(label, (mod["module"], si))
        self.build()

    def js_url(self, export):
        if export in self.doc_url:
            return self.doc_url[export]
        if export in self.d3docs["anchors"]:
            return self.d3docs["anchors"][export]
        pkg = self.export_pkg.get(export)
        if pkg and pkg.startswith("d3-"):
            return "https://d3js.org/" + pkg
        if pkg == "internmap":
            return "https://d3js.org/d3-array"
        return None

    def build(self):
        # pages
        for m in D3_MODULES:
            dm = next((x for x in self.d3docs["modules"] if x["module"] == "d3-" + m), None)
            self.pages[m] = dict(key=m, group="d3", title="d3-" + m, folder="src/D3/" + "".join(
                w.capitalize() for w in m.split("-")), desc=md_plain(dm["desc"]) if dm else "", d3url=dm["url"] if dm else None,
                sections=dm["sections"] if dm else [], funcs=[], types=[])
        for key, (title, desc) in SUPPORT.items():
            folder = next(f for f, k in SUPPORT_FOLDERS.items() if k == key)
            self.pages[key] = dict(key=key, group="support", title=title, folder="src/D3/" + folder, desc=desc,
                                   d3url=None, sections=[], funcs=[], types=[])
        for area, desc in MAUI.items():
            key = "maui-" + area.lower()
            self.pages[key] = dict(key=key, group="maui", title="D3.Maui " + area, folder="src/D3.Maui/" + area,
                                   desc=desc, d3url=None, sections=[], funcs=[], types=[])

        # types -> pages
        for t in self.types:
            if t["id"] == "T:D3Net.D3":
                page = "core"
            else:
                c = Counter(page_of_file(l["file"]) for l in t["locations"])
                page = c.most_common(1)[0][0] if c else None
            if page not in self.pages:
                raise SystemExit(f"type {t['name']} maps to unknown page {page}")
            t["_page"] = page

        # D3 static members, grouped by name per page
        d3 = next(t for t in self.types if t["id"] == "T:D3Net.D3")
        groups = OrderedDict()
        for m in d3["members"]:
            page = page_of_file(m["file"])
            groups.setdefault((page, m["name"]), []).append(m)
        for (page, name), ms in groups.items():
            ms.sort(key=lambda m: (m.get("file", ""), m.get("line", 0)))
            js = lower_first(name) if lower_first(name) in self.exports else None
            g = dict(name=name, anchor=name, members=ms, js=js, jsurl=self.js_url(js) if js else None, page=page,
                     full="D3." + name)
            self.pages[page]["funcs"].append(g)
            for m in ms:
                self.by_id[m["id"]] = (page, name)

        # type anchors (unique per page; D3 functions keep the bare name)
        func_anchors = defaultdict(set)
        for p in self.pages.values():
            for g in p["funcs"]:
                func_anchors[p["key"]].add(g["anchor"])
        by_page_name = defaultdict(list)
        for t in self.types:
            if t["id"] == "T:D3Net.D3":
                continue
            by_page_name[(t["_page"], self.type_base(t))].append(t)
        self.d3type = d3
        d3["_anchor"] = "D3"
        d3["_base"] = "D3"
        self.by_id[d3["id"]] = ("core", "D3")
        for (page, base), ts in by_page_name.items():
            for t in ts:
                a = base
                if len(ts) > 1 and t["arity"] > 0:
                    a = f"{base}-{t['arity']}"
                t["_base"] = a
                t["_anchor"] = a + "-type" if a in func_anchors[page] else a
                self.by_id[t["id"]] = (page, t["_anchor"])
        for t in self.types:
            if t["id"] == "T:D3Net.D3":
                continue
            self.pages[t["_page"]]["types"].append(t)
            t["_groups"] = self.member_groups(t)
            for g in t["_groups"]:
                for m in g["members"]:
                    self.by_id[m["id"]] = (t["_page"], g["anchor"])
        self.pages["core"]["types"].insert(0, d3)
        d3["_groups"] = []

        # JS names of types (classes exported by d3)
        for t in self.types:
            t["_js"] = None
        for e in self.exports:
            if not e[:1].isupper():
                continue
            tid = JS_TYPE_RENAMES.get(e)
            cands = [t for t in self.types if (t["id"] == tid if tid else (t["simpleName"] == e and "." not in t["name"].split("<")[0]))]
            for t in cands:
                t["_js"] = e
                t["_jsurl"] = self.js_url(e)

        # extension methods: index by extended type id
        self.extensions = defaultdict(list)
        for t in self.types:
            for g in t.get("_groups", []):
                for m in g["members"]:
                    if m["kind"] == "extension" and m.get("extends"):
                        self.extensions[m["extends"]].append((t, g, m))

        # sort (the D3 class first on the Core page)
        for p in self.pages.values():
            p["types"].sort(key=lambda t: (t is not d3, t["name"].lower()))

    @staticmethod
    def type_base(t):
        # Outer.Inner<T> -> Outer.Inner ; generic args removed at every level
        return re.sub(r"<[^<>]*>", "", re.sub(r"<[^<>]*>", "", re.sub(r"<[^<>]*>", "", t["name"])))

    def member_groups(self, t):
        groups = OrderedDict()
        order = {"constructor": 0, "property": 1, "indexer": 1, "field": 2, "constant": 2, "enum value": 2, "event": 3,
                 "method": 4, "extension": 4, "operator": 5, "conversion": 5}
        for m in t["members"]:
            if m["kind"] == "constructor":
                key = "ctor"
            elif m["kind"] == "indexer":
                key = "this"
            else:
                key = m["name"]
            groups.setdefault(key, []).append(m)
        out = []
        for key, ms in groups.items():
            ms.sort(key=lambda m: (m.get("line", 0)))
            k = ms[0]["kind"]
            out.append(dict(key=key, anchor=f"{t['_base']}.{key}", members=ms, kind=k, order=order.get(k, 9)))
        out.sort(key=lambda g: (g["order"], g["key"].lower()))
        return out

    def url(self, doc_id, from_page):
        hit = self.by_id.get(doc_id)
        if not hit:
            return None
        page, anchor = hit
        return ("" if page == from_page else page + ".html") + "#" + anchor


# ------------------------------------------------------------------------------------------------ docs

KIND_CLASS = {"Keyword": "k", "ClassName": "t", "RecordClassName": "t", "StructName": "t", "RecordStructName": "t",
              "InterfaceName": "t", "EnumName": "t", "DelegateName": "t", "TypeParameterName": "tp",
              "ParameterName": "p", "MethodName": "m", "PropertyName": "m", "FieldName": "m", "EventName": "m",
              "ConstantName": "m", "EnumMemberName": "m", "ExtensionMethodName": "m", "NumericLiteral": "n",
              "StringLiteral": "s", "Operator": "k"}


def ms_learn(cid):
    """learn.microsoft.com link for a BCL/MAUI cref, or None."""
    kind, _, rest = cid.partition(":")
    if not rest.startswith(("System.", "Microsoft.Maui.", "Microsoft.Extensions.")):
        return None
    rest = rest.split("(")[0]
    if kind in ("M", "P", "F", "E"):
        rest = re.sub(r"``\d+", "", rest)
    if kind == "M" and rest.endswith("#ctor"):
        rest = rest[: -len(".#ctor")] + ".-ctor"
    rest = rest.replace("`", "-").lower()
    return "https://learn.microsoft.com/dotnet/api/" + rest


def cref_text(cid, ctx_type=None):
    kind, _, rest = cid.partition(":")
    if cid.startswith("!:"):
        return rest
    rest = rest.split("(")[0]
    rest = re.sub(r"``\d+", "", rest)
    rest = re.sub(r"`\d+", "", rest)
    parts = rest.split(".")
    if kind == "T":
        return parts[-1]
    name = parts[-1]
    if name == "#ctor":
        return "new " + parts[-2]
    if ctx_type and len(parts) >= 2 and parts[-2] == ctx_type:
        return name
    return ".".join(parts[-2:]) if len(parts) >= 2 else name


class DocRenderer:
    def __init__(self, model, page, ctx_type=None):
        self.model = model
        self.page = page
        self.ctx_type = ctx_type

    def link(self, cid, text=None):
        txt = text if text else cref_text(cid, self.ctx_type)
        u = self.model.url(cid, self.page)
        if u:
            return f'<a href="{esc(u)}"><code>{esc(txt)}</code></a>'
        ext = ms_learn(cid)
        if ext:
            return f'<a href="{esc(ext)}" rel="external"><code>{esc(txt)}</code></a>'
        return f"<code>{esc(txt)}</code>"

    def inline(self, el, ws=True):
        """Render mixed content of el (text + children)."""
        out = [self.text(el.text)]
        for c in el:
            out.append(self.node(c))
            out.append(self.text(c.tail))
        return "".join(out)

    @staticmethod
    def text(s):
        if not s:
            return ""
        return esc(re.sub(r"\s+", " ", s))

    def node(self, c):
        tag = c.tag
        if tag == "c":
            return f"<code>{esc(''.join(c.itertext()))}</code>"
        if tag == "code":
            return self.code_block("".join(c.itertext()))
        if tag == "para":
            return f'<div class="para">{self.inline(c).strip()}</div>'
        if tag in ("see", "seealso"):
            if c.get("langword"):
                return f"<code>{esc(c.get('langword'))}</code>"
            if c.get("href"):
                label = "".join(c.itertext()).strip() or c.get("href")
                return f'<a href="{esc(c.get("href"))}" rel="external">{esc(label)}</a>'
            if c.get("cref"):
                label = "".join(c.itertext()).strip() or None
                return self.link(c.get("cref"), label)
            return self.inline(c)
        if tag in ("paramref", "typeparamref"):
            return f'<code class="pr">{esc(c.get("name", ""))}</code>'
        if tag == "br":
            return "<br>"
        if tag in ("b", "strong"):
            return f"<strong>{self.inline(c)}</strong>"
        if tag in ("i", "em"):
            return f"<em>{self.inline(c)}</em>"
        if tag == "a":
            return f'<a href="{esc(c.get("href", "#"))}" rel="external">{self.inline(c)}</a>'
        if tag == "list":
            return self.list_block(c)
        if tag == "inheritdoc":
            return ""
        return self.inline(c)

    def list_block(self, c):
        typ = c.get("type", "bullet")
        items = c.findall("item")
        if typ == "table":
            head = c.find("listheader")
            rows = []
            if head is not None:
                rows.append("<tr>" + "".join(f"<th>{self.inline(x)}</th>" for x in head) + "</tr>")
            for it in items:
                cells = list(it) or [it]
                rows.append("<tr>" + "".join(f"<td>{self.inline(x)}</td>" for x in cells) + "</tr>")
            return '<div class="table-wrap"><table>' + "".join(rows) + "</table></div>"
        tag = "ol" if typ == "number" else "ul"
        lis = []
        for it in items:
            term, desc = it.find("term"), it.find("description")
            if term is not None or desc is not None:
                body = (f"<strong>{self.inline(term)}</strong>" if term is not None else "")
                if desc is not None:
                    body += (" — " if term is not None else "") + self.inline(desc)
            else:
                body = self.inline(it)
            lis.append(f"<li>{body.strip()}</li>")
        return f"<{tag}>" + "".join(lis) + f"</{tag}>"

    @staticmethod
    def code_block(src):
        lines = src.strip("\n").split("\n")
        ind = min((len(l) - len(l.lstrip()) for l in lines if l.strip()), default=0)
        src = "\n".join(l[ind:] for l in lines)
        if shell is not None:
            return shell.code(src, "csharp").replace("<div ", '<div translate="no" ', 1)
        return f'<div class="code"><pre><code>{esc(src)}</code></pre><button class="copy" type="button">Copy</button></div>'

    def block(self, el):
        """Block-level rendering of a doc element (summary, remarks, ...): wrapped in a div."""
        s = self.inline(el).strip()
        return s


def parse_doc(xml):
    if not xml:
        return None
    try:
        return ET.fromstring(xml)
    except ET.ParseError:
        return None


def plain(el):
    """Plain text of a doc element (crefs shown by short name)."""
    if el is None:
        return ""
    out = []

    def walk(e):
        if e.tag in ("see", "seealso") and e.get("cref") and not "".join(e.itertext()).strip():
            out.append(cref_text(e.get("cref")))
        elif e.tag in ("see", "seealso") and e.get("langword"):
            out.append(e.get("langword"))
        elif e.tag in ("paramref", "typeparamref"):
            out.append(e.get("name", ""))
        else:
            if e.text:
                out.append(e.text)
            for c in e:
                walk(c)
                if c.tail:
                    out.append(c.tail)

    walk(el)
    return re.sub(r"\s+", " ", "".join(out)).strip()


def summary_of(m):
    d = parse_doc(m.get("doc"))
    if d is None:
        return None
    s = d.find("summary")
    if s is None:
        return None
    txt = plain(s)
    return txt or None


# ------------------------------------------------------------------------------------------------ signatures

def render_sig(model, page, parts, kind):
    """Signature parts -> highlighted HTML, wrapping long parameter lists one per line."""
    text = "".join(p[0] for p in parts)
    wrap = len(text) > 92
    out = []
    depth = 0       # () and [] depth
    angle = 0
    name_seen = False
    plist_depth = None
    for i, p in enumerate(parts):
        t, k = p[0], p[1]
        rid = p[2] if len(p) > 2 else None
        if k in ("MethodName", "ExtensionMethodName", "DelegateName", "PropertyName") or (
                kind in ("constructor",) and k in ("ClassName", "StructName", "RecordClassName", "RecordStructName")) or (
                t == "operator" and k == "Keyword") or (t == "this" and k == "Keyword"):
            if depth == 0 and angle == 0:
                name_seen = True
        if k == "Punctuation" or k == "Operator":
            if t == "<":
                angle += 1
            elif t == ">":
                angle -= 1
            if t in ("(", "[") and angle == 0:
                if wrap and name_seen and plist_depth is None and depth == 0 and _has_params(parts, i):
                    plist_depth = depth
                    depth += 1
                    out.append(esc(t) + "\n    ")
                    continue
                depth += 1
            elif t in (")", "]") and angle == 0:
                depth -= 1
                if plist_depth is not None and depth == plist_depth:
                    out.append("\n" + esc(t))
                    plist_depth = -1
                    continue
            elif t == "," and plist_depth is not None and plist_depth >= 0 and depth == plist_depth + 1 and angle == 0:
                out.append(",\n   ")   # following Space part supplies the 4th space
                continue
            out.append(esc(t))
            continue
        cls = KIND_CLASS.get(k)
        if rid and cls == "t":
            u = model.url(rid, page)
            if u:
                out.append(f'<a class="t" href="{esc(u)}">{esc(t)}</a>')
                continue
        out.append(f'<span class="{cls}">{esc(t)}</span>' if cls else esc(t))
    return "".join(out)


def _has_params(parts, i):
    nxt = parts[i + 1][0] if i + 1 < len(parts) else ""
    return nxt not in (")", "]")


def sig_text(parts):
    return "".join(p[0] for p in parts)


def sig_block(model, page, parts, kind):
    return ('<div class="code sig" translate="no"><pre><code>' + render_sig(model, page, parts, kind)
            + '</code></pre><button class="copy" type="button" aria-label="Copy signature">Copy</button></div>')


# ------------------------------------------------------------------------------------------------ page rendering

def src_link(file, line):
    if not file:
        return ""
    u = f"{GH}/blob/main/{file}" + (f"#L{line}" if line else "")
    return f'<a class="src" href="{esc(u)}" rel="external">Source</a>'


def render_doc(model, page, m, ctx_type, show_summary=True):
    d = parse_doc(m.get("doc"))
    if d is None:
        return ""
    r = DocRenderer(model, page, ctx_type)
    out = []
    s = d.find("summary")
    if show_summary and s is not None and r.block(s):
        out.append(f'<div class="doc-summary">{r.block(s)}</div>')
    tparams = [x for x in d.findall("typeparam") if r.block(x)]
    params = [x for x in d.findall("param")]
    if params:
        rows = "".join(f'<tr><td><code class="pr">{esc(x.get("name", ""))}</code></td><td>{r.block(x) or ""}</td></tr>'
                       for x in params)
        out.append('<div class="table-wrap"><table class="params"><thead><tr><th>Parameter</th><th>Description</th>'
                   f"</tr></thead><tbody>{rows}</tbody></table></div>")
    if tparams:
        rows = "".join(f'<tr><td><code class="pr">{esc(x.get("name", ""))}</code></td><td>{r.block(x)}</td></tr>'
                       for x in tparams)
        out.append('<div class="table-wrap"><table class="params"><thead><tr><th>Type parameter</th><th>Description'
                   f"</th></tr></thead><tbody>{rows}</tbody></table></div>")
    for tag, label in (("returns", "Returns"), ("value", "Value")):
        x = d.find(tag)
        if x is not None and r.block(x):
            out.append(f'<div class="doc-field"><span class="lbl">{label}</span> {r.block(x)}</div>')
    exc = d.findall("exception")
    if exc:
        rows = "".join(f'<tr><td>{r.link(x.get("cref", "!:Exception"))}</td><td>{r.block(x)}</td></tr>' for x in exc)
        out.append('<div class="table-wrap"><table class="params"><thead><tr><th>Exception</th><th>When</th></tr>'
                   f"</thead><tbody>{rows}</tbody></table></div>")
    x = d.find("remarks")
    if x is not None and r.block(x):
        out.append(f'<div class="doc-remarks"><span class="lbl">Remarks</span> {r.block(x)}</div>')
    for x in d.findall("example"):
        out.append(f'<div class="doc-example"><span class="lbl">Example</span> {r.block(x)}</div>')
    sa = d.findall("seealso")
    if sa:
        out.append('<div class="doc-field"><span class="lbl">See also</span> '
                   + ", ".join(r.node(x) for x in sa) + "</div>")
    return "".join(out)


def obsolete_badge(m):
    if m.get("obsolete") is None:
        return ""
    msg = m["obsolete"]
    return f'<p class="obsolete"><strong>Obsolete.</strong> {esc(msg)}</p>'


def render_group(model, page, g, ctx_type, heading, js=None, jsurl=None, level="h3", extra=""):
    """One anchor: all overloads of a name."""
    out = [f'<section class="member" id="{esc(g["anchor"])}">']
    meta = []
    if js:
        if jsurl:
            meta.append(f'<a class="js" href="{esc(jsurl)}" rel="external" title="D3 documentation for d3.{esc(js)}">'
                        f'd3.{esc(js)}</a>')
        else:
            meta.append(f'<span class="js">d3.{esc(js)}</span>')
    first = g["members"][0]
    meta.append(f'<span class="kind">{esc(first["kind"])}</span>')
    if len(g["members"]) > 1:
        meta.append(f'<span class="kind">{len(g["members"])} overloads</span>')
    out.append(f'<{level} class="mh"><a class="anchor" href="#{esc(g["anchor"])}">{esc(heading)}</a></{level}>')
    out.append('<p class="meta">' + "".join(meta) + "</p>")
    out.append(extra)
    prev_doc = None
    for m in g["members"]:
        out.append('<div class="overload">')
        out.append(sig_block(model, page, m["signature"], m["kind"]))
        out.append(obsolete_badge(m))
        doc = m.get("doc")
        if doc and doc != prev_doc:
            out.append(render_doc(model, page, m, ctx_type))
        elif doc and doc == prev_doc:
            out.append('<p class="same">Same documentation as the overload above.</p>')
        prev_doc = doc
        out.append(f'<p class="links">{src_link(m.get("file"), m.get("line"))}</p>')
        out.append("</div>")
    out.append("</section>")
    return "".join(out)


def member_heading(t, g):
    base = short_type_name(t["name"])
    k = g["key"]
    if k == "ctor":
        return f"new {base}()"
    if k == "this":
        return f"{base}[…] (indexer)"
    if k.startswith("op_"):
        if k in ("op_Implicit", "op_Explicit"):
            return f"{base} {k[3:].lower()} conversion"
        return f"{base} operator {OPS.get(k, k[3:])}"
    if g["kind"] in ("method", "extension"):
        return f"{base}.{k}()"
    return f"{base}.{k}"


OPS = {"op_Addition": "+", "op_Subtraction": "-", "op_Multiply": "*", "op_Division": "/", "op_Equality": "==",
       "op_Inequality": "!=", "op_UnaryNegation": "-", "op_LessThan": "<", "op_GreaterThan": ">"}

GROUP_TITLES = {0: "Constructors", 1: "Properties", 2: "Fields", 3: "Events", 4: "Methods", 5: "Operators"}


def render_type(model, page, t):
    out = [f'<section class="type" id="{esc(t["_anchor"])}">']
    meta = []
    if t.get("_js"):
        u = t.get("_jsurl")
        meta.append((f'<a class="js" href="{esc(u)}" rel="external">' if u else '<span class="js">')
                    + f'd3.{esc(t["_js"])}' + ("</a>" if u else "</span>"))
    meta.append(f'<span class="kind">{esc(t["kind"])}</span>')
    meta.append(f'<span class="kind">{esc(t["namespace"])}</span>')
    out.append(f'<h3 class="th"><a class="anchor" href="#{esc(t["_anchor"])}">{esc(t["name"])}</a></h3>')
    out.append('<p class="meta">' + "".join(meta) + "</p>")
    out.append(sig_block(model, page, t["signature"], "type"))
    out.append(obsolete_badge(t))
    out.append(render_doc(model, page, t, short_type_name(t["simpleName"])))
    locs = t["locations"]
    if t["id"] == "T:D3Net.D3":
        out.append('<p class="links">Declared as a partial class across every module folder; each <code>D3.X</code> '
                   'member is listed on the page of the module that declares it.</p>')
    elif locs:
        out.append(f'<p class="links">{src_link(locs[0]["file"], locs[0]["line"])}</p>')
    # extension methods that target this type
    exts = model.extensions.get(t["id"], [])
    if exts:
        seen = set()
        items = []
        for (dt, dg, dm) in exts:
            if dg["anchor"] in seen:
                continue
            seen.add(dg["anchor"])
            u = model.url(dm["id"], page)
            items.append(f'<li><a href="{esc(u)}"><code>{esc(short_type_name(dt["name"]))}.{esc(dg["key"])}</code></a></li>')
        out.append('<div class="ext"><span class="lbl">Extension methods for this type</span><ul class="chips">'
                   + "".join(items) + "</ul></div>")
    groups = t.get("_groups", [])
    if groups:
        chips = "".join(f'<li><a href="#{esc(g["anchor"])}"><code>{esc(chip_label(g))}</code></a></li>' for g in groups)
        out.append(f'<div class="type-index"><span class="lbl">Members</span><ul class="chips">{chips}</ul></div>')
        cur = None
        for g in groups:
            if g["order"] != cur:
                cur = g["order"]
                out.append(f'<h4 class="gh">{GROUP_TITLES.get(cur, "Members")}</h4>')
            elsewhere = ""
            files = {page_of_file(m["file"]) for m in g["members"] if m.get("file")}
            others = sorted(f for f in files if f != t["_page"])
            if others:
                elsewhere = ('<p class="note-sm">Declared in '
                             + ", ".join(f'<a href="{esc(o)}.html">{esc(model.pages[o]["title"])}</a>' for o in others)
                             + ".</p>")
            out.append(render_group(model, page, g, short_type_name(t["simpleName"]), member_heading(t, g),
                                    level="h5", extra=elsewhere))
    out.append("</section>")
    return "".join(out)


def chip_label(g):
    k = g["key"]
    if k == "ctor":
        return "constructor"
    if k == "this":
        return "this[]"
    if k.startswith("op_"):
        return OPS.get(k, k[3:].lower())
    return k + ("()" if g["kind"] in ("method", "extension") else "")


def search_box():
    return ('<div class="api-search" data-api-search hidden>'
            '<label for="api-q" class="lbl">Search the API</label>'
            '<div class="api-search__box"><input id="api-q" type="search" role="combobox" aria-expanded="false" '
            'aria-controls="api-results" aria-autocomplete="list" autocomplete="off" spellcheck="false" '
            'placeholder="Type a name, e.g. ScaleLinear or scaleLinear"><kbd>/</kbd></div>'
            '<ul id="api-results" role="listbox" aria-label="Search results" hidden></ul>'
            '<p class="api-search__status" role="status" aria-live="polite"></p></div>')


def all_modules_nav(model, current):
    groups = [("D3 modules", "d3"), ("Support", "support"), ("D3.Maui", "maui")]
    out = ['<details class="api-mods"><summary>All modules</summary><nav aria-label="API modules">']
    for title, g in groups:
        out.append(f'<p class="lbl">{title}</p><ul>')
        for p in model.pages.values():
            if p["group"] != g:
                continue
            cur = ' aria-current="page"' if p["key"] == current else ""
            out.append(f'<li><a href="{esc(p["key"])}.html"{cur}>{esc(p["title"])}</a></li>')
        out.append("</ul>")
    out.append("</nav></details>")
    return "".join(out)


def counts(p):
    n_types = len([t for t in p["types"] if t["id"] != "T:D3Net.D3"]) + (1 if any(t["id"] == "T:D3Net.D3" for t in p["types"]) else 0)
    n_members = sum(len(g["members"]) for g in p["funcs"]) + sum(
        len(g["members"]) for t in p["types"] for g in t.get("_groups", []))
    n_anchors = len(p["funcs"]) + len(p["types"]) + sum(len(t.get("_groups", [])) for t in p["types"])
    return n_types, n_members, n_anchors


def render_module(model, p):
    page = p["key"]
    funcs = p["funcs"]
    types = p["types"]
    sections = []   # (title, desc, url, funcs, types)
    used_f, used_t = set(), set()
    if p["group"] == "d3" and p["sections"]:
        fmap = {g["js"]: g for g in funcs if g["js"]}
        for sec in p["sections"]:
            fs = []
            for it in sec["items"]:
                label = it["label"].replace("new ", "").replace("d3.", "").strip()
                g = fmap.get(label)
                if g and id(g) not in used_f:
                    fs.append(g)
                    used_f.add(id(g))
            sections.append([sec["title"], md_plain(sec["desc"]), sec["url"], fs, []])
        # types go to the section whose functions return them (most common)
        for t in types:
            votes = Counter()
            for si, s in enumerate(sections):
                for g in s[3]:
                    for m in g["members"]:
                        ret = return_ids(m)
                        if t["id"] in ret:
                            votes[si] += 1
            for si, sec in enumerate(p["sections"]):
                if t.get("_js") and any(i["label"].replace("new ", "").strip() == t["_js"] for i in sec["items"]):
                    votes[si] += 100
            if votes:
                si = votes.most_common(1)[0][0]
                sections[si][4].append(t)
                used_t.add(id(t))
    rest_f = sorted([g for g in funcs if id(g) not in used_f], key=lambda g: g["name"].lower())
    rest_t = [t for t in types if id(t) not in used_t]
    if rest_f:
        sections.append(["Other functions" if sections else "Functions", "", None, rest_f, []])
    if rest_t:
        sections.append(["Types" if not sections or p["group"] != "d3" else "Other types", "", None, [], rest_t])
    sections = [s for s in sections if s[3] or s[4]]

    n_types, n_members, n_anchors = counts(p)
    body = []
    body.append('<div class="wrap api" data-api>')
    body.append('<div class="api-layout">')
    # sidebar
    toc = ['<details class="api-toc" data-toc><summary>On this page</summary><nav aria-label="On this page"><ol>']
    for si, s in enumerate(sections):
        sid = "s-" + slug(s[0])
        toc.append(f'<li><a class="sec" href="#{sid}">{esc(s[0])}</a><ol>')
        for g in s[3]:
            toc.append(f'<li><a href="#{esc(g["anchor"])}"><code>D3.{esc(g["name"])}</code></a></li>')
        for t in s[4]:
            toc.append(f'<li><a href="#{esc(t["_anchor"])}"><code>{esc(t["name"])}</code></a></li>')
        toc.append("</ol></li>")
    toc.append("</ol></nav></details>")
    body.append('<aside class="api-side">' + "".join(toc) + all_modules_nav(model, page) + "</aside>")
    # main
    body.append('<article class="api-main">')
    body.append(f'<nav class="crumbs" aria-label="Breadcrumb"><a href="index.html">API</a> <span aria-hidden="true">/</span> '
                f'<span>{esc(p["title"])}</span></nav>')
    body.append(search_box())
    eyebrow = {"d3": "D3 module · namespace D3Net", "support": "Support · namespace D3Net",
               "maui": "MAUI layer · namespace D3Net.Maui"}[p["group"]]
    body.append(f'<header class="api-head"><p class="eyebrow">{eyebrow}</p><h1>{esc(p["title"])}</h1>')
    if p["desc"]:
        body.append(f'<p class="lede">{esc(p["desc"])}</p>')
    facts = [plural(n_types, "type"), plural(n_members, "member"), f'<a href="{GH}/tree/main/{p["folder"]}" rel="external">{esc(p["folder"])}</a>']
    if p.get("d3url"):
        facts.append(f'<a href="{esc(p["d3url"])}" rel="external">D3 docs</a>')
    body.append('<p class="facts">' + " · ".join(facts) + "</p></header>")
    for s in sections:
        sid = "s-" + slug(s[0])
        body.append(f'<section class="api-sec" aria-labelledby="{sid}"><h2 id="{sid}">{esc(s[0])}</h2>')
        if s[1] or s[2]:
            body.append('<p class="sec-desc">' + esc(s[1]) + (
                f' <a href="{esc(s[2])}" rel="external">D3 docs</a>' if s[2] else "") + "</p>")
        for g in s[3]:
            body.append(render_group(model, page, g, "D3", "D3." + g["name"], js=g["js"], jsurl=g["jsurl"]))
        for t in s[4]:
            body.append(render_type(model, page, t))
        body.append("</section>")
    # members other modules add to types on this page / this module adds elsewhere
    adds = []
    for t in model.types:
        if t["_page"] == page or t["id"] == "T:D3Net.D3":
            continue
        for g in t.get("_groups", []):
            if any(m.get("file") and page_of_file(m["file"]) == page for m in g["members"]):
                adds.append((t, g))
    if adds:
        body.append('<section class="api-sec" aria-labelledby="s-elsewhere"><h2 id="s-elsewhere">Declared here, listed with their type</h2>'
                    '<p class="sec-desc">This module’s source folder also adds these members to types documented on other pages.</p><ul class="chips">')
        for t, g in adds:
            body.append(f'<li><a href="{esc(t["_page"])}.html#{esc(g["anchor"])}"><code>{esc(short_type_name(t["name"]))}.{esc(g["key"])}</code></a></li>')
        body.append("</ul></section>")
    body.append("</article></div></div>")
    return "".join(body), n_types, n_members


def return_ids(m):
    """Doc ids of named types in the return-type portion of a member signature (before the member name)."""
    ids = set()
    for p in m["signature"]:
        if p[1] in ("MethodName", "PropertyName", "FieldName"):
            break
        if len(p) > 2 and p[2]:
            ids.add(p[2])
    return ids


def plural(n, word):
    return f"{n} {word}" + ("" if n == 1 else "s")


def slug(s):
    return re.sub(r"[^a-z0-9]+", "-", s.lower()).strip("-")


# ------------------------------------------------------------------------------------------------ index page + json

NAMING_RULES = [
    ("Namespace", "Everything from D3 is in the single namespace <code>D3Net</code>; the MAUI layer is "
                  "<code>D3Net.Maui</code>."),
    ("Functions", "<code>d3.fooBar(…)</code> becomes the static method <code>D3.FooBar(…)</code> on "
                  "<code>public static partial class D3</code>."),
    ("Exported values", "Constants such as <code>d3.schemeCategory10</code> become static properties: "
                        "<code>D3.SchemeCategory10</code>."),
    ("Types", "Objects returned by factories are PascalCase classes named after the D3 concept: "
              "<code>D3.ScaleLinear()</code> returns a <code>ScaleLinear</code>, <code>D3.Arc()</code> an "
              "<code>Arc&lt;T&gt;</code>. JS classes keep their names (<code>InternMap</code>, <code>Delaunay</code>, "
              "<code>ZoomTransform</code>); JS <code>Node</code> is <code>HierarchyNode&lt;T&gt;</code>."),
    ("Methods", "<code>camelCase</code> becomes <code>PascalCase</code>; parameter names stay as in JS."),
    ("Getters and setters", "Stay methods so chains port 1:1: <code>scale.domain()</code> → <code>Domain()</code>, "
                            "<code>scale.domain([0, 1])</code> → <code>Domain(value)</code>, which returns the "
                            "object for chaining."),
    ("Callable objects", "C# objects cannot be called, so calling a scale, generator or formatter is "
                         "<code>Invoke(…)</code>. Pure functions (such as interpolators) are delegates, e.g. "
                         "<code>Func&lt;double, double&gt;</code>."),
    ("Accessors", "<code>(d, i, data) =&gt; …</code> callbacks have overloads taking <code>Func&lt;T, TResult&gt;</code>, "
                  "<code>Func&lt;T, int, TResult&gt;</code> and, where D3 uses it, the three-argument form."),
    ("Values", "Numbers are <code>double</code>; JS <code>undefined</code>/<code>null</code> results are "
               "nullable (<code>double?</code>, <code>T?</code>); <code>NaN</code> stays <code>double.NaN</code>. "
               "Typed arrays map to C# arrays (<code>Float64Array</code> → <code>double[]</code>). Dates accept "
               "<code>DateTime</code>, <code>JsDate</code> and <code>double</code> (epoch ms)."),
    ("Drawing context", "The JS canvas context is the interface <code>IPathContext</code>; <code>Path</code> "
                        "implements it, and so does the MAUI layer over <code>ICanvas</code>."),
]


def render_index(model, totals):
    body = ['<div class="wrap api api--index" data-api><article class="api-main">']
    body.append('<header class="api-head"><p class="eyebrow">API reference</p><h1>API</h1>'
                '<p class="lede">Every public type and member of the two assemblies, generated from the compiled '
                'libraries and their XML documentation. <code>D3</code> is the C# port of D3 7.9.2 '
                '(namespace <code>D3Net</code>); <code>D3.Maui</code> renders it with .NET MAUI '
                '(namespace <code>D3Net.Maui</code>).</p>'
                f'<p class="facts">{totals["types"]} types · {totals["members"]} members · '
                f'{totals["js"]} D3 exports mapped to their C# names</p></header>')
    body.append(search_box())
    body.append('<noscript><p class="note">Search needs JavaScript. Every page below can be read without it.</p></noscript>')

    def table(group, title, intro):
        items = []
        for p in model.pages.values():
            if p["group"] != group:
                continue
            nt, nm, _ = counts(p)
            items.append(f'<li><a href="{esc(p["key"])}.html"><code>{esc(p["title"])}</code></a>'
                         f'<span class="mod-count">{plural(nt, "type")} · {plural(nm, "member")}</span>'
                         + (f'<span class="mod-desc">{esc(p["desc"])}</span>' if p["desc"] else "") + "</li>")
        sid = "s-" + slug(title)
        return (f'<section class="api-sec" aria-labelledby="{sid}"><h2 id="{sid}">{esc(title)}</h2><p class="sec-desc">{intro}</p>'
                '<ul class="modlist">' + "".join(items) + "</ul></section>")

    body.append(table("d3", "D3 modules", "One page per D3 module, grouped the way D3’s own documentation is. "
                      "Each <code>D3.X</code> member links to the D3 documentation of the JavaScript function it ports. "
                      "Module descriptions are from D3’s API index."))
    body.append(table("support", "Support", "Code the modules share: the element tree that replaces the browser DOM, "
                      "JS-semantics types, and the packages D3 depends on."))
    body.append(table("maui", "D3.Maui", "The .NET MAUI layer, one page per source folder."))
    rules = "".join(f"<tr><th scope=\"row\">{esc(a)}</th><td>{b}</td></tr>" for a, b in NAMING_RULES)
    body.append('<section class="api-sec" aria-labelledby="s-naming"><h2 id="s-naming">From JavaScript to C#</h2>'
                '<p class="sec-desc">The naming rules the port follows. Search accepts JavaScript names too: '
                '<code>scaleLinear</code> finds <code>D3.ScaleLinear</code>.</p>'
                f'<div class="table-wrap"><table class="rules"><tbody>{rules}</tbody></table></div></section>')
    body.append('<section class="api-sec" aria-labelledby="s-links"><h2 id="s-links">Anchors</h2><p class="sec-desc">'
                'Links are stable: <code>scale.html#ScaleLinear</code> is the function <code>D3.ScaleLinear</code> '
                '(all overloads), <code>scale.html#ScaleLinear-type</code> the type it returns where the two share '
                'a name, and <code>&lt;Type&gt;.&lt;Member&gt;</code> a member of a type, e.g. '
                '<code>scale.html#ScaleLinear.Domain</code>. The full list is <a href="index.json">index.json</a>.</p></section>')
    body.append("</article></div>")
    return "".join(body)


def build_entries(model):
    entries = []

    def first_summary(ms):
        for m in ms:
            s = summary_of(m)
            if s:
                return s
        return ""

    def cut(s, n=220):
        return s if len(s) <= n else s[: n - 1].rstrip() + "…"

    for p in model.pages.values():
        for g in p["funcs"]:
            m0 = g["members"][0]
            entries.append(dict(name="D3." + g["name"], kind=m0["kind"], module=p["key"],
                                url=f"api/{p['key']}.html#{g['anchor']}", signature=sig_text(m0["signature"]),
                                summary=cut(first_summary(g["members"])), js=("d3." + g["js"]) if g["js"] else None,
                                overloads=len(g["members"])))
        for t in p["types"]:
            entries.append(dict(name=t["name"], kind=t["kind"], module=p["key"], url=f"api/{p['key']}.html#{t['_anchor']}",
                                signature=sig_text(t["signature"]), summary=cut(summary_of(t) or ""),
                                js=("d3." + t["_js"]) if t.get("_js") else None, overloads=1))
            for g in t.get("_groups", []):
                m0 = g["members"][0]
                entries.append(dict(name=f"{short_type_name(t['name'])}.{g['key']}", kind=m0["kind"], module=p["key"],
                                    url=f"api/{p['key']}.html#{g['anchor']}", signature=sig_text(m0["signature"]),
                                    summary=cut(first_summary(g["members"])), js=None, overloads=len(g["members"])))
    return entries


# ------------------------------------------------------------------------------------------------ main

def write_page(file, title, desc, body, extra_head, extra_scripts):
    if shell is not None:
        return shell.page(file, title, desc, body, current="api", extra_head=extra_head, extra_scripts=extra_scripts)
    raise SystemExit("tools/site/shell.py is missing")


def refresh():
    """Rebuild D3.dll / D3.Maui.dll with XML docs into .work/site-api, run ApiDump, write tools/site/api/api.json."""
    art = os.path.join(WORK, "artifacts")
    run(["dotnet", "build", "src/D3.Maui/D3.Maui.csproj", "-c", "Release", "-p:D3MauiHeadless=true",
         "-p:GenerateDocumentationFile=true", "--artifacts-path", art])
    run(["dotnet", "build", "tools/site/api/ApiDump/ApiDump.csproj", "-c", "Release"])
    raw = os.path.join(WORK, "api.raw.json")
    run(["dotnet", os.path.join(WORK, "apidump", "bin", "ApiDump", "release", "ApiDump.dll"),
         "--root", ROOT, "--bin", os.path.join(art, "bin", "D3.Maui", "release_net10.0"),
         "--assets", os.path.join(art, "obj", "D3.Maui", "project.assets.json"),
         "--usings", os.path.join(art, "obj", "D3", "release", "D3.GlobalUsings.g.cs"),
         "--maui-usings", os.path.join(art, "obj", "D3.Maui", "release_net10.0", "D3.Maui.GlobalUsings.g.cs"),
         "--out", raw])
    data = json.load(open(raw, encoding="utf-8"))
    with open(DUMP, "w", encoding="utf-8") as f:
        json.dump(data, f, ensure_ascii=False, separators=(",", ":"))
        f.write("\n")
    print("wrote", os.path.relpath(DUMP, ROOT))


def run(cmd):
    print("$", " ".join(os.path.relpath(c, ROOT) if c.startswith(ROOT) else c for c in cmd))
    subprocess.run(cmd, cwd=ROOT, check=True)


def main(argv=()):
    """Regenerate site/api/. argv: "--refresh" and/or "--check" (build.py calls main() with none)."""
    if "--refresh" in argv:
        refresh()
    dump = json.load(open(DUMP, encoding="utf-8"))
    d3docs = json.load(open(D3DOCS, encoding="utf-8"))
    model = Model(dump, d3docs)
    os.makedirs(API_DIR, exist_ok=True)
    head = '<link rel="stylesheet" href="../css/api.css">'
    scripts = '<script src="../js/api.js" defer></script>'

    tot_types = tot_members = 0
    for p in model.pages.values():
        body, nt, nm = render_module(model, p)
        tot_types += nt
        tot_members += nm
        kind = {"d3": "D3 module", "support": "support module", "maui": "MAUI layer"}[p["group"]]
        desc = f"API reference for {p['title']} ({kind}) in D3-MAUI: {nt} types, {nm} members."
        write_page(f"api/{p['key']}.html", f"{p['title']} API · D3-MAUI", desc, body, head, scripts)

    entries = build_entries(model)
    js_count = sum(1 for p in model.pages.values() for g in p["funcs"] if g["js"])
    js_types = sum(1 for t in model.types if t.get("_js"))
    totals = dict(types=tot_types, members=tot_members, js=js_count + len({t["_js"] for t in model.types if t.get("_js")}))
    write_page("api/index.html", "API reference · D3-MAUI",
               f"Complete API reference for D3-MAUI: {tot_types} types and {tot_members} members of the C# D3 port "
               "and its .NET MAUI layer, searchable by C# or JavaScript name.",
               render_index(model, totals), head, scripts)
    with open(os.path.join(API_DIR, "index.json"), "w", encoding="utf-8") as f:
        json.dump(entries, f, ensure_ascii=False, separators=(",", ":"))
        f.write("\n")

    dump_types = len(dump["types"])
    dump_members = sum(len(t["members"]) for t in dump["types"])
    undocumented = [(t, m) for t in dump["types"] for m in t["members"] if not summary_of(m)]
    undocumented_types = [t for t in dump["types"] if not summary_of(t)]
    st = dump["stats"]
    print(f"api: dump types={dump_types} members={dump_members} | rendered types={tot_types} members={tot_members} | "
          f"pages={len(model.pages) + 1} anchors={len(entries)}")
    print(f"api: independent counts: source-compilation public symbols={st['sourcePublicSymbols']} "
          f"(incl. {st['skippedImplicit']} compiler-generated), syntax public declarations={st['syntaxPublicDeclarations']}, "
          f"in source not in dump={len(st['inSourceNotInDump'])}, in dump not in source={len(st['inDumpNotInSource'])}")
    print(f"api: JS names: {js_count} D3.X entries + {js_types} types ({len(model.exports)} d3 exports)")
    print(f"api: members without a <summary>: {len(undocumented)} of {dump_members}; types without: {len(undocumented_types)}")
    implicit = sum(1 for t in dump["types"] for m in t["members"] if m.get("implicit"))
    print(f"api: syntax count {st['syntaxPublicDeclarations']} = dump types {dump_types} + dump members {dump_members} "
          f"- {implicit} implicit default constructors: "
          f"{'OK' if st['syntaxPublicDeclarations'] == dump_types + dump_members - implicit else 'MISMATCH'}")
    if dump_types != tot_types or dump_members != tot_members:
        raise SystemExit("api: rendered counts differ from the dump")
    if "--check" in argv:
        sys.dont_write_bytecode = True
        sys.path.insert(0, os.path.join(HERE, "api"))
        import api_check  # noqa: E402
        api_check.check(model, entries)
    return model


if __name__ == "__main__":
    main(sys.argv[1:])
