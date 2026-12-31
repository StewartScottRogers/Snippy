<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: csv-convert-a-fixed-width-file

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 9 of 9 cases pass.

## Findings

1. Truth (4), confirmed: counting from 0 or 1 depends on the first row of the schema alone. Schemas that start at 1, 0, 6 and 15 have cases, and the silent shift by one place is warned about.
2. Nothing was changed.
