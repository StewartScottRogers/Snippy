<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: search-for-several-patterns

Verdict: accept

Reviewed by an AI that did not write it, against all 14 items of `REVIEW.md`, on 2026-12-28. Verified on Windows against the pinned Snippy.Snip: 12 of 12 cases pass. Linux and macOS have not run it.

## Findings

1. Fixed, truth (4): "printed once" had no case in which a line matches both patterns. Added `printed-once`.
2. Note: `.gitattributes` commits `windows.txt` with Unix line endings. The case is unaffected, since verification, `run.sh` and `run.ps1` write it from `recipe.yml`.
3. For the committer: `app.log` on disk is excluded by the repository's `*.log` rule.

## Review of the extension, 2027-01-01

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2027-01-01. Verified on Windows against the pinned packages: 13 of 13 cases that run there pass. Linux and macOS have not been run.

Entry points: no findings.

Snippy Lane Reviewer
