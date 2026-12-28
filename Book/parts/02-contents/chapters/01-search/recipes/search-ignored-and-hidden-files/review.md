<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: search-ignored-and-hidden-files

Verdict: accept

Reviewed by an AI that did not write it, against all 14 items of `REVIEW.md`, on 2026-12-28. Verified on Windows against the pinned Snippy.Snip: 13 of 13 cases pass. Linux and macOS have not run it.

## Findings

1. Fixed, truth (4): a `-g` glob reaching an ignored file had no case (only a hidden one did). Added `a-glob-reaches-ignored-files`.
2. Fixed, truth (4): "the results are unchanged" under `--debug` had no assertion; `why-ignored` now checks standard output.
3. Fixed, truth (5): `--debug` was said to name "each skipped file"; binary files are reported in another way. It now says files skipped as hidden or ignored.
4. For the committer: the repository's `.gitignore` excludes `*.log`, so `project/debug.log` on disk is not committed by a plain `git add`. Verification and the build write it from `recipe.yml`.
