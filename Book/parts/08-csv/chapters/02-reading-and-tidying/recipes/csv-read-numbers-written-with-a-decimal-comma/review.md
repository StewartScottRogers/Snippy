<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: csv-read-numbers-written-with-a-decimal-comma

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-27. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 9 of 9 cases pass.

## Findings

1. Fitness, fixed: a file of one column of decimal commas fails, because the delimiter cannot be detected and the comma is taken for it. Said, with `-d ";"` and two cases.
2. Reader, fixed: `csvstat` answers `1,244` in the English style even with `-L de_DE`, which a European reader could take for one and a quarter. Said.

## Review of 2027-01-01: `-L` for four more tools

Verdict: accept (no findings)

Reviewed by an AI that did not write it, against REVIEW.md. 13 of 13 cases pass on Windows against Snippy.Snip 0.1.0-preview.6. Linux and macOS have not been run.

Snippy Lane Reviewer
