# Project versioning

The project version lives in `VERSION` at the repo root, with two decimals. The first commit is `1.00`, and
every commit adds 0.01: `1.01`, `1.02` … `1.99`, then `2.00`. This is the project's version only; it is not
wired into the .NET build or the assemblies.

## One-time setup (per clone)

```sh
git config core.hooksPath .githooks
```

After that, `.githooks/pre-commit` runs `tools/version/bump.py` on every commit. It:

1. increments `VERSION`;
2. adds an empty dated heading for the new version at the top of `CHANGELOG.md` (fill it in, or leave it);
3. runs `tools/version/stamp.py`, which writes the version wherever a marker exists:
   - `README.md`: between `<!--version-->` and `<!--/version-->`
   - `site/**/*.html`: inside `<span data-version>…</span>`
   - `site/api/index.json`: the top-level `"version"` key, if there is one
4. stages those edits so they are part of the same commit. Only the staged copy of a file gets the version
   edit; unstaged changes you have in the same file stay unstaged.

Needs Python 3 (standard library only). Without it the hook prints a warning and the commit goes through
unbumped.

## When it does not bump

- `SKIP_VERSION_BUMP=1 git commit …`
- `git commit --amend` (the commit already has its version)
- during a merge, rebase, cherry-pick or revert
- when you stage a hand-edited `VERSION` (for example a jump to `2.00`): that value is used as-is and the
  markers are stamped to it

## By hand

```sh
python3 tools/version/stamp.py              # re-stamp markers from VERSION
python3 tools/version/bump.py --dry-run     # show what the next bump would do
python3 tools/version/bump.py --no-git      # bump the files without touching git's index
```
