<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: data-remove-empty-fields-and-records

Verdict: accept, with the findings below fixed or noted

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-28. Verified on Windows against Snip 0.1.0-preview.5: 6 of 6 cases pass. Linux and macOS were not run in this review.

## Findings

1. Truth (4): `-s` had no case. Added `another-filler`.
2. Truth (5): "not in CSV" did not say what happens. It can stop with a `schema change` error (case `sparsify-to-csv`), or write a row wider than the heading and exit 0 (case `a-row-wider-than-the-heading`). The second looks like a fault in the program; the author may want it filed.

Accepted by the author on 2026-12-28.
