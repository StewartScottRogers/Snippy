<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: diff-check-that-two-files-are-identical

Verdict: accept

Reviewed by an AI that did not write it, against `REVIEW.md`, on 2027-01-01. Verified on Linux, macOS and Windows against Snip 0.1.0-preview.11 (run 53257448304): its 11 cases pass or, where a case names other systems, are skipped.

## Findings

1. Truth (4), fixed: `--report-identical-files` was run only on files that differ, where it changes nothing. The case is split, one for `--brief` and one for the long option on matching files.

Snippy Lane Reviewer
