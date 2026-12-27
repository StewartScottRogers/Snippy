<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: csv-remove-empty-columns-and-rows

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-27. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 7 of 7 cases pass.

## Findings

1. Reader, fixed: `csvclean` was said to name the empty columns, but here the column has no name and the report is a `csvcut -C` option by number. Reworded.
