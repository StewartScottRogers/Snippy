<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: data-format-all-numbers

Verdict: accept, with the findings below fixed or noted

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-28. Verified on Windows against Snip 0.1.0-preview.5: 5 of 5 cases pass. Linux and macOS were not run in this review.

## Findings

1. Fitness (1): the Problem included the whole number `2`, which the Solution leaves as it is. Reworded to the two decimal prices.
2. Truth (5): the advice to cut the wanted fields first would have dropped the other columns. Replaced with `put` and `fmtnum`, case `one-column-only`.
3. Truth (4): added `identifiers-are-rewritten`.

Accepted by the author on 2026-12-28.
