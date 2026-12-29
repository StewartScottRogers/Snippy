<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: search-see-which-files-would-be-searched

Verdict: accept

Reviewed by an AI that did not write it, against `REVIEW.md`, on 2026-12-28. Verified on Windows against Snip 0.1.0-preview.6: 7 of 7 cases that run here pass. Linux and macOS not run in this review.

## Findings

1. Fixed, truth (4): hidden and ignored files, and the limit applying to a search, had no cases. Added them.
2. Fixed, misleading: a listed file need not give a match. A binary file is listed and a search of the folder prints nothing from it. Said so, with two cases.
3. The claim that `--max-depth` narrows a search in the same way has no search case of its own; it rests on the shared option.

Accepted by the author on 2026-12-29.
