// API reference: search across the whole reference (reads api/index.json) and the "on this page" index.
// No dependencies. Pages are fully readable without this script; only search needs it.
(() => {
  const root = document.documentElement;
  const BASE = root.dataset.base || "";
  const wide = window.matchMedia("(min-width: 961px)");

  // "On this page" is open on wide screens, collapsed on phones.
  const toc = document.querySelector("[data-toc]");
  if (toc) {
    const sync = () => { toc.open = wide.matches; };
    sync();
    wide.addEventListener("change", sync);
  }

  const box = document.querySelector("[data-api-search]");
  if (!box) return;
  box.hidden = false;
  const input = box.querySelector("input");
  const list = box.querySelector("[role=listbox]");
  const status = box.querySelector("[role=status]");
  const MAX = 40;
  let data = null;
  let loading = null;
  let results = [];
  let active = -1;

  const load = () => {
    if (!loading) {
      loading = fetch(BASE + "api/index.json")
        .then((r) => r.json())
        .then((rows) => {
          data = rows.map((e) => {
            const name = e.name.toLowerCase();
            const short = name.slice(name.lastIndexOf(".") + 1).replace(/<.*$/, "");
            const js = (e.js || "").toLowerCase();
            const jsShort = js.replace(/^d3\./, "");
            return { e, name, short, js, jsShort, hay: name + " " + js + " " + e.module + " " + e.kind };
          });
        })
        .catch(() => { status.textContent = "Search index could not be loaded."; });
    }
    return loading;
  };

  const TYPE_KINDS = new Set(["class", "struct", "record", "record struct", "interface", "enum", "delegate"]);
  const score = (d, q, terms) => {
    let s = 0;
    if (d.short === q || d.jsShort === q || d.name === q || d.js === q) s = 100;
    else if (d.short.startsWith(q) || d.jsShort.startsWith(q)) s = 80 - Math.min(20, d.short.length - q.length) * 0.5;
    else if (d.name.startsWith(q) || d.name.startsWith("d3." + q)) s = 70;
    else {
      const i = d.hay.indexOf(q);
      if (i >= 0) s = 45 - Math.min(20, i) * 0.2;
      else if (terms.length > 1 && terms.every((t) => d.hay.includes(t))) s = 30;
      else return 0;
    }
    if (d.name.startsWith("d3.") || TYPE_KINDS.has(d.e.kind)) s += 6;
    return s;
  };

  const esc = (s) => String(s).replace(/[&<>"]/g, (c) => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;" }[c]));

  const render = () => {
    list.innerHTML = results.map((d, i) => {
      const e = d.e;
      const meta = [e.kind, e.module + ".html"].concat(e.js ? [e.js] : []).concat(e.overloads > 1 ? [e.overloads + " overloads"] : []);
      return '<li role="option" id="api-opt-' + i + '" aria-selected="' + (i === active) + '">' +
        '<a href="' + esc(BASE + e.url) + '" tabindex="-1"><span class="r-name">' + esc(e.name) + '</span>' +
        '<span class="r-meta">' + esc(meta.join(" · ")) + "</span>" +
        (e.summary ? '<span class="r-sum">' + esc(e.summary) + "</span>" : "") + "</a></li>";
    }).join("");
    const open = results.length > 0;
    list.hidden = !open;
    input.setAttribute("aria-expanded", String(open));
    if (active >= 0) {
      input.setAttribute("aria-activedescendant", "api-opt-" + active);
      const el = document.getElementById("api-opt-" + active);
      if (el) el.scrollIntoView({ block: "nearest" });
    } else input.removeAttribute("aria-activedescendant");
  };

  const search = () => {
    const q = input.value.trim().toLowerCase().replace(/\(\)$/, "");
    active = -1;
    if (!q) { results = []; status.textContent = ""; render(); return; }
    if (!data) { status.textContent = "Loading…"; load().then(search); return; }
    const terms = q.split(/\s+/);
    const qq = terms.join(" ");
    const hits = [];
    for (const d of data) {
      const s = score(d, qq, terms);
      if (s > 0) hits.push([s, d]);
    }
    hits.sort((a, b) => b[0] - a[0] || a[1].name.length - b[1].name.length || (a[1].name < b[1].name ? -1 : 1));
    results = hits.slice(0, MAX).map((h) => h[1]);
    status.textContent = hits.length === 0 ? "No matches." :
      (hits.length > MAX ? "Showing " + MAX + " of " + hits.length + " matches." : hits.length + (hits.length === 1 ? " match." : " matches."));
    render();
  };

  const go = (i) => {
    const d = results[i];
    if (!d) return;
    window.location.href = BASE + d.e.url;
    list.hidden = true;
    input.setAttribute("aria-expanded", "false");
  };

  input.addEventListener("focus", load, { once: true });
  input.addEventListener("input", search);
  input.addEventListener("keydown", (ev) => {
    if (ev.key === "ArrowDown" || ev.key === "ArrowUp") {
      if (!results.length) return;
      ev.preventDefault();
      const n = results.length;
      active = ev.key === "ArrowDown" ? (active + 1) % n : (active <= 0 ? n - 1 : active - 1);
      render();
    } else if (ev.key === "Enter") {
      if (!results.length) return;
      ev.preventDefault();
      go(active >= 0 ? active : 0);
    } else if (ev.key === "Escape") {
      if (!list.hidden) { list.hidden = true; input.setAttribute("aria-expanded", "false"); }
      else { input.value = ""; search(); input.blur(); }
    }
  });
  list.addEventListener("mousedown", (ev) => ev.preventDefault()); // keep focus in the input
  list.addEventListener("click", (ev) => {
    const li = ev.target.closest("li[role=option]");
    if (!li) return;
    ev.preventDefault();
    go(Number(li.id.replace("api-opt-", "")));
  });
  input.addEventListener("blur", () => { setTimeout(() => { list.hidden = true; input.setAttribute("aria-expanded", "false"); }, 120); });
  input.addEventListener("focus", () => { if (results.length) { list.hidden = false; input.setAttribute("aria-expanded", "true"); } });

  document.addEventListener("keydown", (ev) => {
    if (ev.key !== "/" || ev.ctrlKey || ev.metaKey || ev.altKey) return;
    const t = ev.target;
    if (t && (t.isContentEditable || /^(INPUT|TEXTAREA|SELECT)$/.test(t.tagName))) return;
    ev.preventDefault();
    input.focus();
    input.select();
  });
})();
