# Changelog

Every commit is a new version (see `tools/version/README.md`). The pre-commit hook adds an empty dated
heading for each new version; fill it in with what changed.

## 1.00 — 2026-12-14

Initial release.

- Full C# port of D3 7.9.2 for .NET 10 (`src/D3`): every D3 module behind the static `D3` entry point, with the
  upstream test suites ported (`tests/D3.Tests`).
- .NET MAUI layer (`src/D3.Maui`): renders D3 output natively with Microsoft.Maui.Graphics, MAUI input as DOM
  events, chart hosts, axes, tooltips, labels and token-based theming (`tests/D3.Maui.Tests`).
- Gallery app (`samples/D3.Gallery`): Mac Catalyst / iOS app with finance-style charts and core D3 demos.
- Website (`site/`): project site with chart gallery and documentation.
