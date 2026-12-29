<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: csv-export-a-query-from-a-database

Verdict: accept (minor findings, fixed by the reviewer)

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-29. Verified on Windows against Snippy.Snip 0.1.0-preview.6: 11 of 11 cases pass. Linux and macOS have not been run.

## Findings

1. Fitness (1), fixed: nothing showed the result saved as a file (`into-a-file`).
2. Coverage, fixed: the reasons for excluding `-e`, `--engine-option`, `--execution-option` and `-v` were wrong; each has a case now.
3. Noted: snip 0.1.0-preview.6 ignores an unknown `--execution-option` name without a word, so the prose claims only the refusals tested.
4. When not (13), fixed; CSV spelled out (9).

Accepted by the author on 2026-12-29.
