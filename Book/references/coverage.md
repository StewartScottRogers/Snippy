# Coverage

Written by `build/coverage.py` from snip 0.1.0-preview.6; do not edit. An option or verb is covered when a case runs it. Excluded ones and their reasons are in `coverage-excluded.yml`.

| Command | Covered | Wanted | Excluded |
|---|---|---|---|
| `find` | 21 | 46 | 2 |
| `list` | 42 | 63 | 2 |
| `search` | 47 | 108 | 2 |
| `view` | 36 | 36 | 7 |
| `fuzzy` | 30 | 30 | 85 |
| `duplicates` | 14 | 14 | 2 |
| `disk` | 37 | 39 | 22 |
| `json` | 25 | 25 | 4 |
| `csvclean` | 6 | 25 | 2 |
| `csvcut` | 8 | 19 | 2 |
| `csvformat` | 12 | 25 | 2 |
| `csvgrep` | 9 | 22 | 2 |
| `csvjoin` | 5 | 27 | 2 |
| `csvjson` | 14 | 32 | 2 |
| `csvlook` | 6 | 28 | 2 |
| `csvpy` | 0 | 23 | 2 |
| `csvsort` | 10 | 27 | 2 |
| `csvsql` | 0 | 42 | 2 |
| `csvstack` | 5 | 18 | 2 |
| `csvstat` | 18 | 45 | 2 |
| `in2csv` | 6 | 32 | 2 |
| `sql2csv` | 0 | 8 | 2 |
| `data (verbs)` | 73 | 74 | 0 |

# Not covered yet

## `find`

`--and`, `--base-directory`, `--case-sensitive`, `--exact`, `--exact-depth`, `--exclude`, `--fixed-strings`, `--format`, `--hyperlink`, `--ignore-case`, `--ignore-contain`, `--ignore-file`, `--list-details`, `--max-results`, `--min-depth`, `--no-ignore-parent`, `--no-ignore-vcs`, `--no-require-git`, `--one-file-system`, `--prune`, `--quiet`, `--regex`, `--search-path`, `--show-errors`, `--strip-cwd-prefix`

## `list`

`--almost-all`, `--blocksize`, `--code`, `--color-scale`, `--color-scale-mode`, `--context`, `--dereference`, `--extended`, `--follow-symlinks`, `--git-repos`, `--git-repos-no-status`, `--loc`, `--mounts`, `--no-git`, `--no-symlinks`, `--numeric`, `--short-nix`, `--show-symlinks`, `--smart-group`, `--stdin`, `--total-size`

## `search`

`--auto-hybrid-regex`, `--binary`, `--block-buffered`, `--byte-offset`, `--color`, `--colors`, `--dfa-size-limit`, `--field-context-separator`, `--field-match-separator`, `--files`, `--follow`, `--generate`, `--glob-case-insensitive`, `--glob-not`, `--heading`, `--hostname-bin`, `--hyperlink-format`, `--ignore-file`, `--ignore-file-case-insensitive`, `--in`, `--in0`, `--line-buffered`, `--max-bytes`, `--max-columns`, `--max-columns-preview`, `--max-count`, `--max-depth`, `--max-filesize`, `--mmap`, `--no-ignore-dot`, `--no-ignore-exclude`, `--no-ignore-files`, `--no-ignore-global`, `--no-ignore-messages`, `--no-ignore-parent`, `--no-ignore-vcs`, `--no-line-number`, `--no-messages`, `--no-pcre2-unicode`, `--no-pre`, `--no-require-git`, `--no-unicode`, `--null`, `--null-data`, `--one-file-system`, `--path-separator`, `--pcre2-version`, `--pre`, `--pre-glob`, `--pretty`, `--regex-size-limit`, `--search-zip`, `--sort-files`, `--stats`, `--stop-on-nonmatch`, `--text`, `--threads`, `--trace`, `--trim`, `--type-clear`, `--vimgrep`

## `disk`

`--exclusive-size`, `--no-unicode`

## `csvclean`

`--add-bom`, `--delimiter`, `--enable-all-checks`, `--encoding`, `--escapechar`, `--fillvalue`, `--join-short-rows`, `--linenumbers`, `--maxfieldsize`, `--no-doublequote`, `--no-header-row`, `--quotechar`, `--quoting`, `--separator`, `--skip-lines`, `--skipinitialspace`, `--tabs`, `--verbose`, `--zero`

## `csvcut`

`--add-bom`, `--encoding`, `--escapechar`, `--maxfieldsize`, `--no-doublequote`, `--quotechar`, `--quoting`, `--skipinitialspace`, `--tabs`, `--verbose`, `--zero`

## `csvformat`

`--encoding`, `--escapechar`, `--linenumbers`, `--locale`, `--maxfieldsize`, `--no-doublequote`, `--no-header-row`, `--quotechar`, `--quoting`, `--skip-lines`, `--skipinitialspace`, `--verbose`, `--zero`

## `csvgrep`

