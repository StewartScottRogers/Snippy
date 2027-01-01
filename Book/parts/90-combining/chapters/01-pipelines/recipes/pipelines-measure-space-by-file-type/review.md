<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: pipelines-measure-space-by-file-type

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 8 of 8 cases pass.

## Findings

1. Truth, fixed: `snip find -e` was offered for the names behind a line, but it leaves out hidden and ignored files, which `snip disk` measures. It is now `snip find -H -I -e`, with a case for each command.
2. Truth, fixed: `dsize` was said to be a little more than the length. On Windows the scan gives the same number for both, and a case shows it. The statement for Linux and macOS was not checked here.

## Review of the extension, 2027-01-01

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2027-01-01. Verified on Windows against the pinned packages: 9 of 9 cases that run there pass. Linux and macOS have not been run.

Count of each type: no findings.

Snippy Lane Reviewer
