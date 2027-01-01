<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: csv-number-the-rows

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 12 of 12 cases pass.

## Findings

1. Truth, fixed: the Discussion promised that the old order can be restored, and advised `-I` in the same paragraph. Sorted by `line_number` with `-I`, 10 comes before 2. The paragraph now gives `--no-leading-zeroes` and says that dates are still rewritten; two cases are added.
2. Machine, fixed: the case `back-in-order` sorted by customer and restored nothing. It is now `sorted-by-customer`, and `back-in-order` restores the order.

## Review of 2027-01-01: `-l` for five more tools; `csvjson` and `csvstat` add nothing

Verdict: accept (minor findings, fixed by the reviewer)

Reviewed by an AI that did not write it, against REVIEW.md. 20 of 20 cases pass on Windows against Snippy.Snip 0.1.0-preview.6. Linux and macOS have not been run.

1. Truth (4), fixed: that `csvjson` and `csvstat` accept `-l` and add nothing had no case. Two added.

Snippy Lane Reviewer
