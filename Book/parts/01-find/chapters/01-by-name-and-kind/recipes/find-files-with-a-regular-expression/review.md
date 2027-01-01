<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-files-with-a-regular-expression

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 12 of 12 cases pass.

## Findings

1. Truth, fixed: the recipe did not say when capitals count. A fixture now has them, and a sentence and a case show both sides: small letters match capitals, a capital in the pattern makes the case count.

2026-12-27, preview.4: a pattern with a `/` is now refused with exit 1, as in fd, not answered with nothing; `--full-path` is now ported and has a case.

## Review of the extension, 2027-01-01

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2027-01-01. Verified on Windows against the pinned packages: 14 of 14 cases that run there pass. Linux and macOS have not been run.

Path length: `-H -I` added so that hidden and ignored files are measured.

Snippy Lane Reviewer

## Review of the audit changes, 2027-01-01

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2027-01-01. 15 of 15 cases that run on Windows pass against the pinned snip 0.1.0-preview.6. Linux and macOS have not been run.

No findings.

Snippy Lane Reviewer
