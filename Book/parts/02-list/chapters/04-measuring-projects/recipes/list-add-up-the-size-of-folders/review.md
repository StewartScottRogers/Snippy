<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: list-add-up-the-size-of-folders

Verdict: accept

Reviewed by an AI that did not write it, against `REVIEW.md`, on 2026-12-28. Verified on Windows against Snip 0.1.0-preview.6: 3 of 3 cases that run here pass. Linux and macOS not run in this review.

## Findings

1. Fixed, proof (3): `-B` changed nothing at these sizes. Removed it.
2. Fixed, truth (4): `--blocksize` had no case, and on Windows it added nothing in a trial. Removed the paragraph. This may be a program fault or a limit to document.
3. Fixed, reader: the Solution now says it is for Linux and macOS, with a Windows case for `snip disk` and a pointer to the disk recipes.
4. Check on Linux and macOS: the solution case expects 22 bytes for `data`, which this review could not run.

Accepted by the author on 2026-12-29.
