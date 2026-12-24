<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: duplicates-print-a-heading-a-script-can-read

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 10 of 10 cases pass.

## Findings

1. Truth, fixed: the patterns for an empty heading and for `-e` accepted any photo. They now require the right names.
2. Reader: `-f ""` fails in Windows PowerShell 5.1, which drops empty text. The recipe advises against an empty heading, so nothing is added. The Solution works there.
