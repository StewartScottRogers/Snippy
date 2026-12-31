<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: json-round-and-convert-numbers

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-27. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 12 of 12 cases pass.

## Findings

1. Truth, fixed: that `round` takes no argument had no case. Added `no-places` (exit 3).
2. Reader, fixed: rounding to places by scaling did not warn that a half can go either way (1.005 gives 1, 2.675 gives 2.68). Said, with `binary-halves`.
3. Truth, fixed: "there is no function that pads" claimed more than any case could show. Reworded.
