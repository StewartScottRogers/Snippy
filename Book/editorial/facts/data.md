<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# data facts
Checked against: snip 0.1.0 (follows Miller 6.24.0), 2026-12-24, Windows. Surprises were compared with Miller's 6.24.0 source.

## Shape
`snip data <formats> <verb> <verb flags> [then <verb> ...] <file>`. The verb is required; `cat` changes nothing. Only the verbs in
`snip --ai-help data` are ported, and Miller's others exit 2. A `.mlrrc` file can change results; only
`data-set-your-own-defaults` has one, as a fixture. It is read from the folder `HOME` names (not `USERPROFILE`), then the working folder. `--norc` ignores
both. `-s file` works only as the first option; later it is passed over, exit 0.

## Formats
`--icsv --itsv --ijson --ijsonl` in; `--ocsv --otsv --ojson --ojsonl --opprint --oxtab --omd` out; `--csv` is both; `--c2p`, `--c2t` and
the like are short forms. With no input format the default is `key=value` text, so CSV is misread with exit 0.

## Expressions
`put` and `filter` name fields with `$`: keep the expression in a file, read with `-f`.
- A word compares as greater than a number: guard with `is_numeric`.
- An empty value or a misspelt field is left out of arithmetic (24.50 times empty is 24.50). A word gives `(error)`, exit 0.
- `gsub`, `sub` and `gssub` give `(error)` for a value that looks like a number: wrap it in `string()`. Their result is text, which `stats1` leaves out of a
  sum: wrap it in `float()`.
- `clean_whitespace` of a misspelt field writes `(absent)`; `strip` and `toupper` leave the record alone.
- `elif`, not `else if`. `func` cannot take a built-in name; without `return` the field keeps its value.
- Named time zones (`strftime_local`, `sec2localtime`, `--tz`) give `(error)`, exit 0, on Windows, as Miller 6.24.0 does there: Windows lacks the zone files. On Linux
  the names work. Not a fault of snip. UTC functions work everywhere.
- In `filter`, a misspelt field matches nothing, exit 0. A single `=` exits 1.

## Verbs
- `stats1`: `count` counts words, `sum` and `mean` skip them; empties are skipped by all. `median` of two values is the larger.
- `stats1` percentiles: words rank above numbers, so `p95` may be a word. `-i` interpolates, and gives `(error)` if there is a word.
- `stats2`: skips empties (but `--fit` exits 1 on one); a word, `1,200` or `010` exits 1. Names are `x_y_ols_m`, `_ols_b`, `_ols_n`, `x_y_r2`.
- `merge-fields`: skips empties, words, `1,200` and `010` in a sum; a misspelt column is passed over.
- `join`: text comparison (`007` is not `7`), empties match, unpaired records are dropped, a second shared field keeps the right file's value. `--lp` and `--rp`, when given, go on every field but the shared one.
- `reshape -s`: a missing cell stops CSV output, or, if the first record lacks the last column, gives longer rows with exit 0 (`then unsparsify`); of two values for one cell the later wins.
- `unsparsify` compares nested objects as one field: `$* = flatten($*, ".")` first. JSON null becomes the word `null` in CSV.
- `step -a delta`: the record after an empty value shows 0.
- `tail -g` and `head -n -1 -g` print group by group; `head -g` keeps the order of the file.
- `split` is not ported: `put -q` with `tee > $field . ".csv", $*`.
- `top`: of equal values the later record wins; empties are skipped. `-a` prints whole records.
- `sort`: empties are last with `-nf`, first with `-nr`.
- `fill-down -f` fills empty cells; `-a` means only absent fields (older Miller was the reverse).
- `fill-empty` works on every column; it has no option to name one.
- `step -a rsum`: an empty amount gives an empty total; a word gives `(error)` from there on.

## Output
Lines end in LF everywhere. No records means no output at all: no CSV heading, and no `[ ]` for CSV to JSON.
`--opprint` shows an empty value as `-` (`--barred` leaves it blank). `--oxtab` leaves trailing spaces after an empty value.
CSV output stops with exit 1 at a record with other field names; `unsparsify` first. A JSON record with an extra last field may instead give a row longer than the heading, with exit 0.
`--omd` escapes `|` and nothing else; a line break in a value breaks the row.
CSV to JSON: `24.50` stays as written, `0042` becomes text, `0x1F` becomes 31.

## Exit codes
0 also when nothing matched or a field name is misspelt; 1 for a bad flag, expression or file; 2 for a part not ported.

## Gotchas
- `--skip-comments` drops every line that begins with `#`, data too; `--skip-comments-with "# "` is narrower.
- `--implicit-csv-header` left out: `label` overwrites the first record, exit 0.
- `--inidx --ifs space` does not merge spaces; `--inidx` alone does.
- A quoted value with a space is cut in `--idkvp --ifs space`.

Messages start with `mlr:`. After `open <file>: ` comes the system's own text, which differs by platform: match only up to there.
Text for a missing `-f` file differs after the file name too.
