<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: data-read-key-value-log-lines

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 12 of 12 cases pass.

## Findings

1. Truth, fixed: logs often write `ms=5ms`. That is a word, ranks above every number, and passes `$ms > 100` in silence. A warning, a way to take the unit off, and two cases are added.
