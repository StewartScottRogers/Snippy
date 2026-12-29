<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: csv-query-a-file-with-sql

Verdict: accept (minor findings, fixed by the reviewer)

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-29. Verified on Windows against Snippy.Snip 0.1.0-preview.6: 27 of 27 cases pass. Linux and macOS have not been run.

## Findings

1. Truth (5), fixed: `--tables` was said to be needed for a hyphenated or digit-led name; double quotes in the query work too. Case `a-name-in-quotes`.
2. Truth (4), fixed: `007` prints as `7.0`, not 7. The last-result claim had only one result to choose from; `two-statements` now has two.
3. Coverage, fixed: the `csvsql` input options were excluded although a test shows each. Cases and Discussion added.
4. When not (13), fixed: points to loading and joining. CSV spelled out (9).

Accepted by the author on 2026-12-29.
