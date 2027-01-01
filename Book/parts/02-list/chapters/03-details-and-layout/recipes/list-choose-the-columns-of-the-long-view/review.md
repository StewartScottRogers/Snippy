<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: list-choose-the-columns-of-the-long-view

Verdict: accept

Reviewed by an AI that did not write it, against the 14 items of REVIEW.md, on 2026-12-28. Verified against Snippy.Snip 0.1.0-preview.4: every case that applies passes on Windows and, in a Linux container, on Linux. macOS has not been run. The recipe has 9 cases.

## Findings

1. Simplicity, fixed: the Solution ran `git init`, which it did not need. The command moved from `setup` into the `git-status` case, and the sentence excusing it is gone.

## 2027-01-01

Verdict: accept. Added `-Z` and `--context`. The long name had only a Windows case, which passes whether or not it does anything; added `security-context-long-name` for Linux and macOS. Verified on Windows against Snippy.Snip 0.1.0-preview.6, with `lint.py` clean and the reader scripts right in PowerShell 7 and Windows PowerShell. Linux and macOS have not run it; platform behaviour was checked only by reading the preview.6 source of Snip.

Snippy Lane Reviewer
