<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: pipelines-search-one-column-of-a-csv

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 9 of 9 cases pass.

## Findings

1. Truth, fixed: Windows PowerShell 5.1 turns accented letters into question marks in a pipe, with no message. A warning is added. No case can show it; tried by hand in 5.1 and 7.6.6.
2. Not a repeat of fuzzy-search-one-column, which sends readers with quoted commas elsewhere. This recipe is that elsewhere.
