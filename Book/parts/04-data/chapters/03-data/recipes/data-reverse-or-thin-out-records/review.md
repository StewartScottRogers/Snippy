<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: data-reverse-or-thin-out-records

Verdict: accept, with the findings below fixed or noted

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-28. Verified on Windows against Snip 0.1.0-preview.5: 6 of 6 cases pass. Linux and macOS were not run in this review.

## Findings

1. Truth (5): "records left over give nothing" is false with `-b`, which prints the first record of an unfinished batch. Fixed, with case `first-of-an-unfinished-batch`.
2. Machine: `--icsv` and `--ocsv` were listed and explained but not used. Removed.

Accepted by the author on 2026-12-28.
