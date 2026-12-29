<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: csv-load-a-file-into-a-database

Verdict: accept (minor findings, fixed by the reviewer)

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-29. Verified on Windows against Snippy.Snip 0.1.0-preview.6: 14 of 14 cases pass. Linux and macOS have not been run.

## Findings

1. Truth (4), fixed: `OR REPLACE` had no case; `replace-repeats` added. "Other kinds of database are refused" rested on PostgreSQL alone; MySQL added and the sentence narrowed.
2. Coverage, fixed: `--engine-option` and `-v` have visible effects; exclusions removed, cases added.
3. When not (13), fixed; CSV spelled out (9).

Accepted by the author on 2026-12-29.
