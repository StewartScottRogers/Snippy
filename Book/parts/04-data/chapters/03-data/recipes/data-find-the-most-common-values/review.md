<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: data-find-the-most-common-values

Verdict: accept, with the findings below fixed or noted

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-28. Verified on Windows against Snip 0.1.0-preview.5: 6 of 6 cases pass. Linux and macOS were not run in this review.

## Findings

1. Fitness (1): the title and the index task ask for the least common values too; the Problem named only the most. Fixed.
2. Truth (4): "Both stop after ten values" had no case. Added `ten-values-by-default` (it runs `most-frequent`; `least-frequent` was run by hand with the same limit).

Accepted by the author on 2026-12-28.
