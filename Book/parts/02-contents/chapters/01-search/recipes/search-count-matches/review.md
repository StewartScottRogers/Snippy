<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: search-count-matches

Verdict: accept

Reviewed by an AI that did not write it, against `REVIEW.md`, on 2026-12-28. Verified on Windows against the pinned Snippy.Snip: 7 of 7 cases pass. Linux and macOS have not run it.

## Findings

1. Fixed, fitness (1): the Problem asked how often a text occurs, but `-c` counts lines, not occurrences. It now asks for the number of lines in each file.
2. Fixed, fitness (3): the Solution sentence now says what `--sort path` is for.
