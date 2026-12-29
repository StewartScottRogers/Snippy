<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: json-put-a-file-on-one-line

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 10 of 10 cases pass.

## Findings

1. Truth, fixed: a field named twice loses its first value, and `1e2` is rewritten, with no warning in the recipe. Said, with a case.
2. Machine, fixed: the case that tests `-r` had an id that spoke of `-j`.
3. Reader, fixed: a log of records now points to json-write-one-record-per-line.

2026-12-29, `-C` and `-M` added. Fixed, Truth: the `-M` case wrote to a pipe, where there is no colour anyway, so it passed without the option. It now gives `-C -M`. That `-M` works at a terminal follows <<jq>>. Accept, pending the author.

Accepted by the author on 2026-12-29.
