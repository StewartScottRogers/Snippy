<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: list-show-when-files-were-created-or-opened

Verdict: accept

Reviewed by an AI that did not write it, against the 14 items of REVIEW.md, on 2026-12-28. Verified against Snippy.Snip 0.1.0-preview.4: every case that applies passes on Windows and, in a Linux container, on Linux. macOS has not been run. The recipe has 16 cases.

## Findings

1. Truth, fixed: the created time was said to stay apart from the others on Linux. On Linux `snip` shows a dash for it. The Solution sentence and Discussion now say so, with the case `no-created-time-on-linux`; `an-old-file-made-today` is Windows only.
2. Truth, fixed: macOS behaviour was unsaid. Added it with the case `created-moves-back-on-macos`. That case has not been run: CI is its first run.
3. Truth, fixed: `--changed` was described with no case beyond its title. Added `changed-on-windows` and `changed-is-not-modified`.
4. Truth, fixed: a sentence about the dates of copied files had no case. Removed.

## Left for others

- `run.ps1`, written by `build.py`, sets only the modified time from `fixture-times`, so its accessed column differs from the printed one. `run.sh` sets both.
- A dash for the created time on Linux may be a gap in Snip: the upstream utility reads it where the file system records one.

2026-12-28: Snip 0.1.0-preview.6 shows the created time on Linux, so the claim and sentence saying it has a dash there were replaced; not reviewed again.
