<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: disk-read-what-an-exported-scan-holds

Verdict: accept

Reviewed by an AI that did not write it, against all 14 items of `REVIEW.md`, on 2026-12-28. Verified against Snippy.Snip 0.1.0-preview.4 on Windows: 10 of 10 cases pass. The same cases were also run on Linux, in a .NET SDK container, and passed; macOS has not run them.

## Findings

1. Fixed, truth (4): "the order of the entries is the scan's, not by size" had no case. It is now advice not to count on the order.
