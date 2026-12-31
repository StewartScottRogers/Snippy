<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: data-skip-comment-lines

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 10 of 10 cases pass.

## Findings

1. No findings.

2026-12-27, Snip 0.1.0-preview.4: with `--csv` a comment mark longer than one character is now refused, as Miller 6.24.0 does. `"# "` is shown with `--icsvlite`. `--pass-comments` now keeps comments in place with `cat`; text and cases follow.
