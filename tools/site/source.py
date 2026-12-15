"""Reading the repository for the website: code snippets, gallery sources, doc comments, the token catalogue,
and links into the API reference. No side effects on import."""
import json
import os
import re
import textwrap

from shell import ROOT, SITE, esc

SNIPPETS = os.path.join(ROOT, "tools", "site", "snippets")
GALLERY = os.path.join(ROOT, "samples", "D3.Gallery")
CHARTS_DIR = os.path.join(GALLERY, "Charts")
MAUI = os.path.join(ROOT, "src", "D3.Maui")
D3SRC = os.path.join(ROOT, "src", "D3")


def read(path):
    with open(path, encoding="utf-8") as f:
        return f.read()


# ---------------------------------------------------------------- snippets

_snip_cache = None
_MARK = re.compile(r"^\s*(?://|<!--)\s*\[(/?)snippet(?::([\w-]+))?\]\s*(?:-->)?\s*$")


def _scan_snippets():
    found = {}
    for dirpath, dirs, files in os.walk(SNIPPETS):
        dirs[:] = [d for d in dirs if d not in ("bin", "obj")]
        for fn in files:
            if not fn.endswith((".cs", ".xaml", ".csproj", ".js")):
                continue
            path = os.path.join(dirpath, fn)
            stack = []
            for line in read(path).split("\n"):
                m = _MARK.match(line)
                if m:
                    if m.group(1):
                        name, buf = stack.pop()
                        found[name] = (textwrap.dedent("\n".join(buf)).strip("\n"), os.path.relpath(path, ROOT))
                    else:
                        stack.append((m.group(2), []))
                    continue
                for _, buf in stack:
                    buf.append(line)
    return found


def snippet(name):
    """The text of [snippet:name] from the compiled check project in tools/site/snippets."""
    global _snip_cache
    if _snip_cache is None:
        _snip_cache = _scan_snippets()
    if name not in _snip_cache:
        raise KeyError("missing snippet " + name)
    return _snip_cache[name][0]


def gallery_file(rel):
    """A gallery source file, verbatim (path relative to samples/D3.Gallery)."""
    return read(os.path.join(GALLERY, rel)).rstrip("\n")


def excerpt(rel, start, end=None, before=0, after=0):
    """Verbatim lines of a repository file: from the first line containing `start` (minus `before` lines) through
    the first later line containing `end` (or the end of the brace block that starts there). Dedented."""
    lines = read(os.path.join(ROOT, rel)).split("\n")
    i = next(k for k, l in enumerate(lines) if start in l) - before
    if end is not None:
        j = next(k for k in range(i + before, len(lines)) if end in lines[k])
    else:
        depth, j, opened = 0, i + before, False
        for k in range(i + before, len(lines)):
            depth += lines[k].count("{") - lines[k].count("}")
            if "{" in lines[k]:
                opened = True
            if opened and depth <= 0:
                j = k
                break
            if not opened and lines[k].rstrip().endswith(";"):
                j = k
                break
    return textwrap.dedent("\n".join(lines[i:j + 1 + after])).strip("\n")


def class_summary(rel, cls):
    """The /// summary above `class cls` in a repository file, as HTML."""
    lines = read(os.path.join(ROOT, rel)).split("\n")
    i = next(k for k, l in enumerate(lines) if re.search(r"\bclass " + cls + r"\b", l))
    doc = []
    k = i - 1
    while k >= 0 and lines[k].strip().startswith("///"):
        doc.insert(0, lines[k].strip()[3:].strip())
        k -= 1
    return _clean_doc(" ".join(doc))


# ---------------------------------------------------------------- gallery catalogue

def catalog():
    """Entries of GalleryCatalog.All: id, title, group, description, class, data expression."""
    src = read(os.path.join(CHARTS_DIR, "GalleryCatalog.cs"))
    groups = dict(re.findall(r'public const string (\w+) = "([^"]+)";', src))
    out = []
    for m in re.finditer(r'new\("([\w-]+)", "([^"]+)", (\w+),\s*"((?:[^"\\]|\\.)*)",\s*\(\) => Showing\(new (\w+)\(\), (SampleData\.\w+(?:\([^)]*\))?)\)', src):
        cid, title, group, desc, cls, data = m.groups()
        out.append(dict(id=cid, title=title, group=groups.get(group, group), desc=desc, cls=cls, data=data))
    return out


def class_file(cls):
    """Path (relative to samples/D3.Gallery) of the file that declares the chart class."""
    for sub in ("Finance", "Demos"):
        d = os.path.join(CHARTS_DIR, sub)
        for fn in sorted(os.listdir(d)):
            if re.search(r"\bclass " + cls + r"\b", read(os.path.join(d, fn))):
                return f"Charts/{sub}/{fn}"
    raise KeyError(cls)


