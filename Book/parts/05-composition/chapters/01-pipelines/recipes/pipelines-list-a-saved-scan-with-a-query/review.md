<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: pipelines-list-a-saved-scan-with-a-query

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 8 of 8 cases pass.

## Findings

1. Fitness, fixed: the filter counted `JPG` and `jpg` as two types. It now puts the type in lower case, as `snip disk -T` treats it. A case is added, which also shows a name with no dot.
2. Truth, fixed: an empty file has no `asize` in a scan; the text said every file has one.
3. Reader, fixed: `-a` was used in a case and not explained.
