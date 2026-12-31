<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: data-read-json-inside-a-field

Verdict: accept, with the findings below fixed or noted

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-28. Verified on Windows against Snip 0.1.0-preview.5: 6 of 6 cases pass. Linux and macOS were not run in this review.

## Findings

1. Fitness (3) and Truth (5): the CSV case used `head -n 1` without saying why. With both records, CSV output stops with a `schema change` error. Added the warning and case `mixed-records-to-csv`.
2. Reader: without `-k`, the bare `(error)` makes the output invalid JSON. Now said.

Accepted by the author on 2026-12-28.
