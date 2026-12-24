<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# csv facts
Checked against: the pinned `snip` (`snip csv`, csvkit 2.2.0), 2026-12-24, Windows.

## Tools
The tool's name in full: `snip csv csvcut`. Not ported (exit 2): `csvsql`, `sql2csv`, `csvpy`.
- `csvcut` columns (`-c`, `-C`, `-n` names); `csvgrep` rows (`-c` with `-m`, `-r` or `-f`; `-i` inverts, `-a` any column).
- `csvsort` (`-c`, `-r`, `-i` ignores case); `csvjoin` (`-c`, `--left`, `--right`, `--outer`); `csvstack` (`-g`, `-n`, `--filenames`).
- `csvlook`, `csvjson` (`-i`, `-k`, `--stream`), `csvstat` (one measure at a time; `--csv`, `-G`), `csvclean`, `csvformat`.
- `in2csv` takes the format from the file's ending, or `-f`; a pipe needs `-f`. `-k` for a list inside a JSON object.
- Reading: `-d`, `-t`, `-K` skip lines, `-H` no heading. Several files only in `csvjoin` and `csvstack`.

## Types
- `csvsort`, `csvjoin`, `csvjson`, `csvlook`, `csvstat` and `in2csv` infer types in every column: `020` becomes 20, `yes` True,
  `1/2/2026` 2026-01-02. `csvjson` writes whole numbers as `10.0`; `csvsort` and `csvjoin` keep `10.50`.
- `-I` stops it, but then numbers sort and join as text. `--no-leading-zeroes` keeps only codes such as `020` as text.
- `N/A`, `none` and empty are null even with `-I`; `--blanks` keeps them.
- `csvcut`, `csvgrep`, `csvstack`, `csvformat`, `csvclean` and `in2csv -f fixed` copy text.

## Exit codes
- 0: success, also when `csvgrep` finds no row. 1: runtime error (missing file, unknown column), or `csvclean` found an error.
- 2: argument error, unknown tool, unknown format.

## Gotchas
- `csvgrep -m` matches part of a value; `-f FILE` needs the whole value.
- The inferring tools guess the delimiter; on some small files they fail to, warn on standard error and go on with commas.
  `csvcut`, `csvgrep`, `csvformat` do not guess: `csvformat` without `-d` damages a semicolon file and exits 0.
- `csvclean` needs a check or a fix named. Rows are counted from the one below the heading. Data on stdout, report on stderr.
- `csvjoin` without `-c` pairs rows by position.
- `csvjson` ends without a line break, except with `--stream`.
- `csvlook` ends rounded numbers with a non-ASCII ellipsis: match it with a pattern.
- A quoted `*.csv` on Windows (or any in cmd.exe) is an unhandled .NET exception. List the files.
- `in2csv -f fixed`: starts are counted from 1 only when the schema's first row starts at 1, otherwise from 0.

## Recipes
Every key in chapter `01-csv`.
