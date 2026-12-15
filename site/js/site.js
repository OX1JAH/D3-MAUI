// No dependencies. Theme picker, tabs, copy buttons, chart gallery.
const KEY = "d3maui.theme";
const root = document.documentElement;
const BASE = root.dataset.base || "";
const DARK = ["midnight", "neutral-dark", "extremo-dark"];

const setTheme = (id) => {
  root.dataset.theme = id;
  try { localStorage.setItem(KEY, id); } catch (e) { /* storage unavailable */ }
  document.querySelectorAll("[data-theme-btn]").forEach((b) =>
    b.setAttribute("aria-pressed", String(b.dataset.themeBtn === id)));
  const dark = DARK.includes(id);
  document.querySelectorAll("[data-mark]").forEach((m) => { m.src = BASE + "assets/mark-" + (dark ? "dark" : "light") + ".svg"; });
  document.querySelectorAll("[data-light][data-dark]").forEach((el) => {
    const want = el.dataset[dark ? "dark" : "light"];
    const attr = el.tagName === "SOURCE" ? "srcset" : "src";
    if (el.getAttribute(attr) !== want) el.setAttribute(attr, want);
  });
  document.dispatchEvent(new CustomEvent("themechange", { detail: { dark } }));
};

document.querySelectorAll("[data-theme-btn]").forEach((b) =>
  b.addEventListener("click", () => setTheme(b.dataset.themeBtn)));

// Tabs (arrow keys, roving tabindex)
document.querySelectorAll("[data-tabs]").forEach((box) => {
  const tabs = [...box.querySelectorAll('[role="tab"]')];
  const select = (t) => {
    tabs.forEach((x) => {
      const on = x === t;
      x.setAttribute("aria-selected", String(on));
      x.tabIndex = on ? 0 : -1;
      box.querySelector("#" + x.getAttribute("aria-controls")).hidden = !on;
    });
  };
  tabs.forEach((t, i) => {
    t.addEventListener("click", () => select(t));
    t.addEventListener("keydown", (e) => {
      const n = { ArrowRight: i + 1, ArrowLeft: i - 1, Home: 0, End: tabs.length - 1 }[e.key];
      if (n === undefined) return;
      e.preventDefault();
      const next = tabs[(n + tabs.length) % tabs.length];
      next.focus();
      select(next);
    });
  });
});

// Copy buttons
document.querySelectorAll(".copy").forEach((btn) => {
  btn.addEventListener("click", async () => {
    const text = btn.parentElement.querySelector("pre").innerText;
    try {
      await navigator.clipboard.writeText(text);
      btn.textContent = "Copied";
    } catch (e) {
      btn.textContent = "Press Ctrl+C";
    }
    setTimeout(() => { btn.textContent = "Copy"; }, 1600);
  });
});

// Chart gallery: group filter, search, light/dark, desktop/phone, tooltip on/off.
const gallery = document.querySelector("[data-gallery]");
if (gallery) {
  const figs = [...gallery.querySelectorAll("figure")];
  const count = document.querySelector("[data-count]");
  const state = { group: "all", variant: DARK.includes(root.dataset.theme) ? "dark" : "light", size: "900x520", hover: "hover" };
  let query = "";
  const press = (attr, value) => document.querySelectorAll("[" + attr + "]").forEach((x) =>
    x.setAttribute("aria-pressed", String(x.getAttribute(attr) === value)));
  const apply = () => {
    let n = 0;
    gallery.dataset.variant = state.variant;
    gallery.dataset.size = state.size;
    figs.forEach((f) => {
      const ok = (state.group === "all" || f.dataset.group === state.group) &&
        (f.dataset.name + " " + f.dataset.id).toLowerCase().includes(query);
      f.hidden = !ok;
      if (ok) n += 1;
      const img = f.querySelector("img");
      const want = BASE + "assets/charts/" + f.dataset.id + "-" + state.size + "-" + state.variant + "-" + state.hover + ".png";
      if (img.getAttribute("src") !== want) img.src = want;
    });
    count.textContent = n + (n === 1 ? " chart" : " charts");
    press("data-group-btn", state.group);
    press("data-variant-btn", state.variant);
    press("data-size-btn", state.size);
    press("data-hover-btn", state.hover);
  };
  [["data-group-btn", "group"], ["data-variant-btn", "variant"], ["data-size-btn", "size"], ["data-hover-btn", "hover"]].forEach(([attr, key]) =>
    document.querySelectorAll("[" + attr + "]").forEach((b) => b.addEventListener("click", () => {
      state[key] = b.getAttribute(attr);
      apply();
    })));
  document.addEventListener("themechange", (e) => { state.variant = e.detail.dark ? "dark" : "light"; apply(); });
  document.querySelector("[data-search]").addEventListener("input", (e) => { query = e.target.value.trim().toLowerCase(); apply(); });
  apply();
}

// Guides menu: a disclosure on phones, always open on wider screens.
const docnav = document.querySelector("[data-docnav]");
if (docnav && window.matchMedia) {
  const mq = window.matchMedia("(max-width: 860px)");
  const sync = () => { docnav.open = !mq.matches; };
  sync();
  if (mq.addEventListener) mq.addEventListener("change", sync);
}

setTheme(root.dataset.theme || "paper");
