<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# pipelines facts
Checked against: the pinned `snip`, 2026-12-24, Windows (cmd.exe, Git Bash, PowerShell 7, Windows PowerShell 5.1).

## Pairs that work
- `find | duplicates`: one path a line, spaces are safe. `find -0 | duplicates -0` for line breaks in names, but the report then ends its lines in NUL too.
- `find | fuzzy --scheme path -f`: matches folders as well as names. A `/` in the query matches nothing on Windows.
- `find ... -X snip view ...`, `find ... -X snip csv csvstack`, `find ... -X snip duplicates`: no pipe. Pattern and folder before `-X`.
  With a pipe, `view` and `csvstack` read the list of paths as their data.
- `json -r` with `@csv` `| csv csvlook -I`; or a list of objects `| csv in2csv -f json -I | csv csvlook -I`, which needs no headings in the filter.
- `csv csvgrep | data --icsv --opprint stats1`.
- `disk -np -o - DIR | json`: a file has `name` and `asize`; a folder is a list whose first entry has `gdu_asize`, not `asize`.
- `disk -np -o - DIR | json -c -f FILTER | data --ijsonl ... stats1 -g type`: a file entry has no `gdu_asize`; an empty file has no `asize`.
- `view FILE | fuzzy --exact --no-sort -f WORD`: in place of `search` for one file. With `view -n`, `fuzzy -n 2..` skips the numbers.
- `view --decorations always --style plain --strip-ansi always | data --inidx count-distinct -f 2`.
- `find -e json . DIR -x snip json empty`: exit 1 if any is broken; the messages name no file.
- `csv csvformat -D ";" | fuzzy -d ";" -n 2`: `fuzzy` cuts quoted values at commas, so change the delimiter first.

## Exit codes
The last command's. `duplicates`, `csvlook`, `data` and `json` exit 0 on empty input, so a missing file or folder on the left is hidden, with only
its message on standard error. `fuzzy` exits 1 for no match and for a failure on the left alike.
With `-X` the code is `find`'s: 1 if the command failed or no folder exists, 0 if nothing was found (the command does not run).

## Gotchas
- Windows PowerShell 5.1 sends CR LF through a pipe: `duplicates` keeps the CR in each path and finds no file, exit 0. The other pairs work there.
  Its `>` writes UTF-16. PowerShell 7 has neither problem.
- `find -0 | duplicates` (no `-0` on the right) ends in an unhandled exception on Windows.
- `-X` splits a list too long for the command line: `duplicates` then misses copies in different runs, `csvstack` repeats the heading.
- `X > all.csv` creates `all.csv` before `find` runs: keep it outside the folder searched.
- `stats1` counts JSON numbers in quotation marks but adds 0 for them, without a message: `map(.amount |= tonumber)` first.
- `json` output that is not a list of records stops `data` with exit 1.
- `stats1` on no rows prints nothing, not 0; a misspelt field does the same without a message.
- `csvstack --filenames` gives the path as found, in a first column named `group`.

## Recipes
Every key in chapter `01-pipelines` of part 05.