def host_of(cls):
    src = read(os.path.join(GALLERY, class_file(cls)))
    m = re.search(r"class " + cls + r"\s*:\s*(D3Chart|D3CanvasChart)<(.+)>\s*$", src, re.M)
    return m.group(1), m.group(2).strip()


def type_decl(name):
    """Declaration of a record/class in SampleData.cs, verbatim: the whole block when short, else its first line."""
    lines = read(os.path.join(CHARTS_DIR, "SampleData.cs")).split("\n")
    pat = re.compile(r"^public sealed (record|class) " + name + r"\b")
    i = next(k for k, l in enumerate(lines) if pat.match(l))
    # doc comment above
    s = i
    while s > 0 and lines[s - 1].lstrip().startswith("///"):
        s -= 1
    if lines[i].rstrip().endswith(";"):
        return "\n".join(lines[s:i + 1])
    j = i
    # multi-line positional record ending with ';'
    while not lines[j].rstrip().endswith((";", "{", ")")) and j < i + 5:
        j += 1
    if lines[j].rstrip().endswith(";"):
        return "\n".join(lines[s:j + 1])
    depth, k = 0, i
    for k in range(i, len(lines)):
        depth += lines[k].count("{") - lines[k].count("}")
        if depth == 0 and "{" in "".join(lines[i:k + 1]):
            break
    if k - i <= 10:
        return "\n".join(lines[s:k + 1])
    return "\n".join(lines[s:j + 1])


# ---------------------------------------------------------------- doc comments

def _clean_doc(s):
    s = re.sub(r'<see cref="(?:[\w.]+\.)?([\w]+)(?:\{[^}]*\})?(?:\([^)]*\))?"\s*/>', r"<code>\1</code>", s)
    s = re.sub(r'<paramref name="(\w+)"\s*/>', r"<code>\1</code>", s)
    s = re.sub(r"</?(summary|para|remarks)>", "", s)
    s = re.sub(r"<c>(.*?)</c>", lambda m: "<code>" + m.group(1) + "</code>", s)
    s = re.sub(r"\s+", " ", s).strip()
    return s


def members(rel, kinds=("property",)):
    """(name, type, summary-html) of the public instance properties of a C# file, from their /// summaries.
    <inheritdoc cref="XProperty"/> is resolved to the summary of that BindableProperty field in the same file."""
    lines = read(os.path.join(ROOT, rel)).split("\n")
    fields, props, doc = {}, [], []
    for line in lines:
        t = line.strip()
        if t.startswith("///"):
            doc.append(t[3:].strip())
            continue
        f = re.match(r"public static readonly BindableProperty (\w+) =", t)
        if f and doc:
            fields[f.group(1)] = " ".join(doc)
        m = re.match(r"public (?!static|sealed|abstract|enum|class|record|interface|struct)(?:virtual |override )?([\w<>?,.\[\]() ]+?) (\w+) \{ get", t)
        if m and doc:
            props.append((m.group(2), m.group(1), " ".join(doc)))
        doc = []
    out = []
    for name, typ, d in props:
        inh = re.search(r'<inheritdoc cref="(\w+)"\s*/>', d)
        if inh:
            d = fields.get(inh.group(1), "")
        if d:
            out.append((name, typ, _clean_doc(d)))
    return out


def enum_values(rel, name):
    src = read(os.path.join(ROOT, rel))
    m = re.search(r"public enum " + name + r"\s*\{(.*?)\}", src, re.S)
    body = re.sub(r"///.*", "", m.group(1))
    return [v.strip().split("=")[0].strip() for v in body.split(",") if v.strip()]


# ---------------------------------------------------------------- tokens

def token_rows():
    """The token table, from ChartTokens.Catalog (src/D3.Maui/Charts/ChartTokens.Catalog.cs)."""
    src = read(os.path.join(MAUI, "Charts", "ChartTokens.Catalog.cs")) + read(os.path.join(MAUI, "Charts", "ChartTokens.cs"))
    consts = dict(re.findall(r'public const string (\w+) = "([^"]+)";', src))
    builtin = {}
    for key, light, dark in re.findall(r'\[(\w+|"[\w-]+")\] = \("([^"]*)", "([^"]*)"\)', src):
        builtin[consts.get(key, key.strip('"'))] = (light, dark)
    body = src[src.index("Catalog { get; } ="):]
    body = body[: body.index("];")]
    rows = []
    for m in re.finditer(r'(new|Fixed)\((\w+|"[\w-]+"), "((?:[^"\\]|\\.)*)"(?:, "((?:[^"\\]|\\.)*)")?\)', body):
        kind, key, desc, default = m.groups()
        name = consts.get(key, key.strip('"'))
        if kind == "Fixed":
            l, d = builtin[name]
            default = l if l == d else f"{l} / {d}"
        rows.append((name, desc, default))
    return rows


