<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: pipelines-turn-a-query-into-a-table

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 8 of 8 cases pass.

## Findings

1. Truth, fixed: without `-I`, order `1004` becomes `1,004` and `007` becomes `7`. The text spoke only of decimals. A case is added.
2. Truth, fixed: with a missing file `csvlook` still draws an empty table. The case did not look at the output; it does now, and the text says so.
3. Truth, fixed: Windows PowerShell 5.1 turns accented letters into question marks in a pipe, with no message. A warning is added. No case can show it; tried by hand in 5.1 and 7.6.6.
