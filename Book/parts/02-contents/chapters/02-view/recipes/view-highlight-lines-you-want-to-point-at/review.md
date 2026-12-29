<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: view-highlight-lines-you-want-to-point-at

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-29. Verified on Windows against snip 0.1.0-preview.6: 4 of 4 cases that run on Windows pass. Linux and macOS were not run in this review. Not yet accepted by the author.

## Findings

1. Truth, fixed: the highlight was called darker, which depends on the theme and the terminal. It is a background of its own.
2. Fitness, fixed: `--color always` is there so that the codes show. The text says that a terminal does not need it; this follows <<bat>> and has no case, since a case has no terminal.
3. When not to use, fixed: points to view-the-lines-around-a-line.

2026-12-29, later: three cases expected the 24-bit colour codes that `snip view` writes only when `COLORTERM` says the terminal takes them. With it unset they failed, and the first review missed this. They now match either kind of code. 5 of 5 cases pass on Windows with `COLORTERM` set and unset.

Accepted by the author on 2026-12-29.
