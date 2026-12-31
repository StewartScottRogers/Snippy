<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: data-change-upper-and-lower-case

Verdict: accept, with the findings below fixed or noted

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-28. Verified on Windows against Snip 0.1.0-preview.5: 7 of 7 cases pass. Linux and macOS were not run in this review.

## Findings

1. Truth (5): "Title case is a rule about spaces" is false: a letter after a hyphen or a digit is capitalised too (`Mary-Jane`, `3Rd`). Fixed, with case `a-letter-after-a-digit`.
2. Truth (4): that both names and values change without `-v` or `-k` had no case. Added `headings-change-too`.
3. Truth (6): `-s` also lowers the rest of the value; now said.

Accepted by the author on 2026-12-28.
