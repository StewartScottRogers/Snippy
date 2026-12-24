<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: json-pretty-print-a-file

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 10 of 10 cases pass.

## Findings

1. Truth, fixed: the Discussion said that only the layout changes. A number written `1e2` is printed as `1E+2`, and `\u00eb` as the letter. Said, with a case.
2. Reader, fixed: for comparing two documents the reader is now sent to json-compare-two-files.
