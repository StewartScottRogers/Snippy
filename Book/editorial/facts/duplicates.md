<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# duplicates facts
Checked against: the pinned `snip` 0.1.0 (after duff 0.5.2), 2026-12-24, Windows.

## Options that matter
- `-r` search folders, `-a` hidden files too, `-z` skip empty files, `-e` all but one of each group, no headings.
- `-t` byte by byte, no digest; `-d sha1|sha256|sha384|sha512`, SHA-1 by default.
- `-f` heading: `%i` group number, `%n` files, `%s` bytes, `%d` digest, `%%`. Empty text prints no heading. `\t` is not a tab.
- `-0` null characters for names read and written, headings included. `-q` hides warnings. No long options.

## Output
`2 files in cluster 1 (13 bytes, digest ...)`, then the names as given. Names below a folder are joined with `/` on Windows too; names from
`snip find` keep its separator. No quotes. Nothing when no files match.

## Exit codes
- 0: duplicates or not, and also with missing files and skipped folders (a message on standard error).
- 1: unknown option, unsupported digest, `%d` together with `-t`.

## Gotchas
- The exit code never says whether files match: test the output.
- The order in a group, and the file `-e` leaves out, follow the file system.
- With no file named, names come from standard input, one per line. A file on the command line makes it ignore the list.
- Names from `snip list` need `--no-quotes`, and are names, not paths.
- `-0` must be on both sides of a pipe. Null-separated input without `-0` crashes the pinned build.
- A list with Windows line endings finds nothing: the carriage return stays in the name.
- The same file named twice is reported as a duplicate of itself.
- `snip view -A` shows a null as `␀`: `verify.py` on Windows needs `PYTHONUTF8=1` to read it.
- `-p` keeps one name of each file, on Windows too; which one is not promised, and `-p -e` may print a linked name. In `setup:` write
  `mklink /H "a/link.txt" "a/file.txt" || ln a/file.txt a/link.txt || cd .`.
- Two folders with `-r`: copies within one of them are reported too, and no option leaves them out.

## Recipes
Every key of chapter `01-duplicates`.
