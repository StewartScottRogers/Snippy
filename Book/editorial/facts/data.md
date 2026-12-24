<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# data facts
Checked against: snip 0.1.0 (follows Miller 6.24.0), 2026-12-24, Windows. Surprises were compared with Miller's 6.24.0 source.

## Shape
`snip data <formats> <verb> <verb flags> [then <verb> ...] <file>`. The verb is required; `cat` changes nothing. Only the verbs in
`snip --ai-help data` are ported, and Miller's others exit 2. A `.mlrrc` file can change results; no recipe depends on one.

## Formats
`--icsv --itsv --ijson --ijsonl` in; `--ocsv --otsv --ojson --ojsonl --opprint --oxtab --omd` out; `--csv` is both; `--c2p`, `--c2t` and
the like are short forms. With no input format the default is `key=value` text, so CSV is misread with exit 0.

## Expressions
`put` and `filter` name fields with `$`: keep the expression in a file, read with `-f`.
- A word compares as greater than a number: guard with `is_numeric`.
- An empty value or a misspelt field is left out of arithmetic (24.50 times empty is 24.50). A word gives `(error)`, exit 0.
- In `filter`, a misspelt field matches nothing, exit 0. A single `=` exits 1.

## Verbs
- `stats1`: `count` counts words, `sum` and `mean` skip them; empties are skipped by all. `median` of two values is the larger.
- `top`: of equal values the later record wins; empties are skipped. `-a` prints whole records.
- `sort`: empties are last with `-nf`, first with `-nr`.
- `fill-down -f` fills empty cells; `-a` means only absent fields (older Miller was the reverse).
- `fill-empty` works on every column; it has no option to name one.
- `step -a rsum`: an empty amount gives an empty total; a word gives `(error)` from there on.

## Output
Lines end in LF everywhere. No records means no output at all: no CSV heading, and no `[ ]` for CSV to JSON.
`--opprint` shows an empty value as `-` (`--barred` leaves it blank). `--oxtab` leaves trailing spaces after an empty value.
CSV output stops with exit 1 at a record with other field names; `unsparsify` first. A JSON record with an extra last field may instead give a row longer than the heading, with exit 0.
CSV to JSON: `24.50` stays as written, `0042` becomes text, `0x1F` becomes 31.

## Exit codes
0 also when nothing matched or a field name is misspelt; 1 for a bad flag, expression or file; 2 for a part not ported.

## Gotchas
Messages start with `mlr:`. After `open <file>: ` comes the system's own text, which differs by platform: match only up to there.
Text for a missing `-f` file differs after the file name too.
