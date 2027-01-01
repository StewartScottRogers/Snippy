# Coverage

Written by `build/coverage.py` from snip 0.1.0-preview.6; do not edit. An option or verb is covered when a case runs it. Excluded ones and their reasons are in `coverage-excluded.yml`.

| Command | Covered | Wanted | Excluded |
|---|---|---|---|
| `find` | 45 | 45 | 2 |
| `list` | 62 | 62 | 3 |
| `search` | 93 | 93 | 17 |
| `view` | 36 | 36 | 7 |
| `fuzzy` | 30 | 30 | 85 |
| `duplicates` | 14 | 14 | 2 |
| `disk` | 37 | 37 | 24 |
| `json` | 26 | 26 | 4 |
| `csvclean` | 24 | 24 | 3 |
| `csvcut` | 19 | 19 | 2 |
| `csvformat` | 12 | 25 | 2 |
| `csvgrep` | 22 | 22 | 2 |
| `csvjoin` | 5 | 27 | 2 |
| `csvjson` | 14 | 32 | 2 |
| `csvlook` | 6 | 28 | 2 |
| `csvpy` | 0 | 0 | 25 |
| `csvsort` | 10 | 27 | 2 |
| `csvsql` | 38 | 38 | 6 |
| `csvstack` | 5 | 18 | 2 |
| `csvstat` | 19 | 45 | 2 |
| `in2csv` | 6 | 32 | 2 |
| `sql2csv` | 8 | 8 | 2 |
| `data (verbs)` | 73 | 74 | 0 |

# Not covered yet

## `csvformat`

`--encoding`, `--escapechar`, `--linenumbers`, `--locale`, `--maxfieldsize`, `--no-doublequote`, `--no-header-row`, `--quotechar`, `--quoting`, `--skip-lines`, `--skipinitialspace`, `--verbose`, `--zero`

## `csvjoin`

`--add-bom`, `--date-format`, `--datetime-format`, `--delimiter`, `--encoding`, `--escapechar`, `--linenumbers`, `--locale`, `--maxfieldsize`, `--no-doublequote`, `--no-header-row`, `--no-leading-zeroes`, `--null-value`, `--quotechar`, `--quoting`, `--right`, `--skip-lines`, `--skipinitialspace`, `--snifflimit`, `--tabs`, `--verbose`, `--zero`

## `csvjson`

`--add-bom`, `--datetime-format`, `--delimiter`, `--encoding`, `--escapechar`, `--linenumbers`, `--maxfieldsize`, `--no-doublequote`, `--null-value`, `--quotechar`, `--quoting`, `--skip-lines`, `--skipinitialspace`, `--snifflimit`, `--tabs`, `--type`, `--verbose`, `--zero`

## `csvlook`

`--add-bom`, `--date-format`, `--datetime-format`, `--delimiter`, `--encoding`, `--escapechar`, `--linenumbers`, `--locale`, `--maxfieldsize`, `--no-doublequote`, `--no-header-row`, `--no-leading-zeroes`, `--no-number-ellipsis`, `--null-value`, `--quotechar`, `--quoting`, `--skip-lines`, `--skipinitialspace`, `--snifflimit`, `--tabs`, `--verbose`, `--zero`

## `csvsort`

`--add-bom`, `--datetime-format`, `--encoding`, `--escapechar`, `--linenumbers`, `--maxfieldsize`, `--names`, `--no-doublequote`, `--null-value`, `--quotechar`, `--quoting`, `--skip-lines`, `--skipinitialspace`, `--snifflimit`, `--tabs`, `--verbose`, `--zero`

## `csvstack`

`--add-bom`, `--delimiter`, `--encoding`, `--escapechar`, `--linenumbers`, `--maxfieldsize`, `--no-doublequote`, `--quotechar`, `--quoting`, `--skipinitialspace`, `--tabs`, `--verbose`, `--zero`

## `csvstat`

`--add-bom`, `--date-format`, `--datetime-format`, `--delimiter`, `--encoding`, `--escapechar`, `--indent`, `--linenumbers`, `--max-precision`, `--maxfieldsize`, `--median`, `--names`, `--no-doublequote`, `--no-header-row`, `--no-leading-zeroes`, `--non-nulls`, `--null-value`, `--nulls`, `--quotechar`, `--quoting`, `--skip-lines`, `--skipinitialspace`, `--snifflimit`, `--tabs`, `--verbose`, `--zero`

## `in2csv`

`--add-bom`, `--date-format`, `--datetime-format`, `--delimiter`, `--encoding`, `--encoding-xls`, `--escapechar`, `--linenumbers`, `--locale`, `--maxfieldsize`, `--names`, `--no-doublequote`, `--no-header-row`, `--no-leading-zeroes`, `--null-value`, `--quotechar`, `--quoting`, `--reset-dimensions`, `--sheet`, `--skipinitialspace`, `--snifflimit`, `--tabs`, `--use-sheet-names`, `--verbose`, `--write-sheets`, `--zero`

## `data (verbs)`

`describe`
