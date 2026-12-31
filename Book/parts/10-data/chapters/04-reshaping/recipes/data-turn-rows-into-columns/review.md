<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: data-turn-rows-into-columns

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 13 of 13 cases pass.

## Findings

1. Truth, fixed: the recipe said a missing month stops the output with exit 1. If the first item lacks the last month, the next row is longer than the heading and the exit code is 0. Said in the prose, with two cases.
