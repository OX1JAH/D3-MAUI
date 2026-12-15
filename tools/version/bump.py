#!/usr/bin/env python3
"""Bump the project version by 0.01 for the commit being made (called by .githooks/pre-commit).

1.00 -> 1.01 -> ... -> 1.99 -> 2.00.

Steps: increment VERSION, prepend an empty dated heading to CHANGELOG.md, run the stamper
(README.md / site markers), and put exactly those edits into the commit.

Staging is precise: for each file it changes, the bump is applied to the STAGED copy of that file
(git hash-object + update-index), so unstaged edits you have in README.md or the site are never
swept into the commit. Files that are not staged/tracked are only edited in the working tree
(except VERSION and CHANGELOG.md, which are always staged).

Skips (exit 0, nothing changed) when:
  - SKIP_VERSION_BUMP=1
  - a merge, rebase, cherry-pick or revert is in progress
  - VERSION is already staged with a value different from HEAD (a manual version choice;
    the markers are still stamped to that value)

Usage: bump.py [--root DIR] [--no-git] [--git-dir DIR] [--dry-run]
  --no-git   edit files under --root only; never call git (for tests)
  --git-dir  with --no-git: check this directory for merge/rebase state (for tests)
Python 3 standard library only.
"""
import argparse
import datetime
import os
import re
import subprocess
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import stamp  # noqa: E402

STATE_MARKERS = (
    ("rebase-merge", "rebase"),
    ("rebase-apply", "rebase/am"),
    ("MERGE_HEAD", "merge"),
    ("CHERRY_PICK_HEAD", "cherry-pick"),
    ("REVERT_HEAD", "revert"),
)


def log(msg):
    print("version: " + msg)


def increment(version):
    m = stamp.VERSION_RE.match(version.strip())
    if not m:
        raise ValueError("VERSION must look like 1.00 (got %r)" % version)
    major, minor = int(m.group(1)), int(m.group(2)) + 1
    if minor == 100:
        major, minor = major + 1, 0
    return "%d.%02d" % (major, minor)


def busy_state(git_dir):
    """Name of an in-progress merge/rebase/cherry-pick/revert, or None."""
    for name, what in STATE_MARKERS:
        if os.path.exists(os.path.join(git_dir, name)):
            return what
    return None


def changelog_add(text, version, today):
    """Insert '## <version> — <date>' above the first version heading (idempotent)."""
    if re.search(r"^## %s\b" % re.escape(version), text, re.M):
        return text
    nl = "\r\n" if "\r\n" in text else "\n"
    heading = "## %s — %s%s%s" % (version, today, nl, nl)
    m = re.search(r"^## ", text, re.M)
    if m:
        return text[:m.start()] + heading + text[m.start():]
    if not text:
        return "# Changelog" + nl + nl + heading
    if not text.endswith(nl):
        text += nl
    return text + nl + heading


# ---------------------------------------------------------------- git helpers (hook mode only)

def git(root, *args, data=None):
    r = subprocess.run(("git",) + args, cwd=root, input=data, stdout=subprocess.PIPE,
                       stderr=subprocess.PIPE, check=False)
    if r.returncode != 0:
        raise RuntimeError("git %s failed: %s" % (" ".join(args), r.stderr.decode("utf-8", "replace").strip()))
    return r.stdout


def git_ok(root, *args):
    return subprocess.run(("git",) + args, cwd=root, stdout=subprocess.PIPE,
                          stderr=subprocess.PIPE, check=False).returncode == 0


def index_entry(root, rel):
    """(mode, sha) of the staged file, or None."""
    out = git(root, "ls-files", "-s", "--", rel).decode("utf-8")
    line = out.splitlines()[0] if out else ""
    if not line:
        return None
    meta = line.split("\t", 1)[0].split()
    return meta[0], meta[1]


def staged_text(root, rel):
    e = index_entry(root, rel)
    if e is None:
        return None
    return git(root, "cat-file", "blob", e[1]).decode("utf-8")