# ---------------------------------------------------------------- API links

def _kebab(name):
    return re.sub(r"(?<=[a-z0-9])(?=[A-Z])", "-", name).lower()


_d3_index = None
_maui_index = None


def d3_member_modules():
    """Static D3 member name -> module (kebab case, as in D3), scanned from src/D3/<Module>/."""
    global _d3_index
    if _d3_index is None:
        _d3_index = {}
        for mod in sorted(os.listdir(D3SRC)):
            d = os.path.join(D3SRC, mod)
            if not os.path.isdir(d) or mod in ("bin", "obj", "Core", "Dom"):
                continue
            for dirpath, _, files in os.walk(d):
                for fn in files:
                    text = read(os.path.join(dirpath, fn)) if fn.endswith(".cs") else ""
                    if "partial class D3" in text:
                        for name in re.findall(r"public static (?:partial )?(?:[\w<>?,.\[\]() ]+?) (\w+)\s*(?:<[^>]*>)?\s*(?:\(|=>|\{)", text):
                            _d3_index.setdefault(name, []).append(_kebab(mod))
        for name, mods in list(_d3_index.items()):
            low = name.lower()
            best = [m for m in mods if low.startswith(m.replace("-", "")) or m.replace("-", "").startswith(low)]
            _d3_index[name] = (best or mods)[0]
    return _d3_index


def maui_type_areas():
    """MAUI-layer public type -> area page (maui-<folder>)."""
    global _maui_index
    if _maui_index is None:
        _maui_index = {}
        for folder in sorted(os.listdir(MAUI)):
            d = os.path.join(MAUI, folder)
            if not os.path.isdir(d) or folder in ("bin", "obj"):
                continue
            for fn in os.listdir(d):
                if fn.endswith(".cs"):
                    for name in re.findall(r"public (?:static |sealed |abstract |partial )*(?:class|record|enum|struct|interface) (\w+)", read(os.path.join(d, fn))):
                        _maui_index.setdefault(name, "maui-" + folder.lower())
    return _maui_index


class ApiLinks:
    """Links into site/api/. Uses site/api/index.json (written by the API generator) to check anchors; a name with
    no anchor there is printed as plain code, never as a dead link."""

    def __init__(self):
        self.anchors = None
        self.pending = 0
        self.linked = 0
        self.load()

    def load(self):
        path = os.path.join(SITE, "api", "index.json")
        self.anchors = None
        if os.path.exists(path):
            try:
                data = json.loads(read(path))
            except ValueError:
                return
            found = set()
            self._walk(data, found, None)
            self.anchors = found

    def _walk(self, node, found, page):
        if isinstance(node, str):
            m = re.match(r"^(?:api/)?([\w.-]+\.html)(#.+)?$", node)
            if m:
                found.add(m.group(1) + (m.group(2) or ""))
            return
        if isinstance(node, dict):
            p = None
            for k in ("page", "file", "href", "url", "path"):
                v = node.get(k)
                if isinstance(v, str) and ".html" in v:
                    p = re.sub(r"^.*?(?:api/)?([\w.-]+\.html).*$", r"\1", v)
                    if "#" in v:
                        found.add(p + "#" + v.split("#", 1)[1])
                    found.add(p)
            p = p or page
            for k in ("anchor", "id"):
                v = node.get(k)
                if isinstance(v, str) and p:
                    found.add(p + "#" + v.lstrip("#"))
            for k, v in node.items():
                if isinstance(k, str) and k.endswith(".html"):
                    found.add(k)
                    if isinstance(v, list):
                        for a in v:
                            if isinstance(a, str):
                                found.add(k + "#" + a.lstrip("#"))
                    self._walk(v, found, k)
                else:
                    self._walk(v, found, p)
            return
        if isinstance(node, list):
            for v in node:
                self._walk(v, found, page)

    def href(self, target):
        """target 'scale.html#ScaleLinear' -> True when it exists in the index."""
        return self.anchors is not None and target in self.anchors

    def link(self, prefix, target, text):
        if self.href(target):
            self.linked += 1
            return f'<a href="{prefix}api/{target}"><code>{esc(text)}</code></a>'
        self.pending += 1
        return f"<code>{esc(text)}</code>"

    def d3(self, prefix, name, text=None):
        mod = d3_member_modules().get(name)
        text = text or "D3." + name
        if not mod:
            self.pending += 1
            return f"<code>{esc(text)}</code>"
        return self.link(prefix, f"{mod}.html#{name}", text)

    def maui(self, prefix, name, member=None, text=None):
        area = maui_type_areas().get(name)
        text = text or (name + ("." + member if member else ""))
        if not area:
            self.pending += 1
            return f"<code>{esc(text)}</code>"
        return self.link(prefix, f"{area}.html#{name}" + ("." + member if member else ""), text)
