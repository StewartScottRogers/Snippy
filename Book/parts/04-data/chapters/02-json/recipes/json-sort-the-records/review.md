<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: json-sort-the-records

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 12 of 12 cases pass.

## Findings

1. Truth, fixed: `ascii_downcase` was said to ignore the difference between capital and small letters. It does so for A to Z only. Said, with a case on accented letters.
2. Truth, fixed: `tonumber` exits 5 when a record lacks the field. Said, with a case.
3. Machine, fixed: the case for a result kept as a list repeated what the other cases show, and is folded into the one for `reverse`.
