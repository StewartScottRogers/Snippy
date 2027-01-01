<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: csv-summarise-the-columns

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 10 of 10 cases pass.

## Findings

1. Truth (4), fixed: that empty values are left out of the calculations was shown only for a date column, by its label. A case now takes the mean of a column with an empty value and an `N/A`.
2. Reader, fixed: the mean is rounded to three decimals, and the prose now says so.

## Review of 2027-01-01: the remaining `csvstat` options

Verdict: accept (no findings)

Reviewed by an AI that did not write it, against REVIEW.md. 18 of 18 cases pass on Windows against Snippy.Snip 0.1.0-preview.6. Linux and macOS have not been run.

Snippy Lane Reviewer
