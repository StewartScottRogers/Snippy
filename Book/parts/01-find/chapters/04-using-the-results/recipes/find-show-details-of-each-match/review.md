<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-show-details-of-each-match

Verdict: accept

Reviewed by an AI that did not write it, against `REVIEW.md`, on 2027-01-01. Verified on Windows against Snip 0.1.0-preview.6. Linux and macOS not run in this review.

`--list-details` is proved by `solution`, which fails if the option does nothing.

## Findings

1. Fixed, truth (4): no case failed if `--batch-size` did nothing, since `one-run-for-each-batch` prints the same either way. Added `each-run-lines-up-alone`, for Linux and Windows, where GNU `ls` pads a column only to the widest value of one run.
2. Fixed, truth (5): the paragraph on `--batch-size` now says what that case shows.

`windows-needs-ls` takes `ls` away by cutting `PATH` down to the folder of `snip` and System32.

Snippy Lane Reviewer
