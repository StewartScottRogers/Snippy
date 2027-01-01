<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: csv-show-as-a-table

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 11 of 11 cases pass.

## Findings

1. Truth (4), fixed: the pattern for rounded numbers let any characters and widths pass. It now fixes the whole table and allows only the ellipsis to vary, because the test may decode that character differently on Windows.
2. Truth, fixed: the claim said 3.14159 is cut; it is rounded, to 3.142.
3. Reader, fixed: dates are rewritten too. The fixture, two cases and the prose now show it.
4. Reader: a value that holds a bar is not escaped, so such a table breaks when pasted into Markdown. It has no case and is not in the prose.

## Review of 2027-01-01: `--no-leading-zeroes`, `--no-number-ellipsis`

Verdict: accept (no findings)

Reviewed by an AI that did not write it, against REVIEW.md. 13 of 13 cases pass on Windows against Snippy.Snip 0.1.0-preview.6. Linux and macOS have not been run.

Snippy Lane Reviewer
