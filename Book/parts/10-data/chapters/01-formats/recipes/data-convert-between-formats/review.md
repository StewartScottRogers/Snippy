<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: data-convert-between-formats

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 12 of 12 cases pass. Linux and macOS were not run in this review.

## Findings

1. Fixed, Truth (5): the prose implied that uneven JSON records always stop the CSV output. A record with an extra last field does not: its row is longer than the heading, and the exit code is 0. One that lacks the last field gets an empty cell. Both are now in a case and in the Discussion.
2. Fixed: the claim of `uneven-records-fail` was too wide, and now names the difference that stops the output.
