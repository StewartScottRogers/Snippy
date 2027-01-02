# ADR-0014: `snip diff` is complete; add `snip archive`

## Status

Accepted. Stewart, 2027-01-02, to the Chief of Staff, exact words: "sign off snip diff and start archive". Passed down by message the same day. This record is stage 1 of ADR-0012 for `archive`.

## `diff`

`snip diff` has passed stage 8 and is complete. Wanted job 94 (settings in one configuration file missing from another) stays listed as a gap.

## `archive`: what it is

`snip archive` shows what is inside an archive and writes one of its files to standard output. It never writes a file, never unpacks to disk and never makes an archive.

It behaves as the read side of `bsdtar` from libarchive 3.8: `-t` to list, `-x -O` to write a member out. This replaces the candidate `ouch`, which lists only and so answers one job where this answers three.

## Licence

libarchive is under the two-clause BSD licence (its `COPYING`, read 2027-01-02; a few files carry other terms, stated in each file). Snip may read and port the source, keeping the copyright notices, and must check the header of any file it ports. `bsdtar` 3.8 is also the program to compare output with.

## In the first release

- Formats: tar, tar with gzip, and zip, each from a file or from standard input. They need no dependency beyond .NET.
- `-t`, `-x` with `-O`, `-f`, `-v`, `-q`, `--numeric-owner`, `--strip-components`.
- Choosing members: names and patterns on the command line, `--include`, `--exclude`, `-X`, `-T`, `--null`.
- `-z`, accepted as `bsdtar` accepts it when reading.
- `--help` and `--version`, which print Snip's own text.
- A member is read as a stream, so memory does not grow with its size.

Snip checks this list against the `bsdtar` 3.8 manual and reports any read-side option it misses, to be added here or left out with a reason.

Added 2027-01-02, from Snip's reading of the manual:

- Taken: `-n` (a folder named does not bring its contents), `--ignore-zeros` (joined tar files), `-B` and `-b` (accepted and ignored), and `--exclude-vcs` if measurement shows that it filters a listing.
- Refused by name: `--options`, `-P`, `-S`, `-C`, `-w`, `--use-compress-program`. They serve unpacking, open the terminal or start a program.

## Left out, and why

| What | Why |
|---|---|
| `-c`, `-r`, `-u`, and `-x` without `-O` | They write files. `snip` does not change what it reads. Each is refused with a message that says so |
| bzip2, xz, zstd and other compressions; 7z, rar, cpio, ISO | .NET reads none of them without a new dependency or a port. Refused by name. Asked about again after the first release |
| Encrypted zip members, `--passphrase` | .NET cannot read them |
| `-s` (renaming by pattern), `--newer` and its family, ownership and permission options | They serve writing or unpacking |

## Wanted jobs

Answers jobs 40 (show what is inside), 41 (pull one file out, for the formats above) and 42 (search zipped logs, one member at a time into `snip search`). Job 39 (make an archive) stays unanswered.

## Consequences

- Nothing here is a release. A release is asked for separately.
- The command's part in the book is decided when a release is pinned.
