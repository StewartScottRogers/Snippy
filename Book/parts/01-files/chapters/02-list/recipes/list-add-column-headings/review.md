<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: list-add-column-headings

Verdict: accept

Reviewed by an AI that did not write it, against the 14 items of REVIEW.md, on 2026-12-28. Verified against Snippy.Snip 0.1.0-preview.4: every case that applies passes on Windows and, in a Linux container, on Linux. macOS has not been run. The recipe has 11 cases.

## Findings

1. Truth, fixed: `Size` was said to be rounded; no case here shows rounding, so the words are gone.
2. Truth, fixed: that `-h` is not help had no case. Added `h-is-not-help`.
3. Truth, fixed: the archive letter `a` was claimed but the Windows pattern accepted any letter. The pattern now requires it.
4. Reader, fixed: the sentence about `-1` could not be parsed. Rewritten and the paragraph split.
