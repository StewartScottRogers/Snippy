<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# find facts
Checked against: the pinned `snip` 0.1.0 (after fd 10.5.2), 2026-12-24, Windows.

## Options that matter
- Arguments: options, then pattern, then folders. `.` matches every name. A lone argument is the pattern, never the folder.
- `-e`: repeatable, any case, `.cs` equals `cs`, `min.js` works; `cs,md` matches nothing.
- `-g`: whole name, smart case; `* ? [ab] [!a] {a,b}`. A glob or pattern with a `/` in it matches nothing (no `--full-path`).
- `-t`: `f`, `d`, `empty` and the rest, or the full word. `-t e -t f` is empty files only.
- `-d N`: counted from the folder searched; `0` prints nothing.
- `--changed-within`, `--changed-before`: `24h`, `1d`, `1y`, `12months`, `YYYY-MM-DD`, with an optional quoted time. Not `1M`, not `2026-3-1`.
- `-x`: once per file, in parallel; `-j 1` for a fixed order. `-X`: all files in one run, one `{}` at most. Both take everything up to `;` or the end.
- Not ported (exit 2): `--help`, `-u`, `-i`, `-s`, `-F`, `-p`, `-L`, `--min-depth`, `--exact-depth`, `--exclude`, `--size`, `--prune`,
  `--base-directory`, `--path-separator`, `--no-ignore-vcs`.

## Output
One path per line in name order, capitals before small letters, separators of the platform, a separator after a folder, no quotes. The folder is
printed as typed: `project/web` gives `project/web\parts` on Windows.

## Exit codes
- 0: searched, found or not; also when only some of the folders are missing.
- 1: bad pattern, glob or time; no folder to search exists; an `-x` or `-X` command failed or was not found.
- 2: bad option, type or depth.

## Gotchas
- `.gitignore` counts only when a `.git` folder is there; `.ignore` always does, also one in a folder above. A `.gitignore` fixture would hide its
  neighbours from this repository's commits: put it in the solution case's own `fixtures:`, which are not written beside the recipe.
- An ignored or hidden folder is searched when it is named as the folder to search.
- An empty folder cannot be a fixture: make it with `setup: mkdir "a/b" || cd .`, one level a line, in quotes for cmd.exe; the `|| cd .` lets the script run twice.
- PowerShell turns a bare `{}` into nothing: write `"{}"`. Quote `";"` too.
- Without a folder argument, `-x` gets paths that start with `./`.
- Without the `.` before several folders, the first one is taken for the pattern: nothing found, exit 0. A folder inside another is searched twice.
- The regular expressions have no look-around and no back-references (exit 1).
- Links: `-t l` lists them without a separator, broken ones and Windows junctions too; `-t f` leaves them out; linked folders are not entered unless
  named as the folder to search. In `setup:` write `mklink /J "a/link" "a/dir" || ln -sn dir a/link || cd .` (a junction needs no rights on Windows;
  a link to a file does). `snip disk -np --show-symlink-target` prints targets, `snip list -l` does not.

## Recipes
Every key of chapter `01-find`.
