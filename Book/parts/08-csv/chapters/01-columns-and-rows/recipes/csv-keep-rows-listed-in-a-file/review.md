<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: csv-keep-rows-listed-in-a-file

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 9 of 9 cases pass.

## Findings

1. Truth, fixed: a list that starts with a byte-order mark loses its first value, and the exit code is 0. A paragraph and a case are added. The case makes the mark with `csvformat -E --add-bom`; those two options serve the test only, so they are not in `snip-options`.
