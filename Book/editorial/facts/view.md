<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# view facts
Checked against: the pinned `snip` 0.1.0 (after bat 0.27.0), 2026-12-24, Windows.

## Options that matter
- `-r N:M`, both ends included; `N:`, `:M`, `N`, `N:+C`. Repeatable, printed in file order. From the end: `"--line-range=-N:"`, with the equals
  sign (a space exits 2) and in quotation marks (PowerShell can refuse the bare form).
- `-r 7::2`: line 7 and two on either side.
- `-d`: lines that differ from the Git index (staged edits, untracked files and files outside a repository print nothing, exit 0), two lines
  around each; `--diff-context 0` for none. `--style changes,numbers` marks `~`, `+` and `_` (removed below).
- `--file-name` names piped input in the heading; one for each input, `-` included, or exit 1.
- Settings: `--config-file` takes no value, it prints a path (`.../bat/config`). `BAT_CONFIG_PATH` names another file; a missing one is ignored
  without a message. Also `BAT_OPTS`, `BAT_STYLE`; `--no-config` leaves the file out.
- `-n`, `-b`: work in a pipe. `-n` with `-r` or `-s` keeps the numbers of the file.
- `--decorations always`: needed in a pipe for `--style`, `--wrap` and `--strip-ansi`. Without it all three are ignored without a word.
- `--style`: `plain`, `header`, `numbers`, `grid`, `rule`, and lists such as `header,numbers`. `header` alone puts a blank line between files.
- `--wrap word|character|never`, with `--terminal-width`. `-S` cuts nothing: it equals `--wrap never`.
- `-A`: space `·`, tab `├──┤`, line feed `␊`, carriage return `␍`, escape `␛`, others as `\u{a0}`. `--nonprintable-notation caret` for `^J`.
- `-s`, `--squeeze-limit N` (only with `-s`): lines that hold spaces do not count as blank.
- `--sanitize always` replaces the escape character only; it works without decorations.
- Not ported: colour and syntax highlighting, `--paging=always`.

## Output
Undecorated, the bytes of the file. File names are printed as typed. A long name wraps at `--terminal-width`. An empty file is `<EMPTY>` under `header`.

## Exit codes
- 0: every file printed, also when a range selects nothing.
- 1: a file could not be read (the others still print), or a bad `-r`.
- 2: bad option or value.

## Gotchas
- `cmd.exe` and `sh` share no way to set a variable for one command: write such a case twice, with `platforms:`.
- A failed command before the pipe gives a heading with `<EMPTY>` and exit 0; `-E` drops the heading.
- The end of the message for a missing file is the system's: match `'missing.txt': ` only.
- `cmd.exe` expands no wildcards, and nor does `snip view`. `snip find ... -X snip view ...` works everywhere.
- On Windows, run `verify.py` with `PYTHONUTF8=1`: without it, output such as `␊` or `─` cannot be decoded.
- A fixture that mixes line ends must not end in a carriage return and line feed: `build.py` would then show every line as ending so.

## Recipes
The recipes of chapter `02-view`.
