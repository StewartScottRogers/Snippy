<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: data-get-medians-and-percentiles

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 13 of 13 cases pass.

## Findings

1. Truth, fixed: numbers in quotation marks in JSON rank as words, so a 95th percentile can come out as the smallest value, with exit code 0. A warning and two cases are added.
