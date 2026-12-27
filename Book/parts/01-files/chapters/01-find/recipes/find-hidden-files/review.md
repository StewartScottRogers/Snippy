<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-hidden-files

Verdict: accept

Reviewed by an AI that did not write it, against `REVIEW.md`, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 11 of 11 cases pass.

## Findings

1. Fixed, truth (5): on Windows a file with the hidden attribute is left out too, whatever its name. Added with two cases for Windows only.

2026-12-27, preview.4: on Linux and macOS the exact hidden name without --hidden now exits 1 with a hint, as in fd; the claim is split by system.
