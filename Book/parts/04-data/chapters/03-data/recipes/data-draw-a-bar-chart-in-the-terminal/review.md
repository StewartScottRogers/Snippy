<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: data-draw-a-bar-chart-in-the-terminal

Verdict: accept, with the findings below fixed or noted

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-28. Verified on Windows against Snip 0.1.0-preview.5: 5 of 5 cases pass. Linux and macOS were not run in this review.

## Findings

1. Truth (5): `#` marks a value at or past either end, not only one beyond the top: `-5` and `0` print a lone `#`, and `100` ends in `#`. Fixed, with case `at-the-ends-of-the-scale`.
2. Truth (4): keeping the number with another verb had no case. The sentence now names `put`; added `keeping-the-number`.

Accepted by the author on 2026-12-28.
