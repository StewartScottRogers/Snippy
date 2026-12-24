<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: view-remove-colour-codes-from-a-log

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 10 of 10 cases pass.

## Findings

1. Truth, fixed: `--decorations always` was said to be needed in a pipe or a file only. At a terminal the codes stay without it too, checked in a Windows pseudo-console.
2. Reader, fixed: a pointer for consoles that show the `␛` mark as `?`.
3. Machine, fixed: the case id `a-value-is-needed` tested an unknown value. It is now `an-unknown-value-fails`.
