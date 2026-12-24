<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-and-run-one-command-on-all-files

Verdict: accept

Reviewed by an AI that did not write it, against `REVIEW.md`, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 10 of 10 cases pass.

## Findings

1. Fixed, reader: nothing warned that a command that changes or deletes files gets all of them at once. The Discussion now says to run the search alone first.
2. Truth (4): the split of a long list is quoted from the help, and its case checks the help. A probe with 1500 files on Windows was split into runs of about 110 files.
