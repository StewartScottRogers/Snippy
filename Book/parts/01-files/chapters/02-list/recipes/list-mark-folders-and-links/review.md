<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: list-mark-folders-and-links

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 8 of 8 cases pass.

## Findings

1. Truth, fixed: the Solution promised a mark after each name that is not a plain file. An executable file is a plain file and is meant to get an asterisk on Linux and macOS. The sentence now promises a slash after folders, which the cases prove.
2. Reader, fixed: a paragraph says what `mklink` and `ln` do in PowerShell and Git Bash.
3. Settled after the review: on Linux the asterisk appears. The recipe now says so, with a case for Linux and macOS.

2026-12-27, preview.4: with one name to a line and in a tree, a link now shows `->` and its target instead of an at sign, as in eza; the cases and the Discussion follow. Columns still show the at sign.
