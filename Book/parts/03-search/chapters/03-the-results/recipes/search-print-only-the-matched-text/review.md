<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: search-print-only-the-matched-text

Verdict: accept

Reviewed by an AI that did not write it, against all 14 items of `REVIEW.md`, on 2026-12-28. Verified on Windows against the pinned Snippy.Snip: 8 of 8 cases pass. Linux and macOS have not run it.

## Findings

1. No change to the text. For the committer: `mail.log` and `bounce.log` on disk are excluded by the repository's `*.log` rule; verification and the build write them from `recipe.yml`.
