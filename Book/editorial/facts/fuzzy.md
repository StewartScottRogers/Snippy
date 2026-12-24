<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# fuzzy facts
Checked against: the pinned `snip` 0.1.0 (after fzf 0.76.0), 2026-12-24, Windows.

## Options that matter
- `-f QUERY`: required, since the interactive finder is not ported. Candidates come from standard input; a file name is an unknown option.
- `-e`: exact, still inside longer words. `"'word'"` with `-e`: a whole word. `+x`: no query syntax, one phrase.
- Query: space is and, ` | ` is or (spaces needed) and binds tighter than and, `!term` not, `^term` start of the line. An excluded term is exact.
- A term with a capital keeps to the case typed; `-i` turns that off.
- `-d ","`, `-n 2`, `-n 1,3`, `-n -1`, `--accept-nth 1`. Without `-d`, fields are split at runs of spaces. Quote the comma for PowerShell.
- `--scheme path`: among equal matches, the one in the file's name first. A better match in a folder's name still wins.
- `+s` keeps the order, `--tac` reverses it, `--tail N` looks at the last N lines of the input.

## Output
Matching lines, whole, best first; equal matches by length, then in the order they came.

## Exit codes
- 0: at least one match. 1: none, also when the input is empty or the command before the pipe failed. 2: bad option, or no `-f`.

## Gotchas
- `!` between double quotes is history expansion at a bash or zsh prompt, not in a script: single quotes there. `cmd.exe` needs double quotes.
- `^` and `|` between double quotes are safe in `cmd.exe`, `sh` and PowerShell.
- `&&` and `||` need PowerShell 7.
- `--scheme path` takes a backslash for a folder separator on Windows (checked); expect only `/` elsewhere (not checked).

## Recipes
The recipes of chapter `03-fuzzy`.
