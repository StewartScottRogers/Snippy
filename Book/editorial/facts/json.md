<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# json facts
Checked against: snip 0.1.0 (jq 1.8.2 language), 2026-12-24, windows.

## Options that matter
- `-c` one line for each result; `--tab`; `--indent n` (8 or more exits 2); `-S` sorts fields.
- `-r` text without quotation marks; `-j` the same, and no line break at the end; `-a` escapes non-ASCII.
- `-s` all documents of all files in one list; `-n` no input read.
- `-f file` filter from a file; `--arg` always gives a text, `--argjson` a JSON value; `--args` last, read as `$ARGS.positional`.
- `-e` makes the exit code follow the last output.

## Output
Two spaces a level. Field order and number spelling are kept (`10.50`, 20-digit integers) until arithmetic touches a number;
`1e2` comes out as `1E+2`. A field named twice keeps the last value. Lines end in CR LF on Windows; verify treats it as LF.

## Exit codes
0 success, a missing field included (`null`); 1 `-e` and the last output was `false` or `null`; 2 usage, or a file not
opened; 3 the filter does not compile; 4 `-e` and no output; 5 invalid JSON or the wrong shape.

## Gotchas
- `empty` on an empty file, on two documents, or on `NaN` and `007` exits 0. `-s -e "length == 1"` insists on one document.
- With several files a parse error names no file, and its line number counts on from the files before.
- `.[].x // 0` is one default for the whole stream; write `.[] | .x // 0`. `//` also replaces `false`.
- `sort_by(-.x)` exits 5 when a record lacks `x`; use `sort_by(.x) | reverse`.
- `add` joins numbers stored as text. `null * object` exits 5, so an empty second file breaks a `-s` merge.
- `*` merges nested objects, replaces lists, and lets `null` win; `+` replaces nested objects whole.
- In prose, a code span with `{name}`, three dots or an apostrophe needs AsciiDoc's plus signs inside the backticks.

## Recipes
Every key in chapter `02-json`.
