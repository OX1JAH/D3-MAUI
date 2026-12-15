# Website (GitHub Pages)

Static site, no build step. Pages serves this folder as-is through `.github/workflows/pages.yml`.

| Path | What |
|---|---|
| `index.html`, `charts.html`, `docs.html`, `404.html` | Pages. All links are relative, so the site works under any repository path |
| `css/tokens.css` | Theme variables (six themes, `--se-*`) |
| `css/base.css` | Shared site styles |
| `css/site.css` | Additions for this site, including the phone layout |
| `js/site.js` | Theme picker, tabs, copy buttons, chart gallery. No dependencies |
| `assets/charts/` | Chart images drawn by the gallery app on the Apple canvas: `{id}-{900x520 or 390x300}-{light or dark}-{plain or hover}.png` |
| `assets/fonts/` | IBM Plex (SIL OFL 1.1, licence files included) |

Enable Pages once: **Settings → Pages → Build and deployment → Source: GitHub Actions**.

Edit the HTML directly.
