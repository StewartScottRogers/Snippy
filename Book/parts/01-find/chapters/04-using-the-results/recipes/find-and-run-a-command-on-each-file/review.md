<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-and-run-a-command-on-each-file

Verdict: accept

Reviewed by an AI that did not write it, against `REVIEW.md`, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 10 of 10 cases pass.

## Findings

1. Fixed, truth (5): the case for "the others still go ahead" ran side by side, so it did not show that a run follows a failure. It now has `-j 1`, and the file that fails comes first.
2. Reader: the quotes round `"{}"` are needed. Bare braces failed in PowerShell 7 and in Windows PowerShell 5.1.
