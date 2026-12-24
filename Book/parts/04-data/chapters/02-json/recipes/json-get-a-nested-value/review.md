<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: json-get-a-nested-value

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 12 of 12 cases pass.

## Findings

1. Truth, fixed: `paths(scalars)` was said to list every value. It leaves out those that are `false` or `null`. The recipe now uses `paths`, which lists everything, and the document holds a `false` to show it.
2. Truth, fixed: the list had two items, so the second and the last were the same one and the case for `[-1]` proved little. It now has three.
3. Truth, fixed: `-e` exits 1 for `false` as well as for `null`. Said, with a case.
