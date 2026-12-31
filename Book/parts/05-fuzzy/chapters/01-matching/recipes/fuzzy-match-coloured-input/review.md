<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: fuzzy-match-coloured-input

Verdict: accept

Reviewed by an AI that did not write it, against all 14 items of `REVIEW.md`, on 2026-12-28. Verified against Snippy.Snip 0.1.0-preview.4 on Windows: 7 of 7 cases pass. The same cases were also run on Linux, in a .NET SDK container, and passed; macOS has not run them.

## Findings

1. Fixed, truth (5): "a coloured line starts and ends with a code" holds for the default colours only. With `LS_COLORS` set and no entry for `.md`, the name is printed plain and `.md$` matches without `--ansi`. The Discussion and the two claims now say so. The cases that rely on the default colours assume `LS_COLORS` is unset where they run.
