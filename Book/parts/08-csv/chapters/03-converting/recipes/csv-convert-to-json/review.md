<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: csv-convert-to-json

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 11 of 11 cases pass.

## Findings

1. Truth, fixed: numbers of 17 digits are silently rounded, and two different account numbers come out the same. A warning and a case are added.
2. Truth, fixed: a column of only 1 and 0 becomes `true` and `false`. Added to the same case and to the prose.

## Review of 2027-01-01: `--no-leading-zeroes` with `in2csv`

Verdict: accept (no findings)

Reviewed by an AI that did not write it, against REVIEW.md. 12 of 12 cases pass on Windows against Snippy.Snip 0.1.0-preview.6. Linux and macOS have not been run.

Snippy Lane Reviewer
