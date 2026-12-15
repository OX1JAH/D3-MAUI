# Website (GitHub Pages)

Static site. Pages serves this folder as-is through `.github/workflows/pages.yml`; nothing is built on GitHub.

The HTML is generated: do not edit it by hand. Run `python3 tools/site/build.py` from the repository root
(`--cards` also redraws the social cards). It writes the pages, the API reference (`api/`, by
`tools/site/api_gen.py`), `sitemap.xml` and `robots.txt`, then checks every internal link and anchor.

| Path | What |
|---|---|
| `index.html`, `charts.html`, `404.html` | Home, chart gallery, not-found page (`docs.html` forwards to the guides) |
| `guides/` | Getting started, chart hosts, topic guides; `guides/charts/` has one cookbook page per gallery chart |
| `api/` | API reference |
| `css/tokens.css`, `css/base.css` | Theme variables and shared styles from the design system (not edited here) |
| `css/site.css` | Additions for this site, including the phone layout and the guides layout |
| `js/site.js` | Theme picker, tabs, copy buttons, chart gallery, guides menu. No dependencies |
| `assets/charts/` | Chart images drawn by the gallery app on the Apple canvas: `{id}-{900x520 or 390x300}-{light or dark}-{plain or hover}.png` |
| `assets/theme/` | The gallery's sample custom theme, light and dark |
| `assets/social/` | 1200×630 social cards (`tools/site/cards.swift`) |
| `assets/icons/` | PNG favicon and Apple touch icon |
| `assets/fonts/` | IBM Plex (SIL OFL 1.1, licence files included) |

Code samples on the pages come only from files that compile: the gallery sources, `src/`, or the check project in
`.work/site-snippets/` (build it with `dotnet build .work/site-snippets/SiteSnippets.csproj -p:D3MauiHeadless=true`).

Enable Pages once: **Settings → Pages → Build and deployment → Source: GitHub Actions**.
