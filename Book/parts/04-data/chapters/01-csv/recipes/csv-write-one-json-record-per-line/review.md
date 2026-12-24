<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: csv-write-one-json-record-per-line

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 11 of 11 cases pass.

## Findings

1. Truth, fixed: whole numbers come out as `1001.0`, which the Solution's output shows and the Discussion did not mention. A paragraph is added.
2. Truth, fixed: 1 and 0 become `true` and `false` only in a column that holds nothing else. The sentence and the claim now say so.
3. Reader, fixed: nothing said how to keep the result, or that `>` in Windows PowerShell 5.1 writes UTF-16. Both are added.
