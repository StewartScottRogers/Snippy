<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: duplicates-compare-two-folders

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 8 of 8 cases pass.

## Findings

1. Truth, fixed: the case on a missing folder claimed that the other one is searched, and expected no output, which proved nothing. It now searches the folder that has a pair.
2. Reader, fixed: a sentence and a case are added for one folder inside the other. It is searched once, so no file is offered for deletion as its own copy.
3. Checked by running: linked files and linked folders are skipped with `-r`, so a link is not reported as a copy either.
