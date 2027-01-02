<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: json-compare-two-files

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 13 of 13 cases pass.

## Findings

1. Truth, fixed: `differences.jq` printed nothing for an empty object against an empty list, or two different single values. It now includes the document itself, with a case.
2. Truth, fixed: the recipe left the reader of long numbers with no way out. A comparison line by line does see the difference; a case shows that the digits are kept.

## Review of the preview.11 changes, 2027-01-01

Verdict: accept

Reviewed by an AI that did not write the change, against REVIEW.md. Read and `lint.py` only: nothing was built or run on this computer.

No findings.

The long-number sentence agrees with case `long-numbers`.

Snippy Lane Reviewer
