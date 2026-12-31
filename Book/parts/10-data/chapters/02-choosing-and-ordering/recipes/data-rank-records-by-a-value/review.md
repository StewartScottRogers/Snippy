<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: data-rank-records-by-a-value

Verdict: accept, with the findings below fixed or noted

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-28. Verified on Windows against Snip 0.1.0-preview.5: 5 of 5 cases pass. Linux and macOS were not run in this review.

## Findings

1. Fitness (1): the Problem asked for first, second and third without losing the order of the file, but the largest-first answer sorted the file. Added case `largest-first-in-file-order` (rank the negative, then `cut`) and reworded the Problem.
2. Reader: the sentence about competition ranking could not be read and its example did not match the data. Rewritten.
3. Truth (4): wrong ranks from `--sorted` on unsorted records had no case. Added `sorted-promised-but-not-true`.

Accepted by the author on 2026-12-28.