def head_text(root, rel):
    if not git_ok(root, "rev-parse", "--verify", "-q", "HEAD:" + rel):
        return None
    return git(root, "cat-file", "blob", "HEAD:" + rel).decode("utf-8")


def stage_text(root, rel, text, mode=None):
    sha = git(root, "hash-object", "-w", "--stdin", data=text.encode("utf-8")).decode().strip()
    if mode is None:
        e = index_entry(root, rel)
        mode = e[0] if e else "100644"
    git(root, "update-index", "--add", "--cacheinfo", "%s,%s,%s" % (mode, sha, rel))


# ---------------------------------------------------------------- main

def main(argv=None):
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("--root", default=stamp.repo_root())
    ap.add_argument("--no-git", action="store_true")
    ap.add_argument("--git-dir")
    ap.add_argument("--dry-run", action="store_true")
    ap.add_argument("--today", help=argparse.SUPPRESS)  # fixed date for tests
    args = ap.parse_args(argv)
    root = os.path.abspath(args.root)
    use_git = not args.no_git

    if os.environ.get("SKIP_VERSION_BUMP") == "1":
        log("SKIP_VERSION_BUMP=1, not bumping")
        return 0

    git_dir = args.git_dir
    if use_git:
        git_dir = git(root, "rev-parse", "--git-dir").decode().strip()
        if not os.path.isabs(git_dir):
            git_dir = os.path.join(root, git_dir)
    if git_dir:
        what = busy_state(git_dir)
        if what:
            log("%s in progress, not bumping" % what)
            return 0

    version_path = os.path.join(root, "VERSION")
    work_version = stamp.read_text(version_path).strip() if os.path.exists(version_path) else "1.00"

    manual = False
    if use_git:
        staged = staged_text(root, "VERSION")
        in_head = head_text(root, "VERSION")
        base = (staged if staged is not None else work_version).strip()
        manual = in_head is not None and staged is not None and staged.strip() != in_head.strip()
    else:
        base = work_version

    if manual:
        new = base
        if not stamp.VERSION_RE.match(new):
            raise ValueError("staged VERSION must look like 1.00 (got %r)" % new)
        log("VERSION staged by hand as %s, not incrementing" % new)
    else:
        new = increment(base)
        log("%s -> %s" % (base, new))

    today = args.today or datetime.date.today().isoformat()
    changelog_path = os.path.join(root, "CHANGELOG.md")

    if args.dry_run:
        for rel in stamp.stamp_tree(root, new, dry_run=True):
            log("would stamp " + rel)
        log("dry run: nothing written")
        return 0

    # Working tree.
    stamp.write_text(version_path, new + "\n")
    if not manual:
        old_cl = stamp.read_text(changelog_path) if os.path.exists(changelog_path) else ""
        new_cl = changelog_add(old_cl, new, today)
        if new_cl != old_cl:
            stamp.write_text(changelog_path, new_cl)
    stamped = stamp.stamp_tree(root, new)
    for rel in stamped:
        log("stamped " + rel)

    if not use_git:
        return 0

    # Index: apply the same edits to the staged copies only.
    stage_text(root, "VERSION", new + "\n")
    if not manual:
        staged_cl = staged_text(root, "CHANGELOG.md")
        if staged_cl is None:
            staged_cl = stamp.read_text(changelog_path)
        new_staged_cl = changelog_add(staged_cl, new, today)
        stage_text(root, "CHANGELOG.md", new_staged_cl)
    for rel, fn in stamp.targets(root):
        e = index_entry(root, rel)
        if e is None:
            continue  # not tracked/staged: leave it out of the commit
        old = git(root, "cat-file", "blob", e[1]).decode("utf-8")
        new_text = fn(old, new)
        if new_text != old:
            stage_text(root, rel, new_text, mode=e[0])
    log("version %s staged" % new)
    return 0


if __name__ == "__main__":
    try:
        sys.exit(main())
    except Exception as exc:  # never leave the user guessing; the hook decides whether to block
        print("version: error: %s" % exc, file=sys.stderr)
        sys.exit(1)
