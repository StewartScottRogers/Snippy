<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# snip disk: facts

Observed with snip 0.1.0-preview.2 on Windows (NTFS) and on Linux (tmpfs and ext4). Follows gdu 6.0.0.

**Options that matter**
- `-n` no screen (the screen is not ported: `--interactive`, or a terminal without `-n`, exits 2), `-p` no progress, `-a` lengths instead of space on disk.
- `-s` total only; `-t N` the N largest files; `--depth N` levels (0 switches it off). `-t` and `--depth` win over `-s`.
- `--no-prefix` bytes; `-k` KiB, `--si` units of 1,000, both rounded. `--no-prefix` with `--si` exits 1.
- `-i` paths, `-I` regular expression for the whole path (`".*/target"` works on Windows too), `-G` a .gitignore-style file. They leave out folders only.
- `-T`, `-E` extensions, in any case; `--min-age`, `--max-age` (`30d`, `1y`), `--since`, `--until` (`YYYY-MM-DD`), `--min-size` bytes.
- `-C` count column, folders below included. The list stays ordered by size. No count with `-s` or `--depth`.
- `-o FILE` saves a JSON scan, `-f FILE` lists one; `-` is standard output or input.

**Output**
- Plain list: size, then name, `/` before a folder, largest first. `-t` and `--depth` print absolute paths with the platform's separator.
- With `-a` a folder's own entry counted 0 on all three file systems tried. Without `-a`, sizes and order differ by file system. macOS not tried.

**Exit codes**: 0 done, also when nothing matches; 1 bad option, value, folder or scan file; 2 not ported (also `-o` with `-s` or `-t`).

**Gotchas**
- After `-T`, `-E` or an age filter, each folder left without files counts 512 bytes and is in the total. `--min-size 1` drops them, but the scanned folder itself still shows 512 B when nothing matches.
- `-i target` (a bare name), an `-i` path that does not exist and `-i` on a file do nothing, without a warning.
- `-T jpg` works, `-T "*.jpg"` matches nothing. Filters given with `-f` are ignored.
- `-o` naming an existing folder ends in an unhandled exception.
- Several folders: absolute paths, largest first; `-s` is one sum named `(multiple)`; `--depth 1` gives the sum and each. One inside another, or one missing, exits 1.
- `-G` ignores file rules such as `*.dat` without a warning, and refuses a file with a `!` line (exit 1). `/name/` counts only at the top. `.git` is counted unless left out.
- `--config-file` (YAML, long option names, lists for `ignore-dirs` and `ignore-dir-patterns`): unknown settings are skipped; a broken or missing file is ignored,
  with a message and exit 0. `-I` on the command line replaces the patterns of the file, `-i` adds to them, `--no-prefix=false` switches one off. Never test the home folder's `.gdu.yaml`.
