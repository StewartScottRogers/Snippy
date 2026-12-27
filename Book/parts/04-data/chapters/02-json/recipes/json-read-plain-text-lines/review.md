<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: json-read-plain-text-lines

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-27. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 11 of 11 cases pass.

## Findings

1. Truth, fixed: what `-n` prevents and saving with `>` had no case. Added `without-n` and `to-a-file`.
2. Portability, fixed: a file that begins with a byte order mark keeps it on the first item. Said, with `byte-order-mark`.
