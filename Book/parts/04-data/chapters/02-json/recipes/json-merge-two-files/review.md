<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: json-merge-two-files

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 10 of 10 cases pass.

## Findings

1. Truth, fixed: `skip-null.jq` also drops the `null` items inside lists. Said, and shown in its case.
2. Reader, fixed: "add the lists yourself" did not say how. The filter is now in the text.
3. Reader, fixed: to match records the reader was told to convert both files to tables. The link now goes to json-join-two-lists.
