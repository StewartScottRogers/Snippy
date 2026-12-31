<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: search-write-results-for-a-program

Verdict: accept

Reviewed by an AI that did not write it, against `REVIEW.md`, on 2026-12-28. Verified on Windows against Snip 0.1.0-preview.6: 6 of 6 cases that run here pass. Linux and macOS not run in this review.

## Findings

1. Fixed, proof: the `--no-line-number` case passed without the option, since numbers are already off through a pipe. It now turns them off under `--vimgrep`.
2. Fixed, truth (4): added a case for a line with two matches, which is written twice.
3. Fixed, reader (13, 14): split a long paragraph and pointed to the JSON recipe.

Accepted by the author on 2026-12-29.
