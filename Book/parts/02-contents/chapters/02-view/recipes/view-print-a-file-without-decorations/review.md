<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: view-print-a-file-without-decorations

Verdict: accept

Reviewed by an AI that did not write it, against all 14 items of REVIEW.md, on 2026-12-28. Verified on Windows against Snippy.Snip 0.1.0-preview.4: 10 of 10 cases pass. 3 more are for Linux and macOS and were skipped. The Linux cases were also run by hand in a .NET software development kit container with the same package, and pass. macOS waits for CI.

## Findings

1. Truth, fixed: "-pp alone does not take colour away" had no case for -pp alone; added one for each shell.
2. Claims, fixed: the settings-file cases claimed line numbers and colour but matched only an escape code; they now match the coloured number 1.
3. Reader, fixed: the Discussion now says a terminal adds a frame and numbers, so the options matter there.
