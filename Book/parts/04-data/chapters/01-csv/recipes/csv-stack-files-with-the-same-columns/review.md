<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: csv-stack-files-with-the-same-columns

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 8 of 8 cases pass.

## Findings

1. Reader, fixed: a reader with twelve files will try `*.csv`. The Discussion now says that it works on Linux and macOS, in alphabetical order, and not on Windows.
2. Truth (4): that paragraph is about the shell and has no case. On Windows the unexpanded name ends `snip` in an unhandled exception, a fault to report.
