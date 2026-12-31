<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: disk-skip-what-git-ignores

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 14 of 14 cases pass.

## Findings

1. Fitness, fixed: the Problem asks for the size of the project, and the Solution printed a list. It now prints the total, fixed at 582 bytes. The list is a case.
2. Truth, fixed: a folder in which nothing is left counts 512 bytes. In a probe the total was 2.5 KiB instead of 465 bytes. `--min-size 1` is in the Solution, with a fixture and a case that show why.
3. Truth, fixed: the recipe did not say plainly that `snip disk` does not follow an ignore file as Git does. It now begins with that, and names the differences: rules for files, a slash in the middle, ignore files further down, and files already committed.
4. Truth, fixed: a rule such as `draft-*` was said to match nothing. It does leave out folders. Corrected, with a case.

2026-12-27, preview.4: gdu's terminal screen is now ported, so the case `the-screen-is-not-ported` is removed (it hung) and the text says what `-n` is for. The screen itself is not tested.
