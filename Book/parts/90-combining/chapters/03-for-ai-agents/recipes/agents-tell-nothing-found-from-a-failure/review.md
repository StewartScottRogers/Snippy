<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: agents-tell-nothing-found-from-a-failure

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 13 of 13 cases pass.

## Findings

1. Truth, fixed: the table left out exit code 1 of `snip json -e`, for a last result of `null` or `false`. An agent that asks for a field that is not there meets it at once. The table, the text and a case are added.
2. Truth, fixed: exit code 3 for `snip json` and 2 for `snip find` were in the table without a case. Both have one.

## Review of the extension, 2027-01-01

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2027-01-01. Verified on Windows against the pinned packages: 13 of 13 cases that run there pass. Linux and macOS have not been run.

`--show-errors`: the new case is for Linux and macOS only and has not been run anywhere.

Snippy Lane Reviewer
