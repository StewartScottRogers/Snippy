<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: list-handle-symbolic-links

Verdict: accept

Reviewed by an AI that did not write it, against the 14 items of REVIEW.md, on 2027-01-01. Verified on Windows against Snippy.Snip 0.1.0-preview.6, with `lint.py` clean and the reader scripts right in PowerShell 7 and Windows PowerShell. Linux and macOS have not run it; platform behaviour was checked only by reading the preview.6 source of Snip.

## Findings

1. Fixed: the Solution spoke of two setup lines; it is one line, with `mklink`.
2. Fixed: said that on Linux and macOS the shell reports `mklink` as not found before `ln` makes the link.
3. Each of `--no-symlinks`, `--show-symlinks`, `-X`, `--dereference` and `--follow-symlinks` has a case that fails if the option does nothing.

Snippy Lane Reviewer
