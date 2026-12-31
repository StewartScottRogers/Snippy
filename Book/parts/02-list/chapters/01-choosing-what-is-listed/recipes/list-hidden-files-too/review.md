<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: list-hidden-files-too

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 9 of 9 cases pass.

## Findings

1. Truth, fixed: the Windows case for `-a` leaned on the case before it to hide the file, and would have passed with a file that was not hidden. It now hides its own.

Accepted by the author on 2026-12-29.
