<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: duplicates-compare-byte-by-byte

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 12 of 12 cases pass.

## Findings

1. Truth, fixed: one file named in two ways is reported as two identical files. A reader about to delete one would lose both. A warning, `-p`, and three cases are added.
2. Reader, fixed: `-e` was offered with no advice to read its list before deleting. The advice is added.
3. Truth, fixed: the pattern for `-d sha256` accepted any two names. It now requires the right pair.
