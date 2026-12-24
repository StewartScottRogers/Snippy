<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: pipelines-find-lines-that-contain-a-word

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 16 of 16 cases pass.

## Findings

1. Truth, fixed: the recipe was not plain enough about how this differs from a search. `^`, `$`, `!`, `|` and single quotes have a meaning, and plain letters find accented ones. Both are now said, with cases for `^` and for accents.
2. Fitness, fixed: there was no way given to look for a phrase. `+x` does it, with two cases.
3. Truth, fixed: `-i` was explained without a case. One is added.
