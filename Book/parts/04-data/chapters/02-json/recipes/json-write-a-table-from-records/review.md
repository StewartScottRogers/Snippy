<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: json-write-a-table-from-records

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 10 of 10 cases pass.

## Findings

1. Truth, fixed: a line break inside a text is printed as one by `@csv`, so a record can take two lines. Said, with a case.
2. Truth, fixed: numbers were said to stay as written. That holds for `10.50` but not for `1e2`, which is printed as `1E+2`, so the text claims only the first.
