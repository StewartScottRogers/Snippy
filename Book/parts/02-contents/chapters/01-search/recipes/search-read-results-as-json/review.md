<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: search-read-results-as-json

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-28. Verified on Windows against Snippy.Snip 0.1.0-preview.5: All Windows and common cases pass. Linux and macOS were not run.

## Findings

1. Truth, fixed: "`-c` overrides `--json`" held only when `-c` came after. `-c --json` writes JSON. The prose now says which wins, and `-l` and both orders have cases (`list-overrides`, `json-after-count`).
2. Options, fixed: `snip json -c` was not explained.
3. Voice, fixed: a sentence about where the other commands are listed did not belong in its paragraph.
