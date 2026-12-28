<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: search-replace-in-the-printed-results

Verdict: accept

Reviewed by an AI that did not write it, against all 14 items of `REVIEW.md`, on 2026-12-28. Verified on Windows against the pinned Snippy.Snip: 6 of 12 cases pass, 6 for Linux and macOS only skipped. Linux and macOS have not run it.

## Findings

1. Fixed, truth (4, 5): "in double quotes `$1` is gone" read as covering PowerShell, which no case runs. It now names `bash` and `zsh`, as the case `double-quotes-lose-the-group` does.
2. For the committer: `app.log` on disk is excluded by the repository's `*.log` rule.
