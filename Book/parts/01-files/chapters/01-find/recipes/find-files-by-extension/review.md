<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-files-by-extension

Verdict: accept

Reviewed by an AI that did not write it, against `REVIEW.md`, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 10 of 10 cases pass.

## Findings

1. Fixed, truth (5): a folder whose name ends in the extension is listed too. Added with cases, and `--type f` to leave it out.
2. Fixed, fitness (1): the Problem says "every file", and hidden and ignored files were left out without a word. Added with cases.
3. Reader: the comma list was checked in PowerShell 7 and Windows PowerShell 5.1, which pass it on whole, as the prose says.
