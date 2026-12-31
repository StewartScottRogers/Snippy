<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: disk-get-sizes-in-exact-bytes

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 10 of 10 cases pass. Linux and macOS were not run in this review.

## Findings

1. Fixed, Truth (5): the prose said that without `-a` the sizes are the space taken on disk. On Windows they are not: gdu, and `snip` with it, reports the length either way. The prose says so now, and a Windows case shows it.
2. Fixed, Truth (5): with `-a`, a folder in which nothing is counted shows 512, a number a script would add up. The recipe did not say so. A case and a paragraph were added.
3. Fixed, Truth (4): the prose did not say what happens without `-n` in a terminal. It now says the command exits 2 there. Checked by hand in a console window; the case uses `--interactive`, since a case has no terminal.

2026-12-27, preview.4: gdu's terminal screen is now ported, so the case `the-screen-is-not-ported` is removed (it hung) and the text says what `-n` is for. The screen itself is not tested.
