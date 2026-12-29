<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: pipelines-narrow-search-results

Verdict: accept, with minor findings the reviewer fixed

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-29. Verified on Windows against Snippy.Snip 0.1.0-preview.6: 4 of 4 cases pass. Linux and macOS not run.

## Findings

1. Simplest, fixed: `--no-heading` does nothing when `search` writes into a pipe. Removed from the commands and the Discussion.
2. Truth, fixed: the names-match-too case matched on a line number, not on a name alone. It now uses `src`, which only the paths hold.
3. Machine, fixed: the file-and-line case allowed an optional trailing colon; none is printed.

Accepted by the author on 2026-12-29.
