<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: search-keep-your-own-defaults

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-28. Verified on Windows against Snippy.Snip 0.1.0-preview.5: All Windows and common cases pass; the Solution case is Linux and macOS only. Linux and macOS were not run.

## Findings

1. Truth, fixed: the Solution runs only in `sh`, and `run.ps1` carries the same `export` line, so it does not work. The Discussion now says so, and gives the PowerShell and `cmd.exe` forms.
2. Truth, fixed: the PowerShell form had no case. Added `powershell-on-windows`.
3. Truth, fixed: the `two-lines` cases passed with or without the glob, as `TODO` matched only `a.txt`. The pattern is now `water|rent`, which matches both files.
4. Voice, fixed: a sentence listing where the commands are described was removed.
5. For the author: the book shows the Solution as verified on Windows, where its own case is skipped. `find-files-by-owner` has the same shape.

2026-12-28: run.ps1 now runs on Windows too (ADR-0008, phase 1), so the sentence saying it does not was replaced.
