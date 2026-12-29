<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: csv-write-a-table-definition-for-a-file

Verdict: accept (minor findings, fixed by the reviewer)

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-29. Verified on Windows against Snippy.Snip 0.1.0-preview.6: 10 of 10 cases pass. Linux and macOS have not been run.

## Findings

1. Truth (5), fixed: `--unique-constraint` with several columns means the combination, not each column (`unique-together`).
2. Truth (4), fixed: length from the longest value had no case that could tell (`length-from-the-longest`); the MySQL wording for `--no-constraints` was muddled.
3. Reader (1), fixed: says how to keep the leading zeros (`zeros-kept`) and where to go to fill the table. CSV spelled out.

Accepted by the author on 2026-12-29.
