<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# list facts
Checked against: the pinned `snip` 0.1.0 (after eza 0.23.5), 2026-12-24, Windows.

## Options that matter
- `-1`, `-l`, `-T`, `-R`, `-w COLS` (forces the grid without a terminal); `-L N` works with `-T`, is ignored in a plain listing. With `-R`, `-L N` opens N-2 levels
  whatever the path (eza counts the parts of the path): a fault, keep it out of recipes.
- `-f` files only, `-D` folders only, `-a` hidden, `-aa` also `.` and `..`; `-I "a|b"` patterns on whole names, `*` and `?`, no `{a,b}`.
- `-s`: `name`, `size`, `ext`, `type`, `date` (oldest first), `age` (newest first). `newest` is another word for `date`, `oldest` for `age`. `-r` reverses.
- `-B` bytes with commas, `-b` binary units, neither: `1.2k`. `--time-style long-iso | full-iso | iso | relative`.
- `--no-permissions --no-user --no-time --no-filesize` drop columns; what is left is the same everywhere.
- Not ported (exit 2): `--git-ignore`, `--git`, `--total-size`, `--loc`, `--code`, `-X`, `-M`, `-@`.

## Output
Sorted by name, any case, numbers by value (`file2` before `file10`). Names only for a folder; a file named on the command line comes back as a path
with the platform's separator. Names with spaces are in single quotes unless `--no-quotes`. Folder sizes are `-`.

## Exit codes
- 0: listed, even when nothing is left to list.
- 2: a missing folder (others are still listed), an unknown option or value, a part not ported.
- 3: `-T` with `-aa`.

## Gotchas
- With no folder and input that is not a terminal, folders are read from standard input: always name the folder.
- A second `-I` replaces the first; spaces around `|` are part of the pattern; case counts, on Windows too.
- The default date depends on the year of the run; use `long-iso` in cases. Files of equal size have no order worth testing.
- Windows: the hidden attribute hides a file as a leading dot does. `attrib` does not take `/` in a path.
- Tree characters are UTF-8: `verify.py` on Windows needs `PYTHONUTF8=1` to read them.
- `*.log` and `*.tmp` fixtures are ignored by this repository: give them to the solution case, not the recipe.
- `-F` and `--absolute` take the next word as their value: write `-F always`, `--absolute=on`. Bare `-F` marks nothing without a terminal.
- `-R -f` opens no folder, since `-f` drops the folders first. Headings of `-R` have the platform's separator after the folder as typed.
- Numbers with a leading zero sort before those without: `track02`, `track1`. `-s type` is folders before files, not extensions.
- Names from standard input: sorted by file name, not path; a folder is opened unless `-d`; ignored when a folder is on the command line. The pipe finds
  nothing in Windows PowerShell 5.1 (a carriage return stays in each name); `snip find ... -X snip list` works.
- A junction that leads nowhere, named on the command line, ends in an unhandled exception (Windows).

## Recipes
Every key of chapter `02-list`.
