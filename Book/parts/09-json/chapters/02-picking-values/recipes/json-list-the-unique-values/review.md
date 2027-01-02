<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: json-list-the-unique-values

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 10 of 10 cases pass.

## Findings

1. Truth, fixed: `ascii_downcase` was said to put all letters in small ones. It changes A to Z only. Said, with a case on accented letters.
2. Reader, fixed: the filter in `file-order.jq` was harder than it need be and was not explained. It is shorter and explained.

## Review of the preview.11 changes, 2027-01-01

Verdict: accept

Reviewed by an AI that did not write the change, against REVIEW.md. Read and `lint.py` only: nothing was built or run on this computer.

No findings.

The long-number sentence agrees with case `long-numbers`.

Snippy Lane Reviewer
