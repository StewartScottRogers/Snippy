<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: search-show-lines-around-a-match

Verdict: accept

Reviewed by an AI that did not write it, against `REVIEW.md`, on 2026-12-28. Verified on Windows against the pinned Snippy.Snip: 10 of 10 cases pass. Linux and macOS have not run it.

## Findings

1. Fixed, truth (4): "groups that touch" was tested only by overlapping ones, and `-B` overriding `-C` not at all. Added `touching` and `c-and-b`.
2. Fixed, truth (5): "an error's cause is usually in one direction" had no support; reworded.
3. Fixed, machine (11): the Problem did not name what is wanted.