`--add-bom`, `--delimiter`, `--encoding`, `--escapechar`, `--maxfieldsize`, `--names`, `--no-doublequote`, `--quotechar`, `--quoting`, `--skipinitialspace`, `--tabs`, `--verbose`, `--zero`

## `csvjoin`

`--add-bom`, `--date-format`, `--datetime-format`, `--delimiter`, `--encoding`, `--escapechar`, `--linenumbers`, `--locale`, `--maxfieldsize`, `--no-doublequote`, `--no-header-row`, `--no-leading-zeroes`, `--null-value`, `--quotechar`, `--quoting`, `--right`, `--skip-lines`, `--skipinitialspace`, `--snifflimit`, `--tabs`, `--verbose`, `--zero`

## `csvjson`

`--add-bom`, `--datetime-format`, `--delimiter`, `--encoding`, `--escapechar`, `--linenumbers`, `--maxfieldsize`, `--no-doublequote`, `--null-value`, `--quotechar`, `--quoting`, `--skip-lines`, `--skipinitialspace`, `--snifflimit`, `--tabs`, `--type`, `--verbose`, `--zero`

## `csvlook`

`--add-bom`, `--date-format`, `--datetime-format`, `--delimiter`, `--encoding`, `--escapechar`, `--linenumbers`, `--locale`, `--maxfieldsize`, `--no-doublequote`, `--no-header-row`, `--no-leading-zeroes`, `--no-number-ellipsis`, `--null-value`, `--quotechar`, `--quoting`, `--skip-lines`, `--skipinitialspace`, `--snifflimit`, `--tabs`, `--verbose`, `--zero`

## `csvpy`

`--agate`, `--blanks`, `--date-format`, `--datetime-format`, `--delimiter`, `--dict`, `--encoding`, `--escapechar`, `--locale`, `--maxfieldsize`, `--no-doublequote`, `--no-header-row`, `--no-inference`, `--no-leading-zeroes`, `--no-number-ellipsis`, `--null-value`, `--quotechar`, `--quoting`, `--skip-lines`, `--skipinitialspace`, `--snifflimit`, `--tabs`, `--verbose`

## `csvsort`

`--add-bom`, `--datetime-format`, `--encoding`, `--escapechar`, `--linenumbers`, `--maxfieldsize`, `--names`, `--no-doublequote`, `--null-value`, `--quotechar`, `--quoting`, `--skip-lines`, `--skipinitialspace`, `--snifflimit`, `--tabs`, `--verbose`, `--zero`

## `csvsql`

`--add-bom`, `--after-insert`, `--before-insert`, `--blanks`, `--chunk-size`, `--col-len-multiplier`, `--create-if-not-exists`, `--date-format`, `--datetime-format`, `--db`, `--db-schema`, `--delimiter`, `--dialect`, `--encoding`, `--engine-option`, `--escapechar`, `--insert`, `--linenumbers`, `--locale`, `--maxfieldsize`, `--min-col-len`, `--no-constraints`, `--no-create`, `--no-doublequote`, `--no-header-row`, `--no-inference`, `--no-leading-zeroes`, `--null-value`, `--overwrite`, `--prefix`, `--query`, `--quotechar`, `--quoting`, `--skip-lines`, `--skipinitialspace`, `--snifflimit`, `--sql-delimiter`, `--tables`, `--tabs`, `--unique-constraint`, `--verbose`, `--zero`

## `csvstack`

`--add-bom`, `--delimiter`, `--encoding`, `--escapechar`, `--linenumbers`, `--maxfieldsize`, `--no-doublequote`, `--quotechar`, `--quoting`, `--skipinitialspace`, `--tabs`, `--verbose`, `--zero`

## `csvstat`

`--add-bom`, `--date-format`, `--datetime-format`, `--delimiter`, `--encoding`, `--escapechar`, `--indent`, `--json`, `--linenumbers`, `--max-precision`, `--maxfieldsize`, `--median`, `--names`, `--no-doublequote`, `--no-header-row`, `--no-leading-zeroes`, `--non-nulls`, `--null-value`, `--nulls`, `--quotechar`, `--quoting`, `--skip-lines`, `--skipinitialspace`, `--snifflimit`, `--tabs`, `--verbose`, `--zero`

## `in2csv`

`--add-bom`, `--date-format`, `--datetime-format`, `--delimiter`, `--encoding`, `--encoding-xls`, `--escapechar`, `--linenumbers`, `--locale`, `--maxfieldsize`, `--names`, `--no-doublequote`, `--no-header-row`, `--no-leading-zeroes`, `--null-value`, `--quotechar`, `--quoting`, `--reset-dimensions`, `--sheet`, `--skipinitialspace`, `--snifflimit`, `--tabs`, `--use-sheet-names`, `--verbose`, `--write-sheets`, `--zero`

## `sql2csv`

`--db`, `--encoding`, `--engine-option`, `--execution-option`, `--linenumbers`, `--no-header-row`, `--query`, `--verbose`

## `data (verbs)`

`describe`
