<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: search-across-lines

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-28. Verified on Windows against Snippy.Snip 0.1.0-preview.5: 14 of 14 cases pass. Linux and macOS were not run.

## Findings

1. Truth, fixed: the size limit was attributed to `snip`'s help. `snip search --help` prints ripgrep 16.0.0's text, which gives none. The limit is in `snip`'s AI help source at v0.1.0-preview.5 (1,073,741,791 bytes), so the sentence now states it without naming the help. No case makes a file that large.

## Review of the extension, 2027-01-01

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2027-01-01. Verified on Windows against the pinned packages: 15 of 15 cases that run there pass. Linux and macOS have not been run.

Signature over several lines: no findings.

Snippy Lane Reviewer
