<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: search-choose-files-with-a-glob

Verdict: accept

Reviewed by an AI that did not write it, against all 14 items of `REVIEW.md`, on 2026-12-28. Verified on Windows against the pinned Snippy.Snip: 9 of 10 cases pass, 1 for Linux and macOS only skipped. Linux and macOS have not run it.

## Findings

1. Fixed, fitness (1), reader: the Solution writes `"!*.min.js"` in double quotes, which an interactive `bash` reads as history expansion. The Solution sentence now says to use single quotes there, and the Discussion says why. The Solution keeps double quotes so that one command also runs in the Command Prompt.
2. Fixed, truth (4): `project/vendor/**` was advised with no case. Added `path-from-the-working-folder`.
3. Fixed, truth (5): `!vendor` leaves a folder out "wherever it is" went past the case; reworded.

## Review of the extension, 2027-01-01

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2027-01-01. Verified on Windows against the pinned packages: 12 of 12 cases that run there pass. Linux and macOS have not been run.

Build and test instructions: no findings.

Snippy Lane Reviewer
