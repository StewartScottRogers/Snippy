<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: view-a-file-with-line-numbers

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 8 of 8 cases pass.

## Findings

1. Truth, fixed: the recipe said a terminal "may" show more. Checked in a Windows pseudo-console: this version prints the same plain text there. The Discussion now says so, and that bat does otherwise.


2026-12-28, preview.4: the Discussion said a terminal shows plain text with no numbers or frame. That was true of 0.1.0-preview.2 and is not of preview.4, which draws a grid, the file name and line numbers at a terminal (checked in a Windows pseudo-console, and in `BatSettings.cs` at Snip commit c38683c4). The paragraph is rewritten and the `without-n` claim now says it is about a pipe. 8 of 8 cases pass on Windows.
